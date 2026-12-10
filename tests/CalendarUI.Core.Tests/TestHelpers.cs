using System;
using System.Globalization;

namespace CalendarUI.Core.Tests;

internal sealed class FixedClock : ICalendarClock
{
    public FixedClock(DateTime now) => Now = now;

    public DateTime Now { get; set; }
}

internal static class T
{
    /// <summary>Parse "yyyy-MM-dd[THH:mm[:ss]]" as a wall time.</summary>
    public static DateTime D(string s) => DateTime.ParseExact(s,
        new[] { "yyyy-MM-dd", "yyyy-MM-dd'T'HH:mm", "yyyy-MM-dd'T'HH:mm:ss" },
        CultureInfo.InvariantCulture, DateTimeStyles.None);

    public static string Str(DateTime d) => DateMath.ToIsoString(d);

    /// <summary>Thursday 10 December 2026, 09:30.</summary>
    public static FixedClock Clock() => new(D("2026-12-10T09:30"));
}
