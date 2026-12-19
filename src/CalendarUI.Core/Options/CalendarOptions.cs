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

    /// <summary>The length of the range this view shows (option duration); reads as one week when not set here.</summary>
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

    /// <summary>Raised after an option of one of the views is set or cleared; the event data names the view.</summary>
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

    /// <summary>Gets the options of the view without creating them; false when the view has none yet.</summary>
    public bool TryGet(string view, out ViewOptions options) => _views.TryGetValue(view, out options!);

    /// <summary>Whether options exist for the view (they are created by reading the indexer).</summary>
    public bool Contains(string view) => _views.ContainsKey(view);

    /// <summary>Enumerates the views that have options, with their options.</summary>
    public IEnumerator<KeyValuePair<string, ViewOptions>> GetEnumerator() => _views.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// The user's global options. Values set here apply to every view unless overridden in <see cref="Views"/>.
/// Unset properties read as the option's global default (a view may have its own default).
/// </summary>
public sealed class CalendarOptions : OptionSet
{
    /// <summary>Creates an empty set of options: every option reads as its default.</summary>
    public CalendarOptions()
    {
        Views.Changed += (_, e) => RaiseChanged(e);
    }

    /// <summary>The per-view options, keyed by view name (option views); a value set there overrides the global one in that view.</summary>
    public ViewOptionsCollection Views { get; } = new();

