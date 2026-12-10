using System.Globalization;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>Presets reproduce the reference Intl defaults for en-US and ja-JP (docs/spec/07 §2).</summary>
public class FormattingTests
{
    private static readonly CultureInfo En = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo Ja = CultureInfo.GetCultureInfo("ja-JP");

    [Theory]
    [InlineData("2026-12-06", "2026-12-12", "Dec 6 – 12, 2026", "2026年12月6日～12日")]
    [InlineData("2026-11-29", "2026-12-05", "Nov 29 – Dec 5, 2026", "2026年11月29日～12月5日")]
    [InlineData("2026-12-27", "2027-01-02", "Dec 27, 2026 – Jan 2, 2027", "2026年12月27日～2027年1月2日")]
    [InlineData("2026-12-10", "2026-12-10", "Dec 10, 2026", "2026年12月10日")]
    public void WeekTitle(string start, string end, string en, string ja)
    {
        Assert.Equal(en, DateFormat.MediumDateRange.FormatRange(D(start), D(end), En));
        Assert.Equal(ja, DateFormat.MediumDateRange.FormatRange(D(start), D(end), Ja));
    }

    [Fact]
    public void MonthTitleIsOutputOnceForARangeInOneMonth()
    {
        Assert.Equal("December 2026", DateFormat.YearMonth.FormatRange(D("2026-12-01"), D("2026-12-31"), En));
        Assert.Equal("2026年12月", DateFormat.YearMonth.FormatRange(D("2026-12-01"), D("2026-12-31"), Ja));
    }

    [Fact]
    public void DayAndYearTitles()
    {
        Assert.Equal("December 10, 2026", DateFormat.LongDate.Format(D("2026-12-10"), En));
        Assert.Equal("2026年12月10日", DateFormat.LongDate.Format(D("2026-12-10"), Ja));
        Assert.Equal("2026", DateFormat.Year.Format(D("2026-12-10"), En));
        Assert.Equal("2026年", DateFormat.Year.Format(D("2026-12-10"), Ja));
    }

    [Fact]
    public void DayHeaders()
    {
        Assert.Equal("Thu, 12/10", DateFormat.WeekdayShortMonthDay.Format(D("2026-12-10"), En));
        Assert.Equal("12/10(木)", DateFormat.WeekdayShortMonthDay.Format(D("2026-12-10"), Ja));
        Assert.Equal("Thu", DateFormat.WeekdayShort.Format(D("2026-12-10"), En));
        Assert.Equal("木", DateFormat.WeekdayShort.Format(D("2026-12-10"), Ja));
        Assert.Equal("Thursday", DateFormat.WeekdayLong.Format(D("2026-12-10"), En));
        Assert.Equal("木曜日", DateFormat.WeekdayLong.Format(D("2026-12-10"), Ja));
    }

    [Fact]
    public void DayNumbers()
    {
        Assert.Equal("10", DateFormat.DayNumber.Format(D("2026-12-10"), En));
        Assert.Equal("10日", DateFormat.DayNumber.Format(D("2026-12-10"), Ja));
    }

    [Fact]
    public void Times()
    {
        Assert.Equal("9:05 AM", DateFormat.Time.Format(D("2026-12-10T09:05"), En));
        Assert.Equal("9:05", DateFormat.Time.Format(D("2026-12-10T09:05"), Ja));
        Assert.Equal("10:00 – 11:30 AM", DateFormat.Time.FormatRange(D("2026-12-10T10:00"), D("2026-12-10T11:30"), En));
        Assert.Equal("11:00 AM – 1:00 PM", DateFormat.Time.FormatRange(D("2026-12-10T11:00"), D("2026-12-10T13:00"), En));
        Assert.Equal("10:00～11:30", DateFormat.Time.FormatRange(D("2026-12-10T10:00"), D("2026-12-10T11:30"), Ja));
    }

    [Fact]
    public void PatternsAndDelegates()
    {
        DateFormat pattern = "yyyy/MM/dd";
        Assert.Equal("2026/12/10", pattern.Format(D("2026-12-10"), En));
        Assert.Equal("2026/12/10 – 2026/12/11", pattern.FormatRange(D("2026-12-10"), D("2026-12-11"), En));
        var range = DateFormat.FromRangeFunc((s, e, _) => $"{s.Day}-{e.Day}");
        Assert.Equal("6-12", range.FormatRange(D("2026-12-06"), D("2026-12-12"), En));
    }

    [Fact]
    public void OtherCulturesGetAnEquivalentFromTheirPatterns()
    {
        var de = CultureInfo.GetCultureInfo("de-DE");
        Assert.Equal("10. Dezember 2026", DateFormat.LongDate.Format(D("2026-12-10"), de));
        Assert.Equal("Dezember 2026", DateFormat.YearMonth.Format(D("2026-12-10"), de));
    }
}
