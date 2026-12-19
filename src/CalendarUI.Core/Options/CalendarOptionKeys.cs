using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CalendarUI;

/// <summary>What the eventFilter option is called with: one event and its context.</summary>
public sealed class EventFilterInfo
{
    internal EventFilterInfo(CalendarEvent @event, int index, IReadOnlyList<CalendarEvent> events, CalendarView view)
    {
        Event = @event;
        Index = index;
        Events = events;
        View = view;
    }

    /// <summary>The event to keep (return true) or hide (return false).</summary>
    public CalendarEvent Event { get; }
    /// <summary>The zero-based index of the event in <see cref="Events"/>.</summary>
    public int Index { get; }
    /// <summary>All the events of the calendar, before filtering.</summary>
    public IReadOnlyList<CalendarEvent> Events { get; }
    /// <summary>The current view.</summary>
    public CalendarView View { get; }
}

/// <summary>
/// All options, named after the reference options (refs/calendar/packages/core/src/storage/options.js and
/// the plugins' createOptions). The default values are the reference defaults; see docs/spec/02-api.md §6.
/// </summary>
public static class CalendarOptionKeys
{
    private static readonly IReadOnlyDictionary<string, string> EmptyTexts = new Dictionary<string, string>();

    // --- Date and range -------------------------------------------------------------------------

    /// <summary>The current date; null means today. Set to midnight.</summary>
    public static readonly CalendarOption<DateTime?> Date =
        new("date", null, d => d.HasValue ? DateMath.Midnight(d.Value) : null);

    /// <summary>The length of the view. Built-in views override it.</summary>
    public static readonly CalendarOption<CalendarDuration> Duration =
        new("duration", CalendarDuration.FromWeeks(1));

    /// <summary>How far prev/next move; null means <see cref="Duration"/>.</summary>
    public static readonly CalendarOption<CalendarDuration?> DateIncrement = new("dateIncrement", null);

    /// <summary>The first day of the week (option firstDay).</summary>
    public static readonly CalendarOption<DayOfWeek> FirstDay = new("firstDay", DayOfWeek.Sunday);

    /// <summary>Days of week that are not displayed. Duplicates are removed.</summary>
    public static readonly CalendarOption<IReadOnlyList<DayOfWeek>> HiddenDays =
        new("hiddenDays", Array.Empty<DayOfWeek>(), days => (days ?? Array.Empty<DayOfWeek>()).Distinct().ToArray());

    /// <summary>Dates that are highlighted. Set to midnight.</summary>
    public static readonly CalendarOption<IReadOnlyList<DateTime>> HighlightedDates =
        new("highlightedDates", Array.Empty<DateTime>(),
            dates => (dates ?? Array.Empty<DateTime>()).Select(DateMath.Midnight).ToArray());

    /// <summary>The dates the user can navigate to and interact with. Bounds are set to midnight.</summary>
    public static readonly CalendarOption<ValidRange> ValidRange =
        new("validRange", CalendarUI.ValidRange.Unbounded, r => r.ToMidnight());

    // --- View ---------------------------------------------------------------------------------------

    /// <summary>The name of the current view, built-in or defined in Views.</summary>
    public static readonly CalendarOption<string> View = new("view", "dayGridMonth");

    /// <summary>Whether the end time of events is displayed. Day grid views turn it off.</summary>
    public static readonly CalendarOption<bool> DisplayEventEnd = new("displayEventEnd", true);

    // --- Locale and formats -------------------------------------------------------------------------

    /// <summary>The culture of texts and date formats (reference locale); null means the current culture.</summary>
    public static readonly CalendarOption<CultureInfo?> Culture = new("locale", null);

    /// <summary>The view title, formatted as a range over the current range (end inclusive).</summary>
    public static readonly CalendarOption<DateFormat> TitleFormat = new("titleFormat", DateFormat.MediumDateRange);

    /// <summary>The format of the day headers of day grid, time grid and timeline views (option dayHeaderFormat).</summary>
    public static readonly CalendarOption<DateFormat> DayHeaderFormat =
        new("dayHeaderFormat", DateFormat.WeekdayShortMonthDay);

    /// <summary>The date in the cells of day grid views.</summary>
    public static readonly CalendarOption<DateFormat> DayCellFormat = new("dayCellFormat", DateFormat.DayNumber);

    /// <summary>The title of the "+N more" popup.</summary>
    public static readonly CalendarOption<DateFormat> DayPopoverFormat = new("dayPopoverFormat", DateFormat.LongDate);

