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
    public CalendarDuration(int years, int months, int days, long seconds, bool inWeeks = false)
    {
        Years = years;
        Months = months;
        Days = days;
        Seconds = seconds;
        InWeeks = inWeeks;
    }

    public int Years { get; }
    public int Months { get; }
    public int Days { get; }
    public long Seconds { get; }
    public bool InWeeks { get; }

    public bool IsZero => Years == 0 && Months == 0 && Days == 0 && Seconds == 0;

    public static CalendarDuration Zero => default;

    /// <summary>Same as the reference object input: {years, months, weeks, days, hours, minutes, seconds}.</summary>
    public static CalendarDuration Create(
        int years = 0, int months = 0, int weeks = 0, int days = 0, int hours = 0, int minutes = 0, long seconds = 0) =>
        new(years, months, weeks * 7 + days, hours * 3600L + minutes * 60L + seconds, weeks != 0);

    public static CalendarDuration FromYears(int years) => Create(years: years);
    public static CalendarDuration FromMonths(int months) => Create(months: months);
    public static CalendarDuration FromWeeks(int weeks) => Create(weeks: weeks);
    public static CalendarDuration FromDays(int days) => Create(days: days);
    public static CalendarDuration FromSeconds(long seconds) => Create(seconds: seconds);

    /// <summary>A time span becomes seconds only, like a "hh:mm:ss" string.</summary>
    public static CalendarDuration FromTimeSpan(TimeSpan value) => FromSeconds((long)value.TotalSeconds);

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

    public override string ToString() =>
        $"{{years: {Years}, months: {Months}, days: {Days}, seconds: {Seconds}{(InWeeks ? ", inWeeks" : "")}}}";
}
