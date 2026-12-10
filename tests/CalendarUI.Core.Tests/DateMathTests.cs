using System;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>Port of the wall-time parts of refs/calendar/tests/unit/date.test.js.</summary>
/// <remarks>
/// Not ported (time zones are out of scope for v1, docs/spec/README.md): offsets kept on dates (getOffset),
/// convertOffset, resolveOffset, parseTimeZoneOffset, IANA zones, DST passes, nowIn with offsets.
/// </remarks>
public class DateMathTests
{
    // --- createDate (strings) -> ParseIso

    [Fact]
    public void ParseIso_KeepsWallTimeOfStringWithoutTimeZone() =>
        Assert.Equal("2026-11-03T10:00:00", Str(DateMath.ParseIso("2026-11-03T10:00:00")));

    [Fact]
    public void ParseIso_ParsesDateOnlyStringAsMidnight()
    {
        var date = DateMath.ParseIso("2026-11-03", out var dateOnly);
        Assert.Equal("2026-11-03T00:00:00", Str(date));
        Assert.True(dateOnly);
    }

    [Theory]
    [InlineData("2026-11-03T10:00:00Z", 0)]
    [InlineData("2026-11-03T10:00:00+01:00", 60)]
    [InlineData("2026-11-03T10:00:00+0200", 120)]
    [InlineData("2026-11-03T10:00:00-05:30", -330)]
    public void ParseIso_ConvertsStringWithOffsetToLocalWallTime(string input, int offsetMinutes)
    {
        // The reference converts to local time with its default timeZone 'local'
        var expected = new DateTimeOffset(2026, 11, 3, 10, 0, 0, TimeSpan.FromMinutes(offsetMinutes)).LocalDateTime;
        var date = DateMath.ParseIso(input, out var dateOnly);
        Assert.Equal(expected, date);
        Assert.Equal(DateTimeKind.Unspecified, date.Kind);
        Assert.False(dateOnly);
    }

    [Fact]
    public void ParseIso_AcceptsMinutesWithoutSeconds() =>
        Assert.Equal("2026-11-03T10:15:00", Str(DateMath.ParseIso("2026-11-03T10:15")));

    // --- noTimePart -> dateOnly flag

    [Fact]
    public void NoTimePart_DetectsDateOnlyStrings()
    {
        DateMath.ParseIso("2026-11-03", out var a);
        DateMath.ParseIso("2026-11-03T10:00:00", out var b);
        Assert.True(a);
        Assert.False(b);
    }

    [Fact]
    public void Wall_ConvertsUtcToLocalAndKeepsOtherKinds()
    {
        var utc = new DateTime(2026, 11, 3, 9, 0, 0, DateTimeKind.Utc);
        Assert.Equal(DateTime.SpecifyKind(utc.ToLocalTime(), DateTimeKind.Unspecified), DateMath.Wall(utc));
        var local = new DateTime(2026, 11, 3, 9, 0, 0, DateTimeKind.Local);
        Assert.Equal("2026-11-03T09:00:00", Str(DateMath.Wall(local)));
        Assert.Equal(DateTimeKind.Unspecified, DateMath.Wall(local).Kind);
    }

    // --- addDuration

    [Fact]
    public void AddDuration_ClampsToLastDayOfShorterMonth() =>
        Assert.Equal("2026-02-28T00:00:00",
            Str(DateMath.AddDuration(D("2026-01-31"), CalendarDuration.FromMonths(1))));

    [Fact]
    public void AddDuration_SubtractsWithNegativeMultiplier() =>
        Assert.Equal("2026-02-28T00:00:00",
            Str(DateMath.AddDuration(D("2026-03-31"), CalendarDuration.FromMonths(1), -1)));

    [Fact]
    public void AddDuration_IsNotAffectedByDstChanges()
    {
        Assert.Equal("2026-10-25T12:00:00",
            Str(DateMath.AddDuration(D("2026-10-24T12:00"), CalendarDuration.FromDays(1))));
        Assert.Equal("2026-10-26T00:00:00",
            Str(DateMath.AddDuration(D("2026-10-25"), CalendarDuration.Parse("24:00"))));
    }

    [Fact]
    public void AddDuration_LeapDayPlusOneYearRollsOverLikeTheReference() =>
        // JS setUTCFullYear(2029) on 29 Feb 2028 gives 1 March 2029
        Assert.Equal("2029-03-01T00:00:00",
            Str(DateMath.AddDuration(D("2028-02-29"), CalendarDuration.FromYears(1))));

    [Fact]
    public void AddDuration_MonthsAcrossYearBoundaries()
    {
        Assert.Equal("2027-01-31T00:00:00", Str(DateMath.AddDuration(D("2026-12-31"), CalendarDuration.FromMonths(1))));
        Assert.Equal("2025-11-30T00:00:00", Str(DateMath.AddDuration(D("2026-01-30"), CalendarDuration.FromMonths(2), -1)));
    }

    // --- nextDate and prevDate

    [Fact]
    public void NextAndPrevDate_SkipHiddenDays()
    {
        var day = CalendarDuration.FromDays(1);
        var weekend = new[] { DayOfWeek.Sunday, DayOfWeek.Saturday };
        // 2026-11-06 is Friday
        Assert.Equal("2026-11-09T00:00:00", Str(DateMath.NextDate(D("2026-11-06"), day, weekend)));
        Assert.Equal("2026-11-06T00:00:00", Str(DateMath.PrevDate(D("2026-11-09"), day, weekend)));
    }

    [Fact]
    public void NextDate_DoesNotLoopWhenAllDaysAreHidden()
    {
        var all = (DayOfWeek[])Enum.GetValues(typeof(DayOfWeek));
        Assert.Equal("2026-11-07T00:00:00", Str(DateMath.NextDate(D("2026-11-06"), CalendarDuration.FromDays(1), all)));
    }

    // --- closest days

    [Fact]
    public void ClosestDays()
    {
        // 2026-12-01 is Tuesday
        Assert.Equal("2026-11-29T00:00:00", Str(DateMath.PrevClosestDay(D("2026-12-01"), DayOfWeek.Sunday)));
        Assert.Equal("2026-12-06T00:00:00", Str(DateMath.NextClosestDay(D("2026-12-01"), DayOfWeek.Sunday)));
        Assert.Equal("2026-12-01T00:00:00", Str(DateMath.PrevClosestDay(D("2026-12-01"), DayOfWeek.Tuesday)));
        Assert.Equal("2026-12-01T00:00:00", Str(DateMath.NextClosestDay(D("2026-12-01"), DayOfWeek.Tuesday)));
    }

    // --- getWeekNumber

    [Fact]
    public void GetWeekNumber_UsesIsoWeeksWhenWeekStartsOnMonday()
    {
        Assert.Equal(1, DateMath.GetWeekNumber(D("2026-01-01"), DayOfWeek.Monday));
        Assert.Equal(53, DateMath.GetWeekNumber(D("2027-01-01"), DayOfWeek.Monday));
    }

    [Fact]
    public void GetWeekNumber_UsesWesternWeeksWhenWeekStartsOnSunday()
    {
        Assert.Equal(1, DateMath.GetWeekNumber(D("2026-01-01"), DayOfWeek.Sunday));
        Assert.Equal(1, DateMath.GetWeekNumber(D("2026-12-27"), DayOfWeek.Sunday));
    }
}
