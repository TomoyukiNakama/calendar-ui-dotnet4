using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CalendarUI;

/// <summary>
/// The UI-independent calendar: options, events, the current date and view, navigation and event loading.
/// Port of the reference main state (refs/calendar/packages/core/src/storage) and the Calendar methods
/// (Calendar.svelte). Not thread-safe: use it from the UI thread, event source results are applied on the
/// synchronization context the fetch was started from.
/// </summary>
/// <remarks>
/// Derived state (ranges, view dates, filtered events) is recomputed after every change and
/// <see cref="StateChanged"/> is raised. Call <see cref="Initialize"/> once the host is ready: it raises the
/// first <see cref="DatesSet"/> and starts loading events. Before that, changes update the state silently.
/// </remarks>
public sealed class CalendarEngine
{
    private readonly ICalendarClock _clock;
    private List<CalendarEvent> _events = new();
    private IReadOnlyList<EventInput>? _appliedEventsInput;
    private DateRange? _fetchedRange;
    private CancellationTokenSource? _fetchCts;
    private int _loadingCounter;
    private bool _initialized;
    private bool _recomputing;
    private bool _recomputeAgain;
    private int _suspendCount;
    private bool _changedWhileSuspended;
    private DateRange? _lastDatesSetRange;
    private string _viewName = "";

    public CalendarEngine(CalendarOptions? options = null, ICalendarClock? clock = null)
    {
        _clock = clock ?? SystemCalendarClock.Instance;
        Options = options ?? new CalendarOptions();
        // As the reference parser does, a missing date becomes today and stays that day
        if (!Options.IsSet(CalendarOptionKeys.Date) || Options.Date == null)
        {
            Options.Date = Today;
        }
        Options.Changed += (_, _) => OnOptionsChanged();
        Recompute();
    }

    /// <summary>The user's options. Setting a property here sets the global layer only, see <see cref="SetOption{T}"/>.</summary>
    public CalendarOptions Options { get; }

    /// <summary>Raised after any change of the derived state; the UI re-renders on it.</summary>
    public event EventHandler? StateChanged;

    public event EventHandler<DatesSetEventArgs>? DatesSet;

    public event EventHandler<LoadingEventArgs>? Loading;

    public event EventHandler<EventSourceFailedEventArgs>? EventSourceFailed;

    public DateTime Today => _clock.Now.Date;

    public DateTime Now => _clock.Now;

    /// <summary>The definition of the current view (custom views resolve to their built-in type).</summary>
    public ViewDefinition ViewDefinition { get; private set; } = null!;

    public CalendarView View { get; private set; } = null!;

    /// <summary>The current date (the date option), at midnight.</summary>
    public DateTime Date { get; private set; }

    /// <summary>The range of the view's duration (reference currentRange).</summary>
    public DateRange CurrentRange { get; private set; }

    /// <summary>The displayed range, e.g. whole weeks in the month view (reference activeRange).</summary>
    public DateRange ActiveRange { get; private set; }

    /// <summary>The displayed days, without hidden days (reference viewDates).</summary>
    public IReadOnlyList<DateTime> ViewDates { get; private set; } = Array.Empty<DateTime>();

    /// <summary>The events after eventFilter, sorted by eventOrder (reference filteredEvents).</summary>
    public IReadOnlyList<CalendarEvent> FilteredEvents { get; private set; } = Array.Empty<CalendarEvent>();

    public bool IsLoading => _loadingCounter > 0;

    // ---------------------------------------------------------------------------------------------
    // Options
    // ---------------------------------------------------------------------------------------------

    /// <summary>The value of the option in the current view, after all layers are applied.</summary>
    public T GetOption<T>(CalendarOption<T> option) => ResolveOption(option, _viewName);

