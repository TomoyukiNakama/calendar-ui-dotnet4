using System;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>The kind of layout a view uses.</summary>
public enum ViewFamily
{
    DayGrid,
    TimeGrid,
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

    public string Name { get; }
    public ViewFamily Family { get; }

    /// <summary>The view shows resources (resourceTimeGrid…, resourceTimeline…).</summary>
    public bool HasResources { get; }
    internal OptionSet Defaults { get; }
    internal Func<CalendarEngine, DateRange, DateRange>? ActiveRange { get; }
}

public static class BuiltInViews
{
    public const string DayGridMonth = "dayGridMonth";
    public const string DayGridWeek = "dayGridWeek";
    public const string DayGridDay = "dayGridDay";
    public const string TimeGridWeek = "timeGridWeek";
    public const string TimeGridDay = "timeGridDay";
    public const string ListDay = "listDay";
    public const string ListWeek = "listWeek";
    public const string ListMonth = "listMonth";
    public const string ListYear = "listYear";
    public const string ResourceTimeGridDay = "resourceTimeGridDay";
    public const string ResourceTimeGridWeek = "resourceTimeGridWeek";

    private static readonly Dictionary<string, ViewDefinition> Definitions = Create();

    public static IEnumerable<string> Names => Definitions.Keys;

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
