using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CalendarUI;

/// <summary>
/// How a date (or a range of dates) is turned into text: a .NET format string, a delegate, or one of the
/// presets that reproduce the reference defaults (Intl.DateTimeFormat options) from the culture's patterns.
/// en-US and ja-JP match the reference output; other cultures get a close equivalent from their patterns.
/// </summary>
public sealed class DateFormat
{
    private readonly Func<DateTime, CultureInfo, string> _format;
    private readonly Func<DateTime, DateTime, CultureInfo, string>? _formatRange;

    private DateFormat(Func<DateTime, CultureInfo, string> format, Func<DateTime, DateTime, CultureInfo, string>? formatRange = null)
    {
        _format = format;
        _formatRange = formatRange;
    }

    /// <summary>A .NET date format string, e.g. "M/d (ddd)".</summary>
    public static DateFormat FromPattern(string pattern)
    {
        if (pattern is null) throw new ArgumentNullException(nameof(pattern));
        return new DateFormat((d, c) => d.ToString(pattern, c));
    }

    /// <summary>A format computed by a function of the date; the culture is ignored.</summary>
    public static DateFormat FromFunc(Func<DateTime, string> format)
    {
        if (format is null) throw new ArgumentNullException(nameof(format));
        return new DateFormat((d, _) => format(d));
    }

    /// <summary>A format computed by a function of the date and the culture of the calendar.</summary>
    public static DateFormat FromFunc(Func<DateTime, CultureInfo, string> format) =>
        new(format ?? throw new ArgumentNullException(nameof(format)));

    /// <summary>A format for ranges (titleFormat, eventTimeFormat); the end is inclusive for titles.</summary>
    public static DateFormat FromRangeFunc(Func<DateTime, DateTime, CultureInfo, string> formatRange)
    {
        if (formatRange is null) throw new ArgumentNullException(nameof(formatRange));
        return new DateFormat((d, c) => formatRange(d, d, c), formatRange);
    }

    /// <summary>A .NET date format string as a format, same as <see cref="FromPattern"/>.</summary>
    public static implicit operator DateFormat(string pattern) => FromPattern(pattern);

    /// <summary>Formats one date in the culture.</summary>
    public string Format(DateTime date, CultureInfo culture) => _format(date, culture);

    /// <summary>Format a range. Without a range format the two dates are joined, or one is output when equal.</summary>
    public string FormatRange(DateTime start, DateTime end, CultureInfo culture)
    {
        if (_formatRange != null) return _formatRange(start, end, culture);
        var a = Format(start, culture);
        var b = Format(end, culture);
        return a == b ? a : a + RangeSeparator(culture) + b;
    }

    // ---------------------------------------------------------------------------------------------
    // Presets (reference defaults)
    // ---------------------------------------------------------------------------------------------

    /// <summary>{year: 'numeric'}: "2026", "2026年".</summary>
    public static DateFormat Year { get; } = new((d, c) => d.ToString(IsJa(c) ? "yyyy'年'" : "yyyy", c));

    /// <summary>{year: 'numeric', month: 'long'}: "December 2026", "2026年12月".</summary>
    public static DateFormat YearMonth { get; } = new((d, c) => d.ToString(c.DateTimeFormat.YearMonthPattern, c));

    /// <summary>{year, month: 'long', day}: "December 10, 2026", "2026年12月10日".</summary>
    public static DateFormat LongDate { get; } = new((d, c) => d.ToString(LongDatePattern(c), c));

    /// <summary>
    /// {year, month: 'short', day} as a range, the default titleFormat:
    /// "Dec 6 – 12, 2026", "Dec 27, 2026 – Jan 2, 2027", "2026年12月6日～12日".
    /// </summary>
    public static DateFormat MediumDateRange { get; } = new((d, c) => d.ToString(MediumDatePattern(c), c), FormatMediumRange);

    /// <summary>{weekday: 'short', month: 'numeric', day: 'numeric'}: "Thu, 12/10", "12/10(木)".</summary>
    public static DateFormat WeekdayShortMonthDay { get; } = new((d, c) =>
    {
        var weekday = c.DateTimeFormat.GetAbbreviatedDayName(d.DayOfWeek);
        var monthDay = d.ToString(IsJa(c) ? "M/d" : NumericMonthDayPattern(c), c);
        return IsJa(c) ? $"{monthDay}({weekday})" : IsEn(c) ? $"{weekday}, {monthDay}" : $"{weekday} {monthDay}";
    });

    /// <summary>{weekday: 'short'}: "Thu", "木".</summary>
    public static DateFormat WeekdayShort { get; } = new((d, c) => c.DateTimeFormat.GetAbbreviatedDayName(d.DayOfWeek));

    /// <summary>{weekday: 'long'}: "Thursday", "木曜日".</summary>
    public static DateFormat WeekdayLong { get; } = new((d, c) => c.DateTimeFormat.GetDayName(d.DayOfWeek));

