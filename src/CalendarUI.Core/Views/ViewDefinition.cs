using System;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>The kind of layout a view uses.</summary>
public enum ViewFamily
{
    DayGrid,
    TimeGrid,
    List,
}

/// <summary>
/// A built-in view: its layout family, its option defaults (reference views[name] in each plugin's
/// createOptions) and how it widens the current range into the active range.
/// </summary>
public sealed class ViewDefinition
{
    internal ViewDefinition(string name, ViewFamily family, OptionSet defaults,
        Func<CalendarEngine, DateRange, DateRange>? activeRange = null)
    {
        Name = name;
        Family = family;
        Defaults = defaults;
        ActiveRange = activeRange;
    }

    public string Name { get; }
    public ViewFamily Family { get; }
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

    private static readonly Dictionary<string, ViewDefinition> Definitions = Create();

    public static IEnumerable<string> Names => Definitions.Keys;

    public static bool TryGet(string name, out ViewDefinition definition) =>
        Definitions.TryGetValue(name, out definition!);

    private static Dictionary<string, ViewDefinition> Create()
    {
        var result = new Dictionary<string, ViewDefinition>(StringComparer.Ordinal);

        void Add(string name, ViewFamily family, CalendarDuration duration, Action<OptionSet>? configure = null,
            Func<CalendarEngine, DateRange, DateRange>? activeRange = null)
        {
            var defaults = new OptionSet();
            defaults.Set(CalendarOptionKeys.Duration, duration);
            configure?.Invoke(defaults);
            result.Add(name, new ViewDefinition(name, family, defaults, activeRange));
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

        // plugins/time-grid/index.js (slotMaxTime > 24h widening is added with the slot options in P3)
        Add(TimeGridWeek, ViewFamily.TimeGrid, CalendarDuration.FromWeeks(1));
        Add(TimeGridDay, ViewFamily.TimeGrid, CalendarDuration.FromDays(1), o =>
        {
            o.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.WeekdayLong);
            o.Set(CalendarOptionKeys.TitleFormat, DateFormat.LongDate);
        });

        // plugins/list/index.js
        Add(ListDay, ViewFamily.List, CalendarDuration.FromDays(1),
            o => o.Set(CalendarOptionKeys.TitleFormat, DateFormat.LongDate));
        Add(ListWeek, ViewFamily.List, CalendarDuration.FromWeeks(1));
        Add(ListMonth, ViewFamily.List, CalendarDuration.FromMonths(1),
            o => o.Set(CalendarOptionKeys.TitleFormat, DateFormat.YearMonth));
        Add(ListYear, ViewFamily.List, CalendarDuration.FromYears(1),
            o => o.Set(CalendarOptionKeys.TitleFormat, DateFormat.Year));

        return result;
    }

    /// <summary>The month view shows whole weeks (plugins/day-grid/index.js initMonthViewComponent).</summary>
    private static DateRange MonthActiveRange(CalendarEngine engine, DateRange range)
    {
        var firstDay = engine.GetOption(CalendarOptionKeys.FirstDay);
        return new DateRange(DateMath.PrevClosestDay(range.Start, firstDay), DateMath.NextClosestDay(range.End, firstDay));
    }
}
