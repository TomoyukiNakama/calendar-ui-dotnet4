using System;
using System.Globalization;

namespace CalendarUI;

/// <summary>
/// A calendar duration, the same structure as the reference Duration object
/// (refs/calendar/packages/core/src/lib/date.js createDuration): weeks are stored as days and
/// <see cref="InWeeks"/> remembers that they were given in weeks; hours and minutes are stored as seconds.
/// </summary>
public readonly record struct CalendarDuration
{
    /// <summary>Creates a duration from its stored parts; <see cref="Create"/> also takes weeks, hours and minutes.</summary>
    /// <param name="years">The years.</param>
    /// <param name="months">The months.</param>
    /// <param name="days">The days, weeks included (7 per week).</param>
    /// <param name="seconds">The time part in seconds.</param>
    /// <param name="inWeeks">The days were given in weeks.</param>
    public CalendarDuration(int years, int months, int days, long seconds, bool inWeeks = false)
    {
        Years = years;
        Months = months;
        Days = days;
        Seconds = seconds;
        InWeeks = inWeeks;
    }

    /// <summary>The years.</summary>
    public int Years { get; }
    /// <summary>The months.</summary>
    public int Months { get; }
    /// <summary>The days; weeks are stored here as 7 days each.</summary>
    public int Days { get; }
    /// <summary>The time part in seconds; hours and minutes are stored here.</summary>
    public long Seconds { get; }
    /// <summary>The duration was given in weeks (its <see cref="Days"/> are weeks times 7).</summary>
    public bool InWeeks { get; }

    /// <summary>Whether every part is zero.</summary>
    public bool IsZero => Years == 0 && Months == 0 && Days == 0 && Seconds == 0;

    /// <summary>The duration of no length.</summary>
    public static CalendarDuration Zero => default;

    /// <summary>Same as the reference object input: {years, months, weeks, days, hours, minutes, seconds}.</summary>
    public static CalendarDuration Create(
        int years = 0, int months = 0, int weeks = 0, int days = 0, int hours = 0, int minutes = 0, long seconds = 0) =>
        new(years, months, weeks * 7 + days, hours * 3600L + minutes * 60L + seconds, weeks != 0);

    /// <summary>A duration of the given number of years.</summary>
    public static CalendarDuration FromYears(int years) => Create(years: years);
    /// <summary>A duration of the given number of months.</summary>
    public static CalendarDuration FromMonths(int months) => Create(months: months);
    /// <summary>A duration of the given number of weeks, stored as days with <see cref="InWeeks"/> set.</summary>
    public static CalendarDuration FromWeeks(int weeks) => Create(weeks: weeks);
    /// <summary>A duration of the given number of days.</summary>
    public static CalendarDuration FromDays(int days) => Create(days: days);
    /// <summary>A duration of the given number of seconds; use it for times of day, e.g. 6 * 3600 for 6:00.</summary>
    public static CalendarDuration FromSeconds(long seconds) => Create(seconds: seconds);

    /// <summary>A time span becomes seconds only, like a "hh:mm:ss" string.</summary>
    public static CalendarDuration FromTimeSpan(TimeSpan value) => FromSeconds((long)value.TotalSeconds);

    /// <summary>A time span as a duration in seconds only, same as <see cref="FromTimeSpan"/>.</summary>
    public static implicit operator CalendarDuration(TimeSpan value) => FromTimeSpan(value);

    /// <summary>Parse "hh[:mm[:ss]]" into seconds, hours may exceed 23 (e.g. "24:00", "36:00:00").</summary>
    public static CalendarDuration Parse(string text)
    {
        if (text is null) throw new ArgumentNullException(nameof(text));
        var parts = text.Split(':');
        if (parts.Length is < 1 or > 3) throw new FormatException($"Invalid duration '{text}', expected hh[:mm[:ss]].");
        long seconds = 0;
        var exp = 2;
        foreach (var part in parts)
        {
            if (!int.TryParse(part, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value))
                throw new FormatException($"Invalid duration '{text}', expected hh[:mm[:ss]].");
            seconds += value * (long)Math.Pow(60, exp--);
        }
        return FromSeconds(seconds);
    }

    /// <summary>The parts in the notation of the reference object, e.g. <c>{years: 0, months: 0, days: 7, seconds: 0, inWeeks}</c>.</summary>
    public override string ToString() =>
        $"{{years: {Years}, months: {Months}, days: {Days}, seconds: {Seconds}{(InWeeks ? ", inWeeks" : "")}}}";
}
