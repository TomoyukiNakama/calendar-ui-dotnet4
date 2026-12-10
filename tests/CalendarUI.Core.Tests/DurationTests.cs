using System;
using Xunit;

namespace CalendarUI.Core.Tests;

/// <summary>Port of the createDuration tests in refs/calendar/tests/unit/date.test.js.</summary>
public class DurationTests
{
    [Fact]
    public void ParsesSecondsStringsAndObjects()
    {
        Assert.Equal(90, CalendarDuration.FromSeconds(90).Seconds);
        Assert.Equal(5400, CalendarDuration.Parse("01:30").Seconds);
        Assert.Equal(5415, CalendarDuration.Parse("01:30:15").Seconds);
        Assert.Equal(5400, CalendarDuration.Create(hours: 1, minutes: 30).Seconds);
        Assert.Equal(2, CalendarDuration.Create(days: 2).Days);
        Assert.Equal(1, CalendarDuration.Create(months: 1).Months);
    }

    [Fact]
    public void TurnsWeeksIntoDaysAndRemembersThat()
    {
        var duration = CalendarDuration.Create(weeks: 2, days: 1);
        Assert.Equal(15, duration.Days);
        Assert.True(duration.InWeeks);
        Assert.False(CalendarDuration.FromDays(14).InWeeks);
    }

    [Fact]
    public void ParsesHoursBeyondOneDay() =>
        Assert.Equal(86400, CalendarDuration.Parse("24:00:00").Seconds);

    [Fact]
    public void TimeSpanBecomesSeconds()
    {
        CalendarDuration d = TimeSpan.FromHours(30);
        Assert.Equal(30 * 3600, d.Seconds);
        Assert.Equal(0, d.Days);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("1:2:3:4")]
    public void RejectsInvalidStrings(string input) =>
        Assert.Throws<FormatException>(() => CalendarDuration.Parse(input));
}
