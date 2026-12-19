using System;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>The kind of layout a view uses.</summary>
public enum ViewFamily
{
    /// <summary>Days as cells with the events stacked in them (dayGridMonth, dayGridWeek, dayGridDay).</summary>
    DayGrid,
    /// <summary>A column per day with the time running vertically (timeGridWeek, timeGridDay and the resource time grids).</summary>
    TimeGrid,
    /// <summary>The events as a list under day headings (listDay, listWeek, listMonth, listYear).</summary>
    List,

    /// <summary>Time (or days) laid out horizontally, one row per resource (plugins/timeline, resource-timeline).</summary>
    Timeline,
}

/// <summary>
/// A built-in view: its layout family, its option defaults (reference views[name] in each plugin's
/// createOptions) and how it widens the current range into the active range.
/// </summary>
public sealed class ViewDefinition
{
    internal ViewDefinition(string name, ViewFamily family, OptionSet defaults,
        Func<CalendarEngine, DateRange, DateRange>? activeRange = null, bool hasResources = false)
    {
        Name = name;
        Family = family;
        HasResources = hasResources;
        Defaults = defaults;
        ActiveRange = activeRange;
    }

    /// <summary>The view name, e.g. <c>dayGridMonth</c>.</summary>
    public string Name { get; }
    /// <summary>The kind of layout the view uses.</summary>
    public ViewFamily Family { get; }

    /// <summary>The view shows resources (resourceTimeGrid…, resourceTimeline…).</summary>
    public bool HasResources { get; }
    internal OptionSet Defaults { get; }
    internal Func<CalendarEngine, DateRange, DateRange>? ActiveRange { get; }
}

/// <summary>The names and definitions of the built-in views; the names are the values of the view option.</summary>
public static class BuiltInViews
{
    /// <summary>A month as a grid of day cells, in whole weeks.</summary>
    public const string DayGridMonth = "dayGridMonth";
    /// <summary>A week as a row of day cells.</summary>
    public const string DayGridWeek = "dayGridWeek";
    /// <summary>One day as a single day cell.</summary>
    public const string DayGridDay = "dayGridDay";
    /// <summary>A week with a column per day and the time running vertically.</summary>
    public const string TimeGridWeek = "timeGridWeek";
    /// <summary>One day as a column with the time running vertically.</summary>
    public const string TimeGridDay = "timeGridDay";
    /// <summary>The events of a day as a list.</summary>
    public const string ListDay = "listDay";
    /// <summary>The events of a week as a list under day headings.</summary>
    public const string ListWeek = "listWeek";
    /// <summary>The events of a month as a list under day headings.</summary>
    public const string ListMonth = "listMonth";
    /// <summary>The events of a year as a list under day headings.</summary>
    public const string ListYear = "listYear";
    /// <summary>timeGridDay with a column per resource.</summary>
    public const string ResourceTimeGridDay = "resourceTimeGridDay";
    /// <summary>timeGridWeek with a column per resource (or per day under each resource, option datesAboveResources).</summary>
    public const string ResourceTimeGridWeek = "resourceTimeGridWeek";
    /// <summary>A day of time slots laid out horizontally.</summary>
    public const string TimelineDay = "timelineDay";
    /// <summary>A week of time slots laid out horizontally.</summary>
    public const string TimelineWeek = "timelineWeek";
    /// <summary>A month laid out horizontally, a column per day.</summary>
    public const string TimelineMonth = "timelineMonth";
    /// <summary>A year laid out horizontally, a column per day, with a month row.</summary>
    public const string TimelineYear = "timelineYear";
    /// <summary>timelineDay with a row per resource.</summary>
    public const string ResourceTimelineDay = "resourceTimelineDay";
    /// <summary>timelineWeek with a row per resource.</summary>
    public const string ResourceTimelineWeek = "resourceTimelineWeek";
    /// <summary>timelineMonth with a row per resource.</summary>
    public const string ResourceTimelineMonth = "resourceTimelineMonth";
    /// <summary>timelineYear with a row per resource.</summary>
    public const string ResourceTimelineYear = "resourceTimelineYear";

    private static readonly Dictionary<string, ViewDefinition> Definitions = Create();

    /// <summary>The names of all built-in views.</summary>
    public static IEnumerable<string> Names => Definitions.Keys;

    /// <summary>Gets the definition of a built-in view; false when the name is not one (names are case-sensitive).</summary>
    public static bool TryGet(string name, out ViewDefinition definition) =>
        Definitions.TryGetValue(name, out definition!);