    /// <summary>
    /// Set the option for all views, as the reference setOption does: per-view values of the option are
    /// discarded. A null date means today.
    /// </summary>
    public void SetOption<T>(CalendarOption<T> option, T value)
    {
        Batch(() =>
        {
            foreach (var pair in Options.Views)
            {
                pair.Value.Clear(option);
            }
            if (ReferenceEquals(option, CalendarOptionKeys.Date) && value is null)
            {
                Options.Date = Today;
            }
            else
            {
                Options.Set(option, value);
            }
        });
    }

    /// <summary>Reset the option to its default in every view (reference setOption without a value).</summary>
    public void ResetOption(CalendarOption option)
    {
        Batch(() =>
        {
            foreach (var pair in Options.Views)
            {
                pair.Value.Clear(option);
            }
            Options.Clear(option);
            if (ReferenceEquals(option, CalendarOptionKeys.Date))
            {
                Options.Date = Today;
            }
        });
    }

    /// <summary>Apply several changes with a single recomputation (reference setOptions).</summary>
    public void SetOptions(Action<CalendarOptions> configure)
    {
        if (configure is null) throw new ArgumentNullException(nameof(configure));
        Batch(() => configure(Options));
    }

    /// <summary>Run the action with a single recomputation at the end.</summary>
    public void Batch(Action action)
    {
        _suspendCount++;
        try
        {
            action();
        }
        finally
        {
            if (--_suspendCount == 0 && _changedWhileSuspended)
            {
                _changedWhileSuspended = false;
                Recompute();
            }
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Navigation
    // ---------------------------------------------------------------------------------------------

    /// <summary>Go to the date, today when null.</summary>
    public void GotoDate(DateTime? date = null) => SetOption(CalendarOptionKeys.Date, date ?? Today);

    public void GotoToday() => GotoDate();

    public void Next() =>
        SetOption(CalendarOptionKeys.Date, DateMath.NextDate(Date, Increment, GetOption(CalendarOptionKeys.HiddenDays)));

    public void Prev() =>
        SetOption(CalendarOptionKeys.Date, DateMath.PrevDate(Date, Increment, GetOption(CalendarOptionKeys.HiddenDays)));

    private CalendarDuration Increment =>
        GetOption(CalendarOptionKeys.DateIncrement) ?? GetOption(CalendarOptionKeys.Duration);

    // ---------------------------------------------------------------------------------------------
    // Events
    // ---------------------------------------------------------------------------------------------

    public IReadOnlyList<CalendarEvent> GetEvents() => _events.ToArray();

    public CalendarEvent? GetEventById(string id) => _events.FirstOrDefault(e => e.Id == id);

    /// <summary>Add an event; null when the input has no start.</summary>
    public CalendarEvent? AddEvent(EventInput input)
    {
        var e = EventFactory.CreateEvent(input);
        if (e == null) return null;
        _events.Add(e);
        OnEventsChanged();
        return e;
    }

    /// <summary>Replace the event with the same id; null when there is none or the input has no start.</summary>
    public CalendarEvent? UpdateEvent(EventInput input)
    {
        if (input?.Id == null) return null;
        var id = Convert.ToString(input.Id, System.Globalization.CultureInfo.InvariantCulture);
        var index = _events.FindIndex(e => e.Id == id);
        if (index < 0) return null;
        var e = EventFactory.CreateEvent(input);
        if (e == null) return null;
        _events[index] = e;
        OnEventsChanged();
        return e;
    }

    /// <summary>Replace an event with a modified copy (e.g. made with a <c>with</c> expression).</summary>
    public CalendarEvent? UpdateEvent(CalendarEvent @event) => UpdateEvent(@event.ToInput());

    public void RemoveEventById(string id)
    {
        var index = _events.FindIndex(e => e.Id == id);
        if (index < 0) return;
        _events.RemoveAt(index);
        OnEventsChanged();
    }

    /// <summary>Fetch the events from the event sources again.</summary>
    public Task RefetchEventsAsync()
    {
        _fetchedRange = null;
        return LoadEvents() ?? Task.CompletedTask;
    }

    /// <summary>Raise the first <see cref="DatesSet"/> and start loading events.</summary>
    public void Initialize()
    {
        if (_initialized) return;
        _initialized = true;
        Recompute();
    }

    // ---------------------------------------------------------------------------------------------
    // Derived state
    // ---------------------------------------------------------------------------------------------

    private void OnOptionsChanged()
    {
        if (_suspendCount > 0)
        {
            _changedWhileSuspended = true;
            return;
        }
        Recompute();
    }

    private void Recompute()
    {
        if (_recomputing)
        {
            _recomputeAgain = true;
            return;
        }
        _recomputing = true;
        try
        {
            do
            {
                _recomputeAgain = false;
                ComputeRanges();
            } while (_recomputeAgain);

            if (_initialized && _lastDatesSetRange != ActiveRange)
            {
                _lastDatesSetRange = ActiveRange;
                DatesSet?.Invoke(this, new DatesSetEventArgs(View));
            }
            _ = LoadEvents();
            FilteredEvents = FilterEvents();
        }
        finally
        {
            _recomputing = false;
        }
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ComputeRanges()
    {
        // The view option is global only: the reference removes it from the per-view options
        var viewName = Options.View;
        ViewDefinition = ResolveDefinition(viewName);
        _viewName = viewName;
        Date = ResolveOption(CalendarOptionKeys.Date, viewName) ?? Today;

        // storage/derived.js currentRange
        var duration = ResolveOption(CalendarOptionKeys.Duration, viewName);
        var firstDay = ResolveOption(CalendarOptionKeys.FirstDay, viewName);
        var start = Date;
        if (duration.Years != 0)
        {
            start = new DateTime(start.Year, 1, 1);
        }
        else if (duration.Months != 0)
        {
            start = new DateTime(start.Year, start.Month, 1);
        }
        else if (duration.InWeeks)
        {
            start = DateMath.PrevClosestDay(start, firstDay);
        }
        CurrentRange = new DateRange(start, DateMath.AddDuration(start, duration));

        // activeRange
        ActiveRange = ViewDefinition.ActiveRange?.Invoke(this, CurrentRange) ?? CurrentRange;

        // viewDates
        var hiddenDays = ResolveOption(CalendarOptionKeys.HiddenDays, viewName);
        var dates = new List<DateTime>();
        var date = ActiveRange.Start.Date;
        var end = ActiveRange.End.Date;
        for (; date < end; date = date.AddDays(1))
        {
            if (!DateMath.Contains(hiddenDays, date.DayOfWeek))
            {
                dates.Add(date);
            }
        }
        if (dates.Count == 0 && hiddenDays.Count > 0 && hiddenDays.Count < 7)
        {
            // Every day of the range is hidden: move the date to the next visible day
            while (DateMath.Contains(hiddenDays, date.DayOfWeek))
            {
                date = date.AddDays(1);
            }
            SetOption(CalendarOptionKeys.Date, date);  // recomputes again (see Recompute)
        }
        ViewDates = dates;

        // The title is formatted in P2 (titleFormat)
        View = new CalendarView(viewName, "", CurrentRange.Start, CurrentRange.End, ActiveRange.Start, ActiveRange.End);
    }

    private ViewDefinition ResolveDefinition(string viewName)
    {
        if (BuiltInViews.TryGet(viewName, out var definition))
        {
            return definition;
        }
        if (Options.Views.TryGet(viewName, out var custom) && custom.Type != null &&
            BuiltInViews.TryGet(custom.Type, out definition))
        {
            return definition;
        }
        throw new InvalidOperationException(
            $"Unknown view '{viewName}'. Use a built-in view or define it in Views with a Type.");
    }

    /// <summary>user view options > user options > built-in view defaults > default (storage/options.js).</summary>
    private T ResolveOption<T>(CalendarOption<T> option, string viewName)
    {
        if (Options.Views.TryGet(viewName, out var userView) && userView.TryGet(option, out var value))
        {
            return value;
        }
        if (Options.TryGet(option, out value))
        {
            return value;
        }
        var definition = ViewDefinition != null && ViewDefinition.Name == viewName
            ? ViewDefinition
            : (BuiltInViews.TryGet(viewName, out var d) ? d
                : userView?.Type != null && BuiltInViews.TryGet(userView.Type, out d) ? d : null);
        if (definition != null && definition.Defaults.TryGet(option, out value))
        {
            return value;
        }
        return option.DefaultValue;
    }

    private void OnEventsChanged()
    {
        FilteredEvents = FilterEvents();
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>storage/derived.js filteredEvents.</summary>
    private IReadOnlyList<CalendarEvent> FilterEvents()
    {
        IEnumerable<CalendarEvent> result = _events;
        var filter = GetOption(CalendarOptionKeys.EventFilter);
        if (filter != null)
        {
            var all = _events.ToArray();
            result = all.Where((e, index) => filter(new EventFilterInfo(e, index, all, View)));
        }
        var order = GetOption(CalendarOptionKeys.EventOrder);
        // OrderBy is stable, like Array.prototype.sort
        result = order != null
            ? result.OrderBy(e => e, Comparer<CalendarEvent>.Create(order))
            : result.OrderBy(e => e.Start).ThenBy(e => e.AllDay ? 0 : 1);
        return result.ToArray();
    }

    // ---------------------------------------------------------------------------------------------
    // Event loading (storage/effects.js loadEvents)
    // ---------------------------------------------------------------------------------------------

    private Task? LoadEvents()
    {
        if (ViewDates.Count == 0)
        {
            return null;
        }
        var sources = GetOption(CalendarOptionKeys.EventSources);
        if (sources.Count == 0)
        {
            var input = GetOption(CalendarOptionKeys.Events);
            if (!ReferenceEquals(input, _appliedEventsInput))
            {
                _appliedEventsInput = input;
                _events = EventFactory.CreateEvents(input);
            }
            return null;
        }
        _appliedEventsInput = null;

        if (!_initialized)
        {
            return null;
        }
        var lazy = GetOption(CalendarOptionKeys.LazyFetching);
        if (lazy && _fetchedRange is { } fetched && fetched.Contains(ActiveRange))
        {
            return null;
        }
        _fetchedRange = ActiveRange;
        return FetchAsync(sources, ActiveRange);
    }

    private async Task FetchAsync(IReadOnlyList<IEventSource> sources, DateRange range)
    {
        _fetchCts?.Cancel();
        var cts = _fetchCts = new CancellationTokenSource();
        var info = new FetchInfo(range.Start, range.End, DateMath.ToIsoString(range.Start),
            DateMath.ToIsoString(range.End), "local");
        var result = new List<CalendarEvent>();

        async Task FetchOne(IEventSource source)
        {
            LoadingStart();
            try
            {
                var inputs = await source.FetchAsync(info, cts.Token);
                if (cts.IsCancellationRequested) return;
                // As the reference, each source applies the events loaded so far
                result.AddRange(EventFactory.CreateEvents(inputs ?? Enumerable.Empty<EventInput>()));
                _events = new List<CalendarEvent>(result);
                OnEventsChanged();
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                EventSourceFailed?.Invoke(this, new EventSourceFailedEventArgs(source, ex));
            }
            finally
            {
                LoadingStop();
            }
        }

        await Task.WhenAll(sources.Select(FetchOne).ToArray());
    }

    private void LoadingStart()
    {
        if (++_loadingCounter == 1) Loading?.Invoke(this, new LoadingEventArgs(true));
    }

    private void LoadingStop()
    {
        if (--_loadingCounter == 0) Loading?.Invoke(this, new LoadingEventArgs(false));
    }
}