    /// <summary>The time of events; formatted as a range when the end is displayed.</summary>
    public static readonly CalendarOption<DateFormat> EventTimeFormat = new("eventTimeFormat", DateFormat.Time);

    // --- Toolbar ------------------------------------------------------------------------------------

    /// <summary>Items separated by spaces, buttons grouped by commas: "title", "today prev,next", view names.</summary>
    public static readonly CalendarOption<HeaderToolbar> HeaderToolbar = new("headerToolbar", CalendarUI.HeaderToolbar.Default);

    /// <summary>Texts of the toolbar buttons by name (today, prev, next, close, view names). Merged over the built-in texts.</summary>
    public static readonly CalendarOption<IReadOnlyDictionary<string, string>> ButtonText =
        new("buttonText", EmptyTexts, t => t ?? EmptyTexts);

    private static readonly IReadOnlyDictionary<string, CustomButton> EmptyButtons = new Dictionary<string, CustomButton>();

    /// <summary>Buttons the headerToolbar can name besides the built-in ones (customButtons).</summary>
    public static readonly CalendarOption<IReadOnlyDictionary<string, CustomButton>> CustomButtons =
        new("customButtons", EmptyButtons, b => b ?? EmptyButtons);

    /// <summary>The texts drawn on buttons, by name: prev and next ("‹" and "›" by default), and expand and collapse of resource timelines ("+" and "−"); reference option icons.</summary>
    public static readonly CalendarOption<IReadOnlyDictionary<string, string>> Icons =
        new("icons", EmptyTexts, t => t ?? EmptyTexts);

    /// <summary>
    /// The text of an event (eventContent): replaces its time and title where it is not null. Custom drawing goes
    /// through the UI controls (CustomDrawEvent).
    /// </summary>
    public static readonly CalendarOption<Func<EventContentInfo, string?>?> EventContent = new("eventContent", null);

    // --- Day grid -----------------------------------------------------------------------------------

    /// <summary>Limit the events of a day to those that fit into the cell; the rest go under "+N more".</summary>
    public static readonly CalendarOption<bool> DayMaxEvents = new("dayMaxEvents", false);

    /// <summary>Vertical gap between events in day grids, in DIP.</summary>
    public static readonly CalendarOption<double> EventGap = new("eventGap", 1);

    /// <summary>Show week numbers (option weekNumbers).</summary>
    public static readonly CalendarOption<bool> WeekNumbers = new("weekNumbers", false);

    /// <summary>Text of the week number from (week, date); null means "W" and two digits.</summary>
    public static readonly CalendarOption<Func<int, DateTime, string>?> WeekNumberContent = new("weekNumberContent", null);

    /// <summary>Text of the "+N more" link from the number of hidden events; null means the built-in text.</summary>
    public static readonly CalendarOption<Func<int, string>?> MoreLinkContent = new("moreLinkContent", null);

    // --- Time grid (plugins/time-grid/options.js) -----------------------------------------------------

    /// <summary>Show the all-day row above the time slots.</summary>
    public static readonly CalendarOption<bool> AllDaySlot = new("allDaySlot", true);

    /// <summary>Label of the all-day row; null means the built-in text ("All-day" / "終日").</summary>
    public static readonly CalendarOption<string?> AllDayContent = new("allDayContent", null);

    /// <summary>
    /// Length of a slot (reference toSeconds: only <see cref="CalendarDuration.Seconds"/> count). A duration in days only
    /// (as in timelineMonth / timelineYear) makes timeline slots of a day; time grids then use 30 minutes.
    /// </summary>
    public static readonly CalendarOption<CalendarDuration> SlotDuration =
        new("slotDuration", CalendarDuration.FromSeconds(1800), d => IsPositive(d) ? d : CalendarDuration.FromSeconds(1800));

    /// <summary>Height of a slot in DIP.</summary>
    public static readonly CalendarOption<double> SlotHeight = new("slotHeight", 24, h => h > 0 ? h : 24);

    /// <summary>Interval of the slot labels; null means every second slot for slots under an hour, else every slot.</summary>
    public static readonly CalendarOption<CalendarDuration?> SlotLabelInterval = new("slotLabelInterval", null);

    /// <summary>The format of the time labels of time grid and timeline views (option slotLabelFormat).</summary>
    public static readonly CalendarOption<DateFormat> SlotLabelFormat = new("slotLabelFormat", DateFormat.Time);

    /// <summary>First time shown in a day.</summary>
    public static readonly CalendarOption<CalendarDuration> SlotMinTime = new("slotMinTime", CalendarDuration.Zero);

