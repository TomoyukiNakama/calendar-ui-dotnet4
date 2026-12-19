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
public sealed partial class CalendarEngine
{
    private readonly ICalendarClock _clock;
    private List<CalendarEvent> _events = new();
    private IReadOnlyList<EventInput>? _appliedEventsInput;
    private DateRange? _fetchedRange;
    private IReadOnlyList<IEventSource>? _fetchedSources;
    private CancellationTokenSource? _fetchCts;
    private int _loadingCounter;
    private bool _initialized;
    private bool _recomputing;
    private bool _recomputeAgain;
    private int _suspendCount;
    private bool _changedWhileSuspended;
    private DateRange? _lastDatesSetRange;
    private string _viewName = "";

    /// <summary>Create an engine. When the date option is not set it becomes today and stays that day.</summary>
    /// <param name="options">The options to use and observe; a new empty set when null.</param>
    /// <param name="clock">The source of the current time (replace it in tests); the system clock when null.</param>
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

    /// <summary>
    /// Raised after <see cref="Initialize"/> and whenever the displayed range (<see cref="ActiveRange"/>) changes; the args carry
    /// the new range and the view (callback datesSet).
    /// </summary>
    public event EventHandler<DatesSetEventArgs>? DatesSet;

    /// <summary>
    /// Raised when fetching from the event sources starts (<see cref="LoadingEventArgs.IsLoading"/> true) and when all running
    /// fetches have finished (false) (callback loading).
    /// </summary>
    public event EventHandler<LoadingEventArgs>? Loading;

    /// <summary>
    /// Raised when an event source throws while fetching; the args carry the source and the exception. The events of the
    /// other sources are still applied.
    /// </summary>
    public event EventHandler<EventSourceFailedEventArgs>? EventSourceFailed;

    /// <summary>Today at midnight, wall-clock time of the engine's clock.</summary>
    public DateTime Today => _clock.Now.Date;

    /// <summary>The current wall-clock date and time of the engine's clock (used for the now indicator).</summary>
    public DateTime Now => _clock.Now;

    /// <summary>The definition of the current view (custom views resolve to their built-in type).</summary>
    public ViewDefinition ViewDefinition { get; private set; } = null!;

    /// <summary>
    /// The current view as given to callbacks: its name, title and its current and active ranges. A new instance after every
    /// change of the view or the date.
    /// </summary>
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

    /// <summary>Whether a fetch from the event sources is running (between the two <see cref="Loading"/> notifications).</summary>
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

    /// <summary>Go to today: sets the date option to <see cref="Today"/>.</summary>
    public void GotoToday() => GotoDate();

    /// <summary>
    /// Go forward by dateIncrement, or by the duration of the view when it is not set, skipping hidden days (method next).
    /// </summary>
    public void Next() =>
        SetOption(CalendarOptionKeys.Date, DateMath.NextDate(Date, Increment, GetOption(CalendarOptionKeys.HiddenDays)));

    /// <summary>
    /// Go back by dateIncrement, or by the duration of the view when it is not set, skipping hidden days (method prev).
    /// </summary>
    public void Prev() =>
        SetOption(CalendarOptionKeys.Date, DateMath.PrevDate(Date, Increment, GetOption(CalendarOptionKeys.HiddenDays)));

    private CalendarDuration Increment =>
        GetOption(CalendarOptionKeys.DateIncrement) ?? GetOption(CalendarOptionKeys.Duration);

    // ---------------------------------------------------------------------------------------------
    // Events
    // ---------------------------------------------------------------------------------------------

    /// <summary>
    /// A copy of the list of all events the calendar holds, before eventFilter and in the order they were added or loaded
    /// (method getEvents).
    /// </summary>
    public IReadOnlyList<CalendarEvent> GetEvents() => _events.ToArray();

    /// <summary>The event with this id (method getEventById).</summary>
    /// <param name="id">The id of the event.</param>
    /// <returns>The first event with the id, null when there is none.</returns>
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

    /// <summary>Remove the first event with this id; does nothing when there is none (method removeEventById).</summary>
    /// <param name="id">The id of the event.</param>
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
            ViewResources = ComputeViewResources();
            Toolbar = BuildToolbar();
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

        var ranges = ComputeRangesFor(Date);
        CurrentRange = ranges.Current;
        ActiveRange = ranges.Active;
        if (ranges.Dates.Count == 0)
        {
            var hiddenDays = GetOption(CalendarOptionKeys.HiddenDays);
            if (hiddenDays.Count > 0 && hiddenDays.Count < 7)
            {
                // Every day of the range is hidden: move the date to the next visible day
                var date = ranges.Active.End.Date;
                while (DateMath.Contains(hiddenDays, date.DayOfWeek))
                {
                    date = date.AddDays(1);
                }
                SetOption(CalendarOptionKeys.Date, date);  // recomputes again (see Recompute)
            }
        }
        ViewDates = ranges.Dates;