    /// <summary>The date the view is positioned on (option date); null means today. The time part is dropped.</summary>
    public DateTime? Date { get => Get(CalendarOptionKeys.Date); set => Set(CalendarOptionKeys.Date, value); }
    /// <summary>The length of the range a view shows (option duration, default one week); the built-in views set their own.</summary>
    public CalendarDuration Duration { get => Get(CalendarOptionKeys.Duration); set => Set(CalendarOptionKeys.Duration, value); }
    /// <summary>How far prev and next move the date (option dateIncrement); null means the duration of the view.</summary>
    public CalendarDuration? DateIncrement { get => Get(CalendarOptionKeys.DateIncrement); set => Set(CalendarOptionKeys.DateIncrement, value); }
    /// <summary>The first day of the week (option firstDay).</summary>
    public DayOfWeek FirstDay { get => Get(CalendarOptionKeys.FirstDay); set => Set(CalendarOptionKeys.FirstDay, value); }
    /// <summary>The days of the week that are not shown (option hiddenDays); empty by default.</summary>
    public IReadOnlyList<DayOfWeek> HiddenDays { get => Get(CalendarOptionKeys.HiddenDays); set => Set(CalendarOptionKeys.HiddenDays, value); }
    /// <summary>The dates drawn with the highlight background (option highlightedDates); the time part is dropped.</summary>
    public IReadOnlyList<DateTime> HighlightedDates { get => Get(CalendarOptionKeys.HighlightedDates); set => Set(CalendarOptionKeys.HighlightedDates, value); }
    /// <summary>The dates the user can navigate to and interact with (option validRange); unbounded by default.</summary>
    public ValidRange ValidRange { get => Get(CalendarOptionKeys.ValidRange); set => Set(CalendarOptionKeys.ValidRange, value); }
    /// <summary>The view shown (option view): dayGridMonth, timeGridWeek, listWeek, …</summary>
    public string View { get => Get(CalendarOptionKeys.View); set => Set(CalendarOptionKeys.View, value); }
    /// <summary>Show the end time of events next to their start time (option displayEventEnd, default true; the day grid and timeline views default to false).</summary>
    public bool DisplayEventEnd { get => Get(CalendarOptionKeys.DisplayEventEnd); set => Set(CalendarOptionKeys.DisplayEventEnd, value); }
    /// <summary>The events, used when there are no event sources (option events). Assign a new list to change them.</summary>
    public IReadOnlyList<EventInput> Events { get => Get(CalendarOptionKeys.Events); set => Set(CalendarOptionKeys.Events, value); }
    /// <summary>The sources events are fetched from for the shown range (option eventSources); when not empty, they are used instead of <see cref="Events"/>.</summary>
    public IReadOnlyList<IEventSource> EventSources { get => Get(CalendarOptionKeys.EventSources); set => Set(CalendarOptionKeys.EventSources, value); }
    /// <summary>Fetch from the event sources again only when the shown range leaves the range already fetched (option lazyFetching, default true).</summary>
    public bool LazyFetching { get => Get(CalendarOptionKeys.LazyFetching); set => Set(CalendarOptionKeys.LazyFetching, value); }
    /// <summary>A function that returns false for the events to hide (option eventFilter); null shows every event.</summary>
    public Func<EventFilterInfo, bool>? EventFilter { get => Get(CalendarOptionKeys.EventFilter); set => Set(CalendarOptionKeys.EventFilter, value); }
    /// <summary>The comparison that sorts the events (option eventOrder); null sorts by start, all-day events first among equal starts.</summary>
    public Comparison<CalendarEvent>? EventOrder { get => Get(CalendarOptionKeys.EventOrder); set => Set(CalendarOptionKeys.EventOrder, value); }
    /// <summary>The culture of texts and formats (option locale); null means the current culture.</summary>
    public CultureInfo? Culture { get => Get(CalendarOptionKeys.Culture); set => Set(CalendarOptionKeys.Culture, value); }
    /// <summary>The format of the view title, applied to the first and last day of the current range (option titleFormat).</summary>
    public DateFormat TitleFormat { get => Get(CalendarOptionKeys.TitleFormat); set => Set(CalendarOptionKeys.TitleFormat, value); }
    /// <summary>The format of the day headers of day grid, time grid and timeline views (option dayHeaderFormat).</summary>
    public DateFormat DayHeaderFormat { get => Get(CalendarOptionKeys.DayHeaderFormat); set => Set(CalendarOptionKeys.DayHeaderFormat, value); }
    /// <summary>The format of the date in the cells of day grid views (option dayCellFormat).</summary>
    public DateFormat DayCellFormat { get => Get(CalendarOptionKeys.DayCellFormat); set => Set(CalendarOptionKeys.DayCellFormat, value); }
    /// <summary>The format of the date in the title of the "+N more" popup (option dayPopoverFormat).</summary>
    public DateFormat DayPopoverFormat { get => Get(CalendarOptionKeys.DayPopoverFormat); set => Set(CalendarOptionKeys.DayPopoverFormat, value); }
    /// <summary>The format of the time of events, applied as a range when the end is shown (option eventTimeFormat).</summary>
    public DateFormat EventTimeFormat { get => Get(CalendarOptionKeys.EventTimeFormat); set => Set(CalendarOptionKeys.EventTimeFormat, value); }
    /// <summary>The toolbar items (option headerToolbar) as "start | center | end": title, prev, next, today, view names and custom buttons; commas join a button group.</summary>
    public HeaderToolbar HeaderToolbar { get => Get(CalendarOptionKeys.HeaderToolbar); set => Set(CalendarOptionKeys.HeaderToolbar, value); }
    /// <summary>The texts of the toolbar buttons by name: today, prev, next, close and view names (option buttonText); they replace the built-in texts.</summary>
    public IReadOnlyDictionary<string, string> ButtonText { get => Get(CalendarOptionKeys.ButtonText); set => Set(CalendarOptionKeys.ButtonText, value); }
    /// <summary>The buttons the header toolbar can name besides the built-in ones, by name (option customButtons).</summary>
    public IReadOnlyDictionary<string, CustomButton> CustomButtons { get => Get(CalendarOptionKeys.CustomButtons); set => Set(CalendarOptionKeys.CustomButtons, value); }
    /// <summary>The texts drawn on buttons, by name: prev and next ("‹" and "›" by default), and expand and collapse of resource timelines ("+" and "−"); reference option icons.</summary>
    public IReadOnlyDictionary<string, string> Icons { get => Get(CalendarOptionKeys.Icons); set => Set(CalendarOptionKeys.Icons, value); }
    /// <summary>A function that returns the text of an event in place of its time and title (option eventContent); a null result keeps the default text.</summary>
    public Func<EventContentInfo, string?>? EventContent { get => Get(CalendarOptionKeys.EventContent); set => Set(CalendarOptionKeys.EventContent, value); }
    /// <summary>Limit the events of a day cell to its height and show "+N more" (option dayMaxEvents).</summary>
    public bool DayMaxEvents { get => Get(CalendarOptionKeys.DayMaxEvents); set => Set(CalendarOptionKeys.DayMaxEvents, value); }
    /// <summary>The vertical gap between events in day grids, in pixels at 96 DPI (option eventGap, default 1).</summary>
    public double EventGap { get => Get(CalendarOptionKeys.EventGap); set => Set(CalendarOptionKeys.EventGap, value); }
    /// <summary>Show week numbers (option weekNumbers).</summary>
    public bool WeekNumbers { get => Get(CalendarOptionKeys.WeekNumbers); set => Set(CalendarOptionKeys.WeekNumbers, value); }
    /// <summary>A function that returns the week number text from the week number and a date of that week (option weekNumberContent); null means "W" and two digits.</summary>
    public Func<int, DateTime, string>? WeekNumberContent { get => Get(CalendarOptionKeys.WeekNumberContent); set => Set(CalendarOptionKeys.WeekNumberContent, value); }
    /// <summary>A function that returns the text of the "+N more" link from the number of hidden events (option moreLinkContent); null means the built-in text.</summary>
    public Func<int, string>? MoreLinkContent { get => Get(CalendarOptionKeys.MoreLinkContent); set => Set(CalendarOptionKeys.MoreLinkContent, value); }
    /// <summary>The default background and border color of events (option eventColor), as CSS text: #3788D8 or red.</summary>
    public string? EventColor { get => Get(CalendarOptionKeys.EventColor); set => Set(CalendarOptionKeys.EventColor, value); }
    /// <summary>The default background color of events (option eventBackgroundColor), as CSS text; wins over <see cref="EventColor"/>.</summary>
    public string? EventBackgroundColor { get => Get(CalendarOptionKeys.EventBackgroundColor); set => Set(CalendarOptionKeys.EventBackgroundColor, value); }
    /// <summary>The default text color of events (option eventTextColor), as CSS text.</summary>
    public string? EventTextColor { get => Get(CalendarOptionKeys.EventTextColor); set => Set(CalendarOptionKeys.EventTextColor, value); }
    /// <summary>Show the all-day row (option allDaySlot).</summary>
    public bool AllDaySlot { get => Get(CalendarOptionKeys.AllDaySlot); set => Set(CalendarOptionKeys.AllDaySlot, value); }
    /// <summary>The text of the all-day row label (option allDayContent); null means the default.</summary>
    public string? AllDayContent { get => Get(CalendarOptionKeys.AllDayContent); set => Set(CalendarOptionKeys.AllDayContent, value); }
    /// <summary>The length of a time slot (option slotDuration).</summary>
    public CalendarDuration SlotDuration { get => Get(CalendarOptionKeys.SlotDuration); set => Set(CalendarOptionKeys.SlotDuration, value); }
    /// <summary>The height of a time slot in pixels at 96 DPI (option slotHeight).</summary>
    public double SlotHeight { get => Get(CalendarOptionKeys.SlotHeight); set => Set(CalendarOptionKeys.SlotHeight, value); }
    /// <summary>The interval of the time labels (option slotLabelInterval); null lets the view choose: every second slot when a slot is shorter than an hour, else every slot.</summary>
    public CalendarDuration? SlotLabelInterval { get => Get(CalendarOptionKeys.SlotLabelInterval); set => Set(CalendarOptionKeys.SlotLabelInterval, value); }
    /// <summary>The format of the time labels of time grid and timeline views (option slotLabelFormat).</summary>
    public DateFormat SlotLabelFormat { get => Get(CalendarOptionKeys.SlotLabelFormat); set => Set(CalendarOptionKeys.SlotLabelFormat, value); }
    /// <summary>The first time shown (option slotMinTime).</summary>
    public CalendarDuration SlotMinTime { get => Get(CalendarOptionKeys.SlotMinTime); set => Set(CalendarOptionKeys.SlotMinTime, value); }
    /// <summary>The last time shown (option slotMaxTime); may exceed 24 hours.</summary>
    public CalendarDuration SlotMaxTime { get => Get(CalendarOptionKeys.SlotMaxTime); set => Set(CalendarOptionKeys.SlotMaxTime, value); }
    /// <summary>The time scrolled to when a view opens (option scrollTime).</summary>
    public CalendarDuration ScrollTime { get => Get(CalendarOptionKeys.ScrollTime); set => Set(CalendarOptionKeys.ScrollTime, value); }
    /// <summary>Widen slotMinTime and slotMaxTime to the timed events shown, within 24 hours (option flexibleSlotTimeLimits).</summary>
    public bool FlexibleSlotTimeLimits { get => Get(CalendarOptionKeys.FlexibleSlotTimeLimits); set => Set(CalendarOptionKeys.FlexibleSlotTimeLimits, value); }
    /// <summary>Draw a line at the current time (option nowIndicator).</summary>
    public bool NowIndicator { get => Get(CalendarOptionKeys.NowIndicator); set => Set(CalendarOptionKeys.NowIndicator, value); }
    /// <summary>Let timed events overlap each other (option slotEventOverlap).</summary>
    public bool SlotEventOverlap { get => Get(CalendarOptionKeys.SlotEventOverlap); set => Set(CalendarOptionKeys.SlotEventOverlap, value); }
    /// <summary>The resources of the resource views, in tree order (option resources). Assign a new list to change them.</summary>
    public IReadOnlyList<ResourceInput> Resources { get => Get(CalendarOptionKeys.Resources); set => Set(CalendarOptionKeys.Resources, value); }
    /// <summary>In resource time grids, show the dates above the resources (option datesAboveResources).</summary>
    public bool DatesAboveResources { get => Get(CalendarOptionKeys.DatesAboveResources); set => Set(CalendarOptionKeys.DatesAboveResources, value); }
    /// <summary>Hide the events that belong to none of the resources (option filterEventsWithResources).</summary>
    public bool FilterEventsWithResources { get => Get(CalendarOptionKeys.FilterEventsWithResources); set => Set(CalendarOptionKeys.FilterEventsWithResources, value); }
    /// <summary>In resource views, hide the resources without events (option filterResourcesWithEvents).</summary>
    public bool FilterResourcesWithEvents { get => Get(CalendarOptionKeys.FilterResourcesWithEvents); set => Set(CalendarOptionKeys.FilterResourcesWithEvents, value); }
    /// <summary>A function that returns the text of a resource label (option resourceLabelContent); null, or a null result, means the resource title.</summary>
    public Func<ResourceLabelInfo, string?>? ResourceLabelContent { get => Get(CalendarOptionKeys.ResourceLabelContent); set => Set(CalendarOptionKeys.ResourceLabelContent, value); }
    /// <summary>The width of a time slot in timelines, in DIP (option slotWidth, default 32).</summary>
    public double SlotWidth { get => Get(CalendarOptionKeys.SlotWidth); set => Set(CalendarOptionKeys.SlotWidth, value); }
    /// <summary>The format of the month row of timelineMonth / timelineYear (option monthHeaderFormat, default month long).</summary>
    public DateFormat MonthHeaderFormat { get => Get(CalendarOptionKeys.MonthHeaderFormat); set => Set(CalendarOptionKeys.MonthHeaderFormat, value); }
    /// <summary>In resource timelines, show the children of resources with children at first (option resourcesInitiallyExpanded, default true).</summary>
    public bool ResourcesInitiallyExpanded { get => Get(CalendarOptionKeys.ResourcesInitiallyExpanded); set => Set(CalendarOptionKeys.ResourcesInitiallyExpanded, value); }
    /// <summary>The format of the text at the start of a day heading in list views (option listDayFormat).</summary>
    public DateFormat ListDayFormat { get => Get(CalendarOptionKeys.ListDayFormat); set => Set(CalendarOptionKeys.ListDayFormat, value); }
    /// <summary>The format of the text at the end of a day heading in list views (option listDaySideFormat).</summary>
    public DateFormat ListDaySideFormat { get => Get(CalendarOptionKeys.ListDaySideFormat); set => Set(CalendarOptionKeys.ListDaySideFormat, value); }
    /// <summary>The text of list views without events (option noEventsContent); null means the default.</summary>
    public string? NoEventsContent { get => Get(CalendarOptionKeys.NoEventsContent); set => Set(CalendarOptionKeys.NoEventsContent, value); }
    /// <summary>Called when the "no events" text of a list view is clicked (option noEventsClick).</summary>
    public Action<CalendarView>? NoEventsClick { get => Get(CalendarOptionKeys.NoEventsClick); set => Set(CalendarOptionKeys.NoEventsClick, value); }
    /// <summary>Events can be dragged and resized (option editable).</summary>
    public bool Editable { get => Get(CalendarOptionKeys.Editable); set => Set(CalendarOptionKeys.Editable, value); }
    /// <summary>Whether events can be dragged (option eventStartEditable); null leaves it to <see cref="Editable"/>.</summary>
    public bool? EventStartEditable { get => Get(CalendarOptionKeys.EventStartEditable); set => Set(CalendarOptionKeys.EventStartEditable, value); }
    /// <summary>Whether events can be resized (option eventDurationEditable); null leaves it to <see cref="Editable"/>.</summary>
    public bool? EventDurationEditable { get => Get(CalendarOptionKeys.EventDurationEditable); set => Set(CalendarOptionKeys.EventDurationEditable, value); }
    /// <summary>Events can be resized from their start too (option eventResizableFromStart).</summary>
    public bool EventResizableFromStart { get => Get(CalendarOptionKeys.EventResizableFromStart); set => Set(CalendarOptionKeys.EventResizableFromStart, value); }
    /// <summary>How far the pointer must move, in pixels, before a press on an event becomes a drag (option eventDragMinDistance, default 5).</summary>
    public double EventDragMinDistance { get => Get(CalendarOptionKeys.EventDragMinDistance); set => Set(CalendarOptionKeys.EventDragMinDistance, value); }
    /// <summary>Days and times can be selected by dragging (option selectable).</summary>
    public bool Selectable { get => Get(CalendarOptionKeys.Selectable); set => Set(CalendarOptionKeys.Selectable, value); }
    /// <summary>How far the pointer must move, in pixels, before a press becomes a selection (option selectMinDistance, default 5).</summary>
    public double SelectMinDistance { get => Get(CalendarOptionKeys.SelectMinDistance); set => Set(CalendarOptionKeys.SelectMinDistance, value); }
    /// <summary>The color of the selected range (option selectBackgroundColor), as CSS text.</summary>
    public string? SelectBackgroundColor { get => Get(CalendarOptionKeys.SelectBackgroundColor); set => Set(CalendarOptionKeys.SelectBackgroundColor, value); }
    /// <summary>The time step of drags, resizes and selections (option snapDuration); null means the slot duration.</summary>
    public CalendarDuration? SnapDuration { get => Get(CalendarOptionKeys.SnapDuration); set => Set(CalendarOptionKeys.SnapDuration, value); }
    /// <summary>A function that returns false to refuse a position while an event is dragged (option dragConstraint).</summary>
    public Func<EventChangeEventArgs, bool>? DragConstraint { get => Get(CalendarOptionKeys.DragConstraint); set => Set(CalendarOptionKeys.DragConstraint, value); }
    /// <summary>A function that returns false to refuse a size while an event is resized (option resizeConstraint).</summary>
    public Func<EventChangeEventArgs, bool>? ResizeConstraint { get => Get(CalendarOptionKeys.ResizeConstraint); set => Set(CalendarOptionKeys.ResizeConstraint, value); }
    /// <summary>A function that returns false to refuse a range while selecting (option selectConstraint).</summary>
    public Func<SelectEventArgs, bool>? SelectConstraint { get => Get(CalendarOptionKeys.SelectConstraint); set => Set(CalendarOptionKeys.SelectConstraint, value); }
    /// <summary>Clear the selection on a click elsewhere in the calendar (option unselectAuto).</summary>
    public bool UnselectAuto { get => Get(CalendarOptionKeys.UnselectAuto); set => Set(CalendarOptionKeys.UnselectAuto, value); }
    /// <summary>Scroll when dragging near the edge (option dragScroll).</summary>
    public bool DragScroll { get => Get(CalendarOptionKeys.DragScroll); set => Set(CalendarOptionKeys.DragScroll, value); }
    /// <summary>Show a pointer event under the mouse in time grids (option pointer).</summary>
    public bool Pointer { get => Get(CalendarOptionKeys.Pointer); set => Set(CalendarOptionKeys.Pointer, value); }
}