    /// <summary>End of the times shown in a day; may exceed 24 hours to show the next morning.</summary>
    public static readonly CalendarOption<CalendarDuration> SlotMaxTime = new("slotMaxTime", CalendarDuration.FromSeconds(86400));

    /// <summary>Time the view is scrolled to initially.</summary>
    public static readonly CalendarOption<CalendarDuration> ScrollTime = new("scrollTime", CalendarDuration.FromSeconds(6 * 3600));

    /// <summary>Widen slotMinTime/slotMaxTime to the timed events shown (within 24 hours).</summary>
    public static readonly CalendarOption<bool> FlexibleSlotTimeLimits = new("flexibleSlotTimeLimits", false);

    /// <summary>Show a line at the current time in today's column.</summary>
    public static readonly CalendarOption<bool> NowIndicator = new("nowIndicator", false);

    /// <summary>Overlapping timed events overlap visually (wider) instead of sharing the width.</summary>
    public static readonly CalendarOption<bool> SlotEventOverlap = new("slotEventOverlap", true);

    // --- List (plugins/list/index.js) ---------------------------------------------------------------

    /// <summary>Text at the start of a day heading.</summary>
    public static readonly CalendarOption<DateFormat> ListDayFormat = new("listDayFormat", DateFormat.WeekdayLong);

    /// <summary>Text at the end of a day heading.</summary>
    public static readonly CalendarOption<DateFormat> ListDaySideFormat = new("listDaySideFormat", DateFormat.LongDate);

    /// <summary>Text shown when the list has no events; null means the built-in text ("No events" / "予定はありません").</summary>
    public static readonly CalendarOption<string?> NoEventsContent = new("noEventsContent", null);

    /// <summary>Called when the "no events" text is clicked.</summary>
    public static readonly CalendarOption<Action<CalendarView>?> NoEventsClick = new("noEventsClick", null);

    // --- Interaction (plugins/interaction/index.js) ---------------------------------------------------

    /// <summary>Events can be dragged and resized (unless the event or the two options below say otherwise).</summary>
    public static readonly CalendarOption<bool> Editable = new("editable", false);

    /// <summary>
    /// Events can be dragged. Null means <see cref="Editable"/> decides (the reference defaults to true, which makes every
    /// event draggable once its interaction plugin is loaded; here interactions are always present).
    /// </summary>
    public static readonly CalendarOption<bool?> EventStartEditable = new("eventStartEditable", null);

    /// <summary>Events can be resized; null means <see cref="Editable"/> decides.</summary>
    public static readonly CalendarOption<bool?> EventDurationEditable = new("eventDurationEditable", null);

    /// <summary>Events can also be resized from their start.</summary>
    public static readonly CalendarOption<bool> EventResizableFromStart = new("eventResizableFromStart", false);

    /// <summary>How far the pointer moves before a drag starts (otherwise it is a click).</summary>
    public static readonly CalendarOption<double> EventDragMinDistance = new("eventDragMinDistance", 5);

    /// <summary>Days and times can be selected by dragging over them.</summary>
    public static readonly CalendarOption<bool> Selectable = new("selectable", false);

    /// <summary>How far the pointer must move, in pixels, before a press becomes a selection (option selectMinDistance, default 5).</summary>
    public static readonly CalendarOption<double> SelectMinDistance = new("selectMinDistance", 5);

    /// <summary>Color of the selection; null means the theme's event color.</summary>
    public static readonly CalendarOption<string?> SelectBackgroundColor = new("selectBackgroundColor", null);

    /// <summary>The time step of drags, resizes and selections in time grids and timelines; null means slotDuration.</summary>
    public static readonly CalendarOption<CalendarDuration?> SnapDuration = new("snapDuration", null);

    /// <summary>Return false to refuse a position while dragging (the preview stays at the last allowed one).</summary>
    public static readonly CalendarOption<Func<EventChangeEventArgs, bool>?> DragConstraint = new("dragConstraint", null);

    /// <summary>A function that returns false to refuse a size while an event is resized (option resizeConstraint).</summary>
    public static readonly CalendarOption<Func<EventChangeEventArgs, bool>?> ResizeConstraint = new("resizeConstraint", null);

    /// <summary>A function that returns false to refuse a range while selecting (option selectConstraint).</summary>
    public static readonly CalendarOption<Func<SelectEventArgs, bool>?> SelectConstraint = new("selectConstraint", null);

    /// <summary>A click elsewhere in the calendar clears the selection.</summary>
    public static readonly CalendarOption<bool> UnselectAuto = new("unselectAuto", true);