        var title = GetOption(CalendarOptionKeys.TitleFormat)
            .FormatRange(CurrentRange.Start, CurrentRange.End.AddDays(-1), Culture);
        View = new CalendarView(viewName, title, CurrentRange.Start, CurrentRange.End, ActiveRange.Start, ActiveRange.End);
    }

    /// <summary>
    /// The ranges and view dates of the current view for a date, without changing any state
    /// (storage/derived.js currentRange, activeRange and viewDates).
    /// </summary>
    private (DateRange Current, DateRange Active, IReadOnlyList<DateTime> Dates) ComputeRangesFor(DateTime date)
    {
        var duration = GetOption(CalendarOptionKeys.Duration);
        var firstDay = GetOption(CalendarOptionKeys.FirstDay);
        var start = date;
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
        var current = new DateRange(start, DateMath.AddDuration(start, duration));
        var active = ViewDefinition.ActiveRange?.Invoke(this, current) ?? current;

        var hiddenDays = GetOption(CalendarOptionKeys.HiddenDays);
        var dates = new List<DateTime>();
        for (var d = active.Start.Date; d < active.End.Date; d = d.AddDays(1))
        {
            if (!DateMath.Contains(hiddenDays, d.DayOfWeek))
            {
                dates.Add(d);
            }
        }
        return (current, active, dates);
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
        ViewResources = ComputeViewResources();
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
        if (GetOption(CalendarOptionKeys.FilterEventsWithResources))
        {
            var resources = Resources;
            result = result.Where(e => resources.Any(r => e.ResourceIds.Contains(r.Id)));
        }
        var order = GetOption(CalendarOptionKeys.EventOrder);
        // OrderBy is stable, like Array.prototype.sort
        result = order != null
            ? result.OrderBy(e => e, Comparer<CalendarEvent>.Create(order))
            : result.OrderBy(e => e.Start).ThenBy(e => e.AllDay ? 0 : 1);
        return result.ToArray();
    }

    // ---------------------------------------------------------------------------------------------
    // Texts and toolbar
    // ---------------------------------------------------------------------------------------------

    /// <summary>The culture of texts and formats (the locale option, or the current culture).</summary>
    public System.Globalization.CultureInfo Culture =>
        GetOption(CalendarOptionKeys.Culture) ?? System.Globalization.CultureInfo.CurrentCulture;

    /// <summary>
    /// The text of a toolbar button: the user's ButtonText of the current view, then the global one, then
    /// the built-in text. View names give the period of that view ("Month"), prev/next the tooltip of the
    /// current view's period ("Previous month").
    /// </summary>
    public string GetButtonText(string name)
    {
        if (Options.Views.TryGet(_viewName, out var view) && view.TryGet(CalendarOptionKeys.ButtonText, out var texts) &&
            texts.TryGetValue(name, out var text))
        {
            return text;
        }
        if (Options.TryGet(CalendarOptionKeys.ButtonText, out texts) && texts.TryGetValue(name, out text))
        {
            return text;
        }
        var culture = Culture;
        if (name is CalendarTexts.Prev or CalendarTexts.Next)
        {
            return CalendarTexts.Get(name + "." + CalendarTexts.PeriodOf(GetOption(CalendarOptionKeys.Duration)), culture);
        }
        if (TryGetViewDuration(name, out var duration))
        {
            return CalendarTexts.Get(CalendarTexts.PeriodOf(duration), culture);
        }
        return CalendarTexts.Get(name, culture);
    }

    /// <summary>The toolbar items and their state (Toolbar.svelte, Buttons.svelte).</summary>
    public ToolbarModel Toolbar { get; private set; } = new(Array.Empty<ToolbarGroup>(), Array.Empty<ToolbarGroup>(), Array.Empty<ToolbarGroup>());

    /// <summary>Run the action of a toolbar item: navigate or switch the view.</summary>
    public void InvokeToolbarItem(ToolbarItem item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        if (!item.IsEnabled) return;
        switch (item.Kind)
        {
            case ToolbarItemKind.Prev: Prev(); break;
            case ToolbarItemKind.Next: Next(); break;
            case ToolbarItemKind.Today: GotoToday(); break;
            case ToolbarItemKind.View: SetOption(CalendarOptionKeys.View, item.Name); break;
            case ToolbarItemKind.Custom:
                if (GetOption(CalendarOptionKeys.CustomButtons).TryGetValue(item.Name, out var custom)) custom.Click?.Invoke();
                break;
        }
    }

    private ToolbarModel BuildToolbar()
    {
        var toolbar = GetOption(CalendarOptionKeys.HeaderToolbar) ?? HeaderToolbar.None;
        var validRange = GetOption(CalendarOptionKeys.ValidRange);
        var hiddenDays = GetOption(CalendarOptionKeys.HiddenDays);

        // A navigation is disabled when all the days it would show are outside validRange
        bool AllOutside(DateTime date) => ComputeRangesFor(date).Dates.All(validRange.IsOutside);

        ToolbarItem? Item(string name)
        {
            switch (name)
            {
                case "title":
                    return new ToolbarItem(name, ToolbarItemKind.Title, View.Title, null, true, false);
                case CalendarTexts.Prev:
                    return new ToolbarItem(name, ToolbarItemKind.Prev, IconOf(name, "‹"), GetButtonText(name), !validRange.Start.HasValue ||
                        !AllOutside(DateMath.PrevDate(Date, Increment, hiddenDays)), false);
                case CalendarTexts.Next:
                    return new ToolbarItem(name, ToolbarItemKind.Next, IconOf(name, "›"), GetButtonText(name), !validRange.End.HasValue ||
                        !AllOutside(DateMath.NextDate(Date, Increment, hiddenDays)), false);
                case CalendarTexts.Today:
                {
                    var today = Today;
                    var enabled = !(today >= CurrentRange.Start && today < CurrentRange.End);
                    if (enabled && (validRange.Start.HasValue || validRange.End.HasValue))
                    {
                        enabled = !AllOutside(today);
                    }
                    return new ToolbarItem(name, ToolbarItemKind.Today, GetButtonText(name), null, enabled, false);
                }
                default:
                    // A custom button (customButtons wins over a view of the same name, as in Buttons.svelte), a view, or skipped
                    if (GetOption(CalendarOptionKeys.CustomButtons).TryGetValue(name, out var custom))
                    {
                        return new ToolbarItem(name, ToolbarItemKind.Custom, custom.Text, null, true, custom.Active);
                    }
                    return IsKnownView(name)
                        ? new ToolbarItem(name, ToolbarItemKind.View, GetButtonText(name), null, true, name == _viewName)
                        : null;
            }
        }

        IReadOnlyList<ToolbarGroup> Section(string text) => HeaderToolbar.ParseSection(text)
            .Select(group => group.Select(Item).Where(i => i != null).Select(i => i!).ToArray())
            .Where(items => items.Length > 0)
            .Select(items => new ToolbarGroup(items))
            .ToArray();

        return new ToolbarModel(Section(toolbar.Start), Section(toolbar.Center), Section(toolbar.End));
    }

    internal string IconOf(string name, string fallback) =>
        GetOption(CalendarOptionKeys.Icons).TryGetValue(name, out var icon) && icon != null ? icon : fallback;

    private bool IsKnownView(string name) =>
        BuiltInViews.TryGet(name, out _) || (Options.Views.TryGet(name, out var v) && v.Type != null);

    private bool TryGetViewDuration(string viewName, out CalendarDuration duration)
    {
        duration = default;
        if (!IsKnownView(viewName)) return false;
        duration = ResolveOption(CalendarOptionKeys.Duration, viewName);
        return true;
    }

    /// <summary>The time text of an event part (lib/events.js createEventTimeText): empty for all-day events.</summary>
    public string FormatEventTime(CalendarEvent @event, DateTime chunkStart, DateTime chunkEnd)
    {
        if (@event.AllDay) return "";
        var format = GetOption(CalendarOptionKeys.EventTimeFormat);
        var showEnd = GetOption(CalendarOptionKeys.DisplayEventEnd) && @event.Display != EventDisplay.Pointer &&
                      chunkStart != chunkEnd;
        return showEnd
            ? format.FormatRange(chunkStart, chunkEnd, Culture)
            : format.Format(chunkStart, Culture);
    }

    /// <summary>The text of the eventContent option for an event part, null when the option is not set or gives null.</summary>
    public string? EventContentText(CalendarEvent @event, DateTime chunkStart, DateTime chunkEnd)
    {
        var content = GetOption(CalendarOptionKeys.EventContent);
        return content?.Invoke(new EventContentInfo(@event, FormatEventTime(@event, chunkStart, chunkEnd), View));
    }

    /// <summary>The time text shown with the title: empty when eventContent replaces both.</summary>
    internal string EventTimeText(CalendarEvent @event, DateTime chunkStart, DateTime chunkEnd) =>
        EventContentText(@event, chunkStart, chunkEnd) != null ? "" : FormatEventTime(@event, chunkStart, chunkEnd);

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
        // Fetch when the range changes (the reference effect depends on activeRange), not on every recomputation:
        // lazily only when it leaves the fetched range, else whenever it differs. A new list of sources is fetched too.
        if (_fetchedRange is { } fetched && ReferenceEquals(sources, _fetchedSources)
            && (lazy ? fetched.Contains(ActiveRange) : fetched == ActiveRange))
        {
            return null;
        }
        _fetchedRange = ActiveRange;
        _fetchedSources = sources;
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
