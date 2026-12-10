using System;
using System.Collections;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>Options of one view (reference views[name]). <see cref="Type"/> makes it a custom view.</summary>
public sealed class ViewOptions : OptionSet
{
    /// <summary>The built-in view to inherit from, when this defines a custom view.</summary>
    public string? Type { get; set; }

    public CalendarDuration Duration
    {
        get => Get(CalendarOptionKeys.Duration);
        set => Set(CalendarOptionKeys.Duration, value);
    }
}

/// <summary>The per-view options, keyed by view name.</summary>
public sealed class ViewOptionsCollection : IEnumerable<KeyValuePair<string, ViewOptions>>
{
    private readonly Dictionary<string, ViewOptions> _views = new(StringComparer.Ordinal);

    public event EventHandler<OptionChangedEventArgs>? Changed;

    /// <summary>The options of the view, created when first accessed.</summary>
    public ViewOptions this[string view]
    {
        get
        {
            if (!_views.TryGetValue(view, out var options))
            {
                options = new ViewOptions();
                options.Changed += (_, e) => Changed?.Invoke(this, new OptionChangedEventArgs(e.Option, view));
                _views.Add(view, options);
            }
            return options;
        }
    }

    public bool TryGet(string view, out ViewOptions options) => _views.TryGetValue(view, out options!);

    public bool Contains(string view) => _views.ContainsKey(view);

    public IEnumerator<KeyValuePair<string, ViewOptions>> GetEnumerator() => _views.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// The user's global options. Values set here apply to every view unless overridden in <see cref="Views"/>.
/// Unset properties read as the option's global default (a view may have its own default).
/// </summary>
public sealed class CalendarOptions : OptionSet
{
    public CalendarOptions()
    {
        Views.Changed += (_, e) => RaiseChanged(e);
    }

    public ViewOptionsCollection Views { get; } = new();

    public DateTime? Date { get => Get(CalendarOptionKeys.Date); set => Set(CalendarOptionKeys.Date, value); }
    public CalendarDuration Duration { get => Get(CalendarOptionKeys.Duration); set => Set(CalendarOptionKeys.Duration, value); }
    public CalendarDuration? DateIncrement { get => Get(CalendarOptionKeys.DateIncrement); set => Set(CalendarOptionKeys.DateIncrement, value); }
    public DayOfWeek FirstDay { get => Get(CalendarOptionKeys.FirstDay); set => Set(CalendarOptionKeys.FirstDay, value); }
    public IReadOnlyList<DayOfWeek> HiddenDays { get => Get(CalendarOptionKeys.HiddenDays); set => Set(CalendarOptionKeys.HiddenDays, value); }
    public IReadOnlyList<DateTime> HighlightedDates { get => Get(CalendarOptionKeys.HighlightedDates); set => Set(CalendarOptionKeys.HighlightedDates, value); }
    public ValidRange ValidRange { get => Get(CalendarOptionKeys.ValidRange); set => Set(CalendarOptionKeys.ValidRange, value); }
    public string View { get => Get(CalendarOptionKeys.View); set => Set(CalendarOptionKeys.View, value); }
    public bool DisplayEventEnd { get => Get(CalendarOptionKeys.DisplayEventEnd); set => Set(CalendarOptionKeys.DisplayEventEnd, value); }
    public IReadOnlyList<EventInput> Events { get => Get(CalendarOptionKeys.Events); set => Set(CalendarOptionKeys.Events, value); }
    public IReadOnlyList<IEventSource> EventSources { get => Get(CalendarOptionKeys.EventSources); set => Set(CalendarOptionKeys.EventSources, value); }
    public bool LazyFetching { get => Get(CalendarOptionKeys.LazyFetching); set => Set(CalendarOptionKeys.LazyFetching, value); }
    public Func<EventFilterInfo, bool>? EventFilter { get => Get(CalendarOptionKeys.EventFilter); set => Set(CalendarOptionKeys.EventFilter, value); }
    public Comparison<CalendarEvent>? EventOrder { get => Get(CalendarOptionKeys.EventOrder); set => Set(CalendarOptionKeys.EventOrder, value); }
}