    /// <summary>Scroll the view when the pointer is near its edges while dragging.</summary>
    public static readonly CalendarOption<bool> DragScroll = new("dragScroll", true);

    /// <summary>Show a "pointer" event at the time under the pointer in time grids.</summary>
    public static readonly CalendarOption<bool> Pointer = new("pointer", false);

    // --- Event colors -------------------------------------------------------------------------------

    /// <summary>Shorthand for <see cref="EventBackgroundColor"/>. Colors are CSS-like strings ("#RRGGBB", "red").</summary>
    public static readonly CalendarOption<string?> EventColor = new("eventColor", null);

    /// <summary>The default background color of events (option eventBackgroundColor), as CSS text; wins over <see cref="EventColor"/>.</summary>
    public static readonly CalendarOption<string?> EventBackgroundColor = new("eventBackgroundColor", null);

    /// <summary>The default text color of events (option eventTextColor), as CSS text.</summary>
    public static readonly CalendarOption<string?> EventTextColor = new("eventTextColor", null);

    // --- Events -------------------------------------------------------------------------------------

    /// <summary>The events, used when there are no event sources. Assign a new list to change them.</summary>
    public static readonly CalendarOption<IReadOnlyList<EventInput>> Events =
        new("events", Array.Empty<EventInput>(), e => e ?? Array.Empty<EventInput>());

    /// <summary>The sources events are fetched from for the shown range (option eventSources); when not empty, they are used instead of <see cref="Events"/>.</summary>
    public static readonly CalendarOption<IReadOnlyList<IEventSource>> EventSources =
        new("eventSources", Array.Empty<IEventSource>(), s => s ?? Array.Empty<IEventSource>());

    /// <summary>Do not fetch again when the new range is within the fetched one.</summary>
    public static readonly CalendarOption<bool> LazyFetching = new("lazyFetching", true);

    /// <summary>Return false to hide an event.</summary>
    public static readonly CalendarOption<Func<EventFilterInfo, bool>?> EventFilter = new("eventFilter", null);

    /// <summary>Sort order of events; null means by start, and all-day events first among events with the same start.</summary>
    public static readonly CalendarOption<Comparison<CalendarEvent>?> EventOrder = new("eventOrder", null);

    // --- Resources (plugins/resource-time-grid, resource-timeline) -------------------------------------

    /// <summary>The resources of the resource views, in tree order. Assign a new list to change them.</summary>
    public static readonly CalendarOption<IReadOnlyList<ResourceInput>> Resources =
        new("resources", Array.Empty<ResourceInput>(), r => r ?? Array.Empty<ResourceInput>());

    /// <summary>In resource time grids, dates in the upper header row and resources below them (default: resources above dates).</summary>
    public static readonly CalendarOption<bool> DatesAboveResources = new("datesAboveResources", false);

    /// <summary>Hide the events that belong to none of the resources (in every view).</summary>
    public static readonly CalendarOption<bool> FilterEventsWithResources = new("filterEventsWithResources", false);

    /// <summary>In resource views, hide the resources that have no events in the shown range.</summary>
    public static readonly CalendarOption<bool> FilterResourcesWithEvents = new("filterResourcesWithEvents", false);

    /// <summary>The text of a resource label; null (or a null result) means the resource title.</summary>
    public static readonly CalendarOption<Func<ResourceLabelInfo, string?>?> ResourceLabelContent = new("resourceLabelContent", null);

    /// <summary>In resource timelines, whether resources with children start expanded (unless the resource says otherwise).</summary>
    public static readonly CalendarOption<bool> ResourcesInitiallyExpanded = new("resourcesInitiallyExpanded", true);

    // --- Timeline (plugins/timeline, resource-timeline) ------------------------------------------------

    /// <summary>The width of a time slot in timelines, in DIP (option slotWidth); not positive means 32.</summary>
    public static readonly CalendarOption<double> SlotWidth = new("slotWidth", 32, w => w > 0 ? w : 32);

    /// <summary>The month row of timelineMonth / timelineYear headers (option monthHeaderFormat).</summary>
    public static readonly CalendarOption<DateFormat> MonthHeaderFormat = new("monthHeaderFormat", DateFormat.MonthLong);

    // A duration that goes forward: no negative part, and not zero
    private static bool IsPositive(CalendarDuration d) =>
        d.Years >= 0 && d.Months >= 0 && d.Days >= 0 && d.Seconds >= 0 && !d.IsZero;
}