    /// <summary>{month: 'long'}: "December", "12月" (the default monthHeaderFormat of timelines).</summary>
    public static DateFormat MonthLong { get; } = new((d, c) => IsJa(c) ? d.ToString("M'月'", c) : c.DateTimeFormat.GetMonthName(d.Month));

    /// <summary>{weekday: 'short', day: 'numeric'}: "10 Thu", "10日(木)" (the day headers of timelineMonth / timelineYear).</summary>
    public static DateFormat WeekdayShortDay { get; } = new((d, c) =>
    {
        var weekday = c.DateTimeFormat.GetAbbreviatedDayName(d.DayOfWeek);
        return IsJa(c) ? d.ToString("d'日'", c) + $"({weekday})" : $"{d.Day.ToString(c)} {weekday}";
    });

    /// <summary>{day: 'numeric'}: "10", "10日".</summary>
    public static DateFormat DayNumber { get; } = new((d, c) => d.ToString(IsJa(c) ? "d'日'" : "%d", c));

    /// <summary>{hour: 'numeric', minute: '2-digit'}: "10:00 AM", "10:00".</summary>
    public static DateFormat Time { get; } = new((d, c) => d.ToString(TimePattern(c), c), FormatTimeRange);

    // ---------------------------------------------------------------------------------------------

    internal static string RangeSeparator(CultureInfo c) => IsJa(c) ? "～" : " – ";

    private static bool IsJa(CultureInfo c) => c.TwoLetterISOLanguageName == "ja";

    /// <summary>English with the US order (month before day): en-US and the invariant culture.</summary>
    private static bool IsEn(CultureInfo c) =>
        c.Name is "en-US" or "en" || ReferenceEquals(c, CultureInfo.InvariantCulture) || c.Name == "";

    private static readonly Regex Weekday = new(@"\s*,?\s*dddd\s*,?\s*", RegexOptions.CultureInvariant);
    private static readonly Regex YearPart = new(@"^y+[^dMy]*|[^dMy]*y+", RegexOptions.CultureInvariant);

    /// <summary>The long date pattern without the weekday: "MMMM d, yyyy", "yyyy'年'M'月'd'日'".</summary>
    internal static string LongDatePattern(CultureInfo c)
    {
        var pattern = Weekday.Replace(c.DateTimeFormat.LongDatePattern, m => m.Index == 0 ? "" : " ").Trim();
        return pattern.Length > 0 ? pattern : "d";
    }

    internal static string MediumDatePattern(CultureInfo c) => LongDatePattern(c).Replace("MMMM", "MMM");

    private static string NumericMonthDayPattern(CultureInfo c)
    {
        var pattern = YearPart.Replace(c.DateTimeFormat.ShortDatePattern, "").Trim();
        return pattern.Length > 0 ? pattern : "M/d";
    }

    /// <summary>Hour without a leading zero, as Intl hour: 'numeric'.</summary>
    internal static string TimePattern(CultureInfo c)
    {
        var pattern = c.DateTimeFormat.ShortTimePattern;
        return pattern.Replace("HH", "H").Replace("hh", "h");
    }

    private static string FormatMediumRange(DateTime start, DateTime end, CultureInfo c)
    {
        bool sameYear = start.Year == end.Year, sameMonth = sameYear && start.Month == end.Month;
        if (sameMonth && start.Day == end.Day)
        {
            return start.ToString(MediumDatePattern(c), c);
        }
        if (IsJa(c))
        {
            var first = start.ToString("yyyy'年'M'月'd'日'", c);
            var last = end.ToString(sameMonth ? "d'日'" : sameYear ? "M'月'd'日'" : "yyyy'年'M'月'd'日'", c);
            return first + "～" + last;
        }
        if (IsEn(c))
        {
            if (sameMonth) return $"{start.ToString("MMM d", c)} – {end.ToString("d, yyyy", c)}";
            if (sameYear) return $"{start.ToString("MMM d", c)} – {end.ToString("MMM d, yyyy", c)}";
            return $"{start.ToString("MMM d, yyyy", c)} – {end.ToString("MMM d, yyyy", c)}";
        }
        var pattern = MediumDatePattern(c);
        return start.ToString(pattern, c) + " – " + end.ToString(pattern, c);
    }

    private static string FormatTimeRange(DateTime start, DateTime end, CultureInfo c)
    {
        var pattern = TimePattern(c);
        var a = start.ToString(pattern, c);
        if (start == end) return a;
        var b = end.ToString(pattern, c);
        // Intl shares the day period: "10:00 – 11:30 AM"
        if (pattern.Contains("tt"))
        {
            var periodA = start.ToString("tt", c);
            if (periodA.Length > 0 && periodA == end.ToString("tt", c))
            {
                a = start.ToString(pattern.Replace("tt", "").Trim(), c);
            }
        }
        return a + RangeSeparator(c) + b;
    }
}
