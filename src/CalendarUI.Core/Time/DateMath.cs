using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CalendarUI;

/// <summary>
/// Date arithmetic on wall times (<see cref="DateTime"/> with <see cref="DateTimeKind.Unspecified"/>).
/// Port of refs/calendar/packages/core/src/lib/date.js. The reference stores wall times in the UTC fields
/// of a JS Date, so its arithmetic is never affected by DST; plain DateTime arithmetic behaves the same.
/// </summary>
public static class DateMath
{
    /// <summary>The number of seconds in a day (86400).</summary>
    public const int DayInSeconds = 86400;

    private static readonly Regex OffsetPattern = new(@"(?:Z|([+-])(\d{2}):?(\d{2}))$", RegexOptions.CultureInvariant);
    private static readonly Regex DigitsPattern = new(@"\d+", RegexOptions.CultureInvariant);

    /// <summary>
    /// Read a DateTime as a wall time: a UTC value is converted to local time (as a JS Date is an instant
    /// read by its local fields), any other value keeps its fields. The result is always Unspecified.
    /// </summary>
    public static DateTime Wall(DateTime date) =>
        DateTime.SpecifyKind(date.Kind == DateTimeKind.Utc ? date.ToLocalTime() : date, DateTimeKind.Unspecified);

    /// <summary>The start of the day of the date, as a wall time (see <see cref="Wall"/>).</summary>
    public static DateTime Midnight(DateTime date) => Wall(date).Date;

    /// <summary>Add whole days (one by default) to the date.</summary>
    public static DateTime AddDays(DateTime date, int days = 1) => date.AddDays(days);

    /// <summary>
    /// Add a duration <paramref name="x"/> times, with the reference semantics (date.js addDuration):
    /// years are set first (Feb 29 + 1 year rolls over to Mar 1), then months clamp to the last day of a
    /// shorter month (Jan 31 + 1 month = Feb 28), then days, then seconds.
    /// </summary>
    public static DateTime AddDuration(DateTime date, CalendarDuration duration, int x = 1)
    {
        var time = date.TimeOfDay;
        var kind = date.Kind;

        // date.setUTCFullYear(year + x * years): the day can overflow into the next month
        date = SetYearMonthDay(date.Year + x * duration.Years, date.Month - 1, date.Day, time);

        // date.setUTCMonth(month + x * months), then step back until the month is the expected one
        var month = date.Month - 1 + x * duration.Months;
        var expected = ((month % 12) + 12) % 12;
        date = SetYearMonthDay(date.Year, month, date.Day, time);
        while (date.Month - 1 != expected)
        {
            date = date.AddDays(-1);
        }

        date = date.AddDays(x * duration.Days).AddSeconds((double)x * duration.Seconds);
        return DateTime.SpecifyKind(date, kind);
    }

    /// <summary>Subtract a duration <paramref name="x"/> times, with the semantics of <see cref="AddDuration"/>.</summary>
    public static DateTime SubtractDuration(DateTime date, CalendarDuration duration, int x = 1) =>
        AddDuration(date, duration, -x);

    /// <summary>The given day of week on or after the date.</summary>
    public static DateTime NextClosestDay(DateTime date, DayOfWeek day)
    {
        var diff = (int)day - (int)date.DayOfWeek;
        return date.AddDays(diff >= 0 ? diff : diff + 7);
    }

    /// <summary>The given day of week on or before the date.</summary>
    public static DateTime PrevClosestDay(DateTime date, DayOfWeek day)
    {
        var diff = (int)day - (int)date.DayOfWeek;
        return date.AddDays(diff <= 0 ? diff : diff - 7);
    }

    /// <summary>Move forward by the duration, then skip hidden days (the next button).</summary>
    public static DateTime NextDate(DateTime date, CalendarDuration duration, IReadOnlyCollection<DayOfWeek> hiddenDays) =>
        SkipHiddenDays(AddDuration(date, duration), hiddenDays, 1);

    /// <summary>Move backward by the duration, then skip hidden days (the prev button).</summary>
    public static DateTime PrevDate(DateTime date, CalendarDuration duration, IReadOnlyCollection<DayOfWeek> hiddenDays) =>
        SkipHiddenDays(SubtractDuration(date, duration), hiddenDays, -1);