    private static Dictionary<string, ViewDefinition> Create()
    {
        var result = new Dictionary<string, ViewDefinition>(StringComparer.Ordinal);

        void Add(string name, ViewFamily family, CalendarDuration duration, Action<OptionSet>? configure = null,
            Func<CalendarEngine, DateRange, DateRange>? activeRange = null, bool resources = false)
        {
            var defaults = new OptionSet();
            defaults.Set(CalendarOptionKeys.Duration, duration);
            configure?.Invoke(defaults);
            result.Add(name, new ViewDefinition(name, family, defaults, activeRange, resources));
        }

        // plugins/day-grid/index.js
        Add(DayGridMonth, ViewFamily.DayGrid, CalendarDuration.FromMonths(1), o =>
        {
            o.Set(CalendarOptionKeys.DisplayEventEnd, false);
            o.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.WeekdayShort);
            o.Set(CalendarOptionKeys.TitleFormat, DateFormat.YearMonth);
        }, MonthActiveRange);
        Add(DayGridWeek, ViewFamily.DayGrid, CalendarDuration.FromWeeks(1),
            o => o.Set(CalendarOptionKeys.DisplayEventEnd, false));
        Add(DayGridDay, ViewFamily.DayGrid, CalendarDuration.FromDays(1), o =>
        {
            o.Set(CalendarOptionKeys.DisplayEventEnd, false);
            o.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.WeekdayLong);
        });

        // plugins/time-grid/index.js
        Add(TimeGridWeek, ViewFamily.TimeGrid, CalendarDuration.FromWeeks(1), activeRange: TimeGridActiveRange);
        Add(TimeGridDay, ViewFamily.TimeGrid, CalendarDuration.FromDays(1), o =>
        {
            o.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.WeekdayLong);
            o.Set(CalendarOptionKeys.TitleFormat, DateFormat.LongDate);
        }, TimeGridActiveRange);

        // plugins/list/index.js
        Add(ListDay, ViewFamily.List, CalendarDuration.FromDays(1),
            o => o.Set(CalendarOptionKeys.TitleFormat, DateFormat.LongDate));
        Add(ListWeek, ViewFamily.List, CalendarDuration.FromWeeks(1));
        Add(ListMonth, ViewFamily.List, CalendarDuration.FromMonths(1),
            o => o.Set(CalendarOptionKeys.TitleFormat, DateFormat.YearMonth));
        Add(ListYear, ViewFamily.List, CalendarDuration.FromYears(1),
            o => o.Set(CalendarOptionKeys.TitleFormat, DateFormat.Year));

        // plugins/resource-time-grid/index.js (createTimeGridViews with the 'resourceTimeGrid' prefix)
        Add(ResourceTimeGridWeek, ViewFamily.TimeGrid, CalendarDuration.FromWeeks(1), activeRange: TimeGridActiveRange, resources: true);
        Add(ResourceTimeGridDay, ViewFamily.TimeGrid, CalendarDuration.FromDays(1), o =>
        {
            o.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.WeekdayLong);
            o.Set(CalendarOptionKeys.TitleFormat, DateFormat.LongDate);
        }, TimeGridActiveRange, resources: true);

        // plugins/timeline/options.js createTimelineViews ('timeline' and 'resourceTimeline' prefixes)
        foreach (var (prefix, resources) in new[] { ("timeline", false), ("resourceTimeline", true) })
        {
            Add(prefix + "Day", ViewFamily.Timeline, CalendarDuration.FromDays(1), o =>
            {
                o.Set(CalendarOptionKeys.DisplayEventEnd, false);
                o.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.WeekdayLong);
                o.Set(CalendarOptionKeys.TitleFormat, DateFormat.LongDate);
            }, TimeGridActiveRange, resources);
            Add(prefix + "Week", ViewFamily.Timeline, CalendarDuration.FromWeeks(1),
                o => o.Set(CalendarOptionKeys.DisplayEventEnd, false), TimeGridActiveRange, resources);
            // The month and year views have a slot per day (monthViewOptions)
            void Month(OptionSet o, DateFormat title)
            {
                o.Set(CalendarOptionKeys.DisplayEventEnd, false);
                o.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.WeekdayShortDay);
                o.Set(CalendarOptionKeys.SlotDuration, CalendarDuration.FromDays(1));
                o.Set(CalendarOptionKeys.TitleFormat, title);
            }
            Add(prefix + "Month", ViewFamily.Timeline, CalendarDuration.FromMonths(1), o => Month(o, DateFormat.YearMonth),
                resources: resources);
            Add(prefix + "Year", ViewFamily.Timeline, CalendarDuration.FromYears(1), o => Month(o, DateFormat.Year),
                resources: resources);
        }

        return result;
    }

    /// <summary>
    /// With slotMaxTime past midnight the last day shows the next morning, so the active range ends later
    /// (plugins/time-grid/lib.js setExtensions).
    /// </summary>
    private static DateRange TimeGridActiveRange(CalendarEngine engine, DateRange range)
    {
        var max = engine.GetOption(CalendarOptionKeys.SlotMaxTime);
        if (max.Days == 0 && max.Seconds <= 86400) return range;
        var end = DateMath.AddDuration(range.End.AddDays(-1), max);
        var start2 = end.AddDays(-1);
        return new DateRange(start2 < range.Start ? start2 : range.Start, end);
    }

    /// <summary>The month view shows whole weeks (plugins/day-grid/index.js initMonthViewComponent).</summary>
    private static DateRange MonthActiveRange(CalendarEngine engine, DateRange range)
    {
        var firstDay = engine.GetOption(CalendarOptionKeys.FirstDay);
        return new DateRange(DateMath.PrevClosestDay(range.Start, firstDay), DateMath.NextClosestDay(range.End, firstDay));
    }
}
