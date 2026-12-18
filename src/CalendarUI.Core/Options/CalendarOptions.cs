using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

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
    public CultureInfo? Culture { get => Get(CalendarOptionKeys.Culture); set => Set(CalendarOptionKeys.Culture, value); }
    public DateFormat TitleFormat { get => Get(CalendarOptionKeys.TitleFormat); set => Set(CalendarOptionKeys.TitleFormat, value); }
    public DateFormat DayHeaderFormat { get => Get(CalendarOptionKeys.DayHeaderFormat); set => Set(CalendarOptionKeys.DayHeaderFormat, value); }
    public DateFormat DayCellFormat { get => Get(CalendarOptionKeys.DayCellFormat); set => Set(CalendarOptionKeys.DayCellFormat, value); }
    public DateFormat DayPopoverFormat { get => Get(CalendarOptionKeys.DayPopoverFormat); set => Set(CalendarOptionKeys.DayPopoverFormat, value); }
    public DateFormat EventTimeFormat { get => Get(CalendarOptionKeys.EventTimeFormat); set => Set(CalendarOptionKeys.EventTimeFormat, value); }
    public HeaderToolbar HeaderToolbar { get => Get(CalendarOptionKeys.HeaderToolbar); set => Set(CalendarOptionKeys.HeaderToolbar, value); }
    public IReadOnlyDictionary<string, string> ButtonText { get => Get(CalendarOptionKeys.ButtonText); set => Set(CalendarOptionKeys.ButtonText, value); }
    public IReadOnlyDictionary<string, CustomButton> CustomButtons { get => Get(CalendarOptionKeys.CustomButtons); set => Set(CalendarOptionKeys.CustomButtons, value); }
    public IReadOnlyDictionary<string, string> Icons { get => Get(CalendarOptionKeys.Icons); set => Set(CalendarOptionKeys.Icons, value); }
    public Func<EventContentInfo, string?>? EventContent { get => Get(CalendarOptionKeys.EventContent); set => Set(CalendarOptionKeys.EventContent, value); }
    public bool DayMaxEvents { get => Get(CalendarOptionKeys.DayMaxEvents); set => Set(CalendarOptionKeys.DayMaxEvents, value); }
    public double EventGap { get => Get(CalendarOptionKeys.EventGap); set => Set(CalendarOptionKeys.EventGap, value); }
    public bool WeekNumbers { get => Get(CalendarOptionKeys.WeekNumbers); set => Set(CalendarOptionKeys.WeekNumbers, value); }
    public Func<int, DateTime, string>? WeekNumberContent { get => Get(CalendarOptionKeys.WeekNumberContent); set => Set(CalendarOptionKeys.WeekNumberContent, value); }
    public Func<int, string>? MoreLinkContent { get => Get(CalendarOptionKeys.MoreLinkContent); set => Set(CalendarOptionKeys.MoreLinkContent, value); }
    public string? EventColor { get => Get(CalendarOptionKeys.EventColor); set => Set(CalendarOptionKeys.EventColor, value); }
    public string? EventBackgroundColor { get => Get(CalendarOptionKeys.EventBackgroundColor); set => Set(CalendarOptionKeys.EventBackgroundColor, value); }
    public string? EventTextColor { get => Get(CalendarOptionKeys.EventTextColor); set => Set(CalendarOptionKeys.EventTextColor, value); }
    public bool AllDaySlot { get => Get(CalendarOptionKeys.AllDaySlot); set => Set(CalendarOptionKeys.AllDaySlot, value); }
    public string? AllDayContent { get => Get(CalendarOptionKeys.AllDayContent); set => Set(CalendarOptionKeys.AllDayContent, value); }
    public CalendarDuration SlotDuration { get => Get(CalendarOptionKeys.SlotDuration); set => Set(CalendarOptionKeys.SlotDuration, value); }
    public double SlotHeight { get => Get(CalendarOptionKeys.SlotHeight); set => Set(CalendarOptionKeys.SlotHeight, value); }
    public CalendarDuration? SlotLabelInterval { get => Get(CalendarOptionKeys.SlotLabelInterval); set => Set(CalendarOptionKeys.SlotLabelInterval, value); }
    public DateFormat SlotLabelFormat { get => Get(CalendarOptionKeys.SlotLabelFormat); set => Set(CalendarOptionKeys.SlotLabelFormat, value); }
    public CalendarDuration SlotMinTime { get => Get(CalendarOptionKeys.SlotMinTime); set => Set(CalendarOptionKeys.SlotMinTime, value); }
    public CalendarDuration SlotMaxTime { get => Get(CalendarOptionKeys.SlotMaxTime); set => Set(CalendarOptionKeys.SlotMaxTime, value); }
    public CalendarDuration ScrollTime { get => Get(CalendarOptionKeys.ScrollTime); set => Set(CalendarOptionKeys.ScrollTime, value); }
    public bool FlexibleSlotTimeLimits { get => Get(CalendarOptionKeys.FlexibleSlotTimeLimits); set => Set(CalendarOptionKeys.FlexibleSlotTimeLimits, value); }
    public bool NowIndicator { get => Get(CalendarOptionKeys.NowIndicator); set => Set(CalendarOptionKeys.NowIndicator, value); }
    public bool SlotEventOverlap { get => Get(CalendarOptionKeys.SlotEventOverlap); set => Set(CalendarOptionKeys.SlotEventOverlap, value); }
    public IReadOnlyList<ResourceInput> Resources { get => Get(CalendarOptionKeys.Resources); set => Set(CalendarOptionKeys.Resources, value); }
    public bool DatesAboveResources { get => Get(CalendarOptionKeys.DatesAboveResources); set => Set(CalendarOptionKeys.DatesAboveResources, value); }
    public bool FilterEventsWithResources { get => Get(CalendarOptionKeys.FilterEventsWithResources); set => Set(CalendarOptionKeys.FilterEventsWithResources, value); }
    public bool FilterResourcesWithEvents { get => Get(CalendarOptionKeys.FilterResourcesWithEvents); set => Set(CalendarOptionKeys.FilterResourcesWithEvents, value); }
    public Func<ResourceLabelInfo, string?>? ResourceLabelContent { get => Get(CalendarOptionKeys.ResourceLabelContent); set => Set(CalendarOptionKeys.ResourceLabelContent, value); }
    /// <summary>The width of a time slot in timelines, in DIP (option slotWidth, default 32).</summary>
    public double SlotWidth { get => Get(CalendarOptionKeys.SlotWidth); set => Set(CalendarOptionKeys.SlotWidth, value); }
    /// <summary>The format of the month row of timelineMonth / timelineYear (option monthHeaderFormat, default month long).</summary>
    public DateFormat MonthHeaderFormat { get => Get(CalendarOptionKeys.MonthHeaderFormat); set => Set(CalendarOptionKeys.MonthHeaderFormat, value); }
    /// <summary>In resource timelines, show the children of resources with children at first (option resourcesInitiallyExpanded, default true).</summary>
    public bool ResourcesInitiallyExpanded { get => Get(CalendarOptionKeys.ResourcesInitiallyExpanded); set => Set(CalendarOptionKeys.ResourcesInitiallyExpanded, value); }
    public DateFormat ListDayFormat { get => Get(CalendarOptionKeys.ListDayFormat); set => Set(CalendarOptionKeys.ListDayFormat, value); }
    public DateFormat ListDaySideFormat { get => Get(CalendarOptionKeys.ListDaySideFormat); set => Set(CalendarOptionKeys.ListDaySideFormat, value); }
    public string? NoEventsContent { get => Get(CalendarOptionKeys.NoEventsContent); set => Set(CalendarOptionKeys.NoEventsContent, value); }
    public Action<CalendarView>? NoEventsClick { get => Get(CalendarOptionKeys.NoEventsClick); set => Set(CalendarOptionKeys.NoEventsClick, value); }
    public bool Editable { get => Get(CalendarOptionKeys.Editable); set => Set(CalendarOptionKeys.Editable, value); }
    public bool? EventStartEditable { get => Get(CalendarOptionKeys.EventStartEditable); set => Set(CalendarOptionKeys.EventStartEditable, value); }
    public bool? EventDurationEditable { get => Get(CalendarOptionKeys.EventDurationEditable); set => Set(CalendarOptionKeys.EventDurationEditable, value); }
    public bool EventResizableFromStart { get => Get(CalendarOptionKeys.EventResizableFromStart); set => Set(CalendarOptionKeys.EventResizableFromStart, value); }
    public double EventDragMinDistance { get => Get(CalendarOptionKeys.EventDragMinDistance); set => Set(CalendarOptionKeys.EventDragMinDistance, value); }
    public bool Selectable { get => Get(CalendarOptionKeys.Selectable); set => Set(CalendarOptionKeys.Selectable, value); }
    public double SelectMinDistance { get => Get(CalendarOptionKeys.SelectMinDistance); set => Set(CalendarOptionKeys.SelectMinDistance, value); }
    public string? SelectBackgroundColor { get => Get(CalendarOptionKeys.SelectBackgroundColor); set => Set(CalendarOptionKeys.SelectBackgroundColor, value); }
    public CalendarDuration? SnapDuration { get => Get(CalendarOptionKeys.SnapDuration); set => Set(CalendarOptionKeys.SnapDuration, value); }
    public Func<EventChangeEventArgs, bool>? DragConstraint { get => Get(CalendarOptionKeys.DragConstraint); set => Set(CalendarOptionKeys.DragConstraint, value); }
    public Func<EventChangeEventArgs, bool>? ResizeConstraint { get => Get(CalendarOptionKeys.ResizeConstraint); set => Set(CalendarOptionKeys.ResizeConstraint, value); }
    public Func<SelectEventArgs, bool>? SelectConstraint { get => Get(CalendarOptionKeys.SelectConstraint); set => Set(CalendarOptionKeys.SelectConstraint, value); }
    public bool UnselectAuto { get => Get(CalendarOptionKeys.UnselectAuto); set => Set(CalendarOptionKeys.UnselectAuto, value); }
    public bool DragScroll { get => Get(CalendarOptionKeys.DragScroll); set => Set(CalendarOptionKeys.DragScroll, value); }
    public bool Pointer { get => Get(CalendarOptionKeys.Pointer); set => Set(CalendarOptionKeys.Pointer, value); }
}