    /// <summary>
    /// Week number: western (week containing Jan 1 is week 1) when the week starts on Sunday, ISO otherwise.
    /// </summary>
    public static int GetWeekNumber(DateTime date, DayOfWeek firstDay)
    {
        date = date.Date;
        if (firstDay == DayOfWeek.Sunday)
        {
            // Nearest Saturday
            date = date.AddDays(6 - (int)date.DayOfWeek);
        }
        else
        {
            // Nearest Thursday, Sunday counts as 7
            var day = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
            date = date.AddDays(4 - day);
        }
        var yearStart = new DateTime(date.Year, 1, 1);
        return (int)Math.Ceiling(((date - yearStart).TotalDays + 1) / 7);
    }

    /// <summary>ISO string without offset, "yyyy-MM-ddTHH:mm:ss" (reference toISOString).</summary>
    public static string ToIsoString(DateTime date) =>
        date.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);

    /// <summary>
    /// Parse an ISO 8601 string as the reference does (date.js createDate for strings):
    /// the numbers are read as year, month, day[, hour, minute, second]. A string with an offset
    /// ("Z", "+02:00", "+0200") is a moment and is converted to local wall time, which is what the
    /// reference does with its default timeZone 'local'. A string without one is a wall time.
    /// </summary>
    /// <param name="text">The string.</param>
    /// <param name="dateOnly">Whether the string has no time part (10 characters or fewer, reference noTimePart).</param>
    public static DateTime ParseIso(string text, out bool dateOnly)
    {
        if (text is null) throw new ArgumentNullException(nameof(text));
        dateOnly = text.Length <= 10;

        var body = text;
        TimeSpan? offset = null;
        var match = OffsetPattern.Match(text);
        if (match.Success)
        {
            body = text.Substring(0, match.Index);
            offset = match.Groups[1].Success
                ? TimeSpan.FromMinutes(
                    (match.Groups[1].Value == "-" ? -1 : 1) *
                    (int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture) * 60 +
                     int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture)))
                : TimeSpan.Zero;
        }

        var parts = DigitsPattern.Matches(body);
        if (parts.Count < 3) throw new FormatException($"Invalid ISO date '{text}'.");
        int Part(int i) => i < parts.Count ? int.Parse(parts[i].Value, CultureInfo.InvariantCulture) : 0;

        var wall = new DateTime(Part(0), 1, 1).AddMonths(Part(1) - 1).AddDays(Part(2) - 1)
            .AddHours(Part(3)).AddMinutes(Part(4)).AddSeconds(Part(5));

        return offset.HasValue
            ? DateTime.SpecifyKind(new DateTimeOffset(wall, offset.Value).LocalDateTime, DateTimeKind.Unspecified)
            : wall;
    }

    /// <summary>Parse an ISO 8601 string into a wall time; see the overload that also reports whether the string is date-only.</summary>
    public static DateTime ParseIso(string text) => ParseIso(text, out _);

    /// <summary>JS setUTCFullYear/setUTCMonth semantics: month and day overflow roll over.</summary>
    private static DateTime SetYearMonthDay(int year, int month0, int day, TimeSpan time)
    {
        year += FloorDiv(month0, 12);
        month0 = ((month0 % 12) + 12) % 12;
        return new DateTime(year, month0 + 1, 1).AddDays(day - 1).Add(time);
    }

    private static int FloorDiv(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);

    private static DateTime SkipHiddenDays(DateTime date, IReadOnlyCollection<DayOfWeek> hiddenDays, int step)
    {
        if (hiddenDays.Count > 0 && hiddenDays.Count < 7)
        {
            while (Contains(hiddenDays, date.DayOfWeek))
            {
                date = date.AddDays(step);
            }
        }
        return date;
    }

    internal static bool Contains(IReadOnlyCollection<DayOfWeek> days, DayOfWeek day)
    {
        foreach (var d in days)
        {
            if (d == day) return true;
        }
        return false;
    }
}
