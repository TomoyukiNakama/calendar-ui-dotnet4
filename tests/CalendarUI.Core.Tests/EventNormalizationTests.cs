using System;
using System.Collections.Generic;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>Port of refs/calendar/tests/unit/events.test.js (offset assertions are out of scope).</summary>
public class EventNormalizationTests
{
    private static CalendarEvent Create(EventInput input) => EventFactory.CreateEvent(input)!;

    private static EventInput Iso(string start, string? end = null)
    {
        var input = EventInput.FromIso(start, end);
        return input;
    }

    [Fact]
    public void TurnsIdIntoStringAndGeneratesMissingOne()
    {
        var a = Iso("2026-11-03", "2026-11-04"); a.Id = 5;
        var b = Iso("2026-11-03", "2026-11-04"); b.Id = 0;
        Assert.Equal("5", Create(a).Id);
        Assert.Equal("0", Create(b).Id);
        Assert.Matches(@"^\{generated-\d+\}$", Create(Iso("2026-11-03", "2026-11-04")).Id);
    }

    [Fact]
    public void DetectsAllDayEventsByDateOnlyStrings()
    {
        Assert.True(Create(Iso("2026-11-03", "2026-11-04")).AllDay);
        Assert.False(Create(Iso("2026-11-03", "2026-11-03T12:00:00")).AllDay);
        var explicitAllDay = Iso("2026-11-03T10:00:00", "2026-11-03T12:00:00");
        explicitAllDay.AllDay = true;
        Assert.True(Create(explicitAllDay).AllDay);
    }

    [Fact]
    public void DateTimeInputIsNotAllDayUnlessSaid()
    {
        // As a JS Date in the reference: midnight does not make an event all-day
        Assert.False(Create(new EventInput { Start = D("2026-11-03"), End = D("2026-11-04") }).AllDay);
    }

    [Fact]
    public void MovesAllDayEventsToMidnightAndCoversTheLastDay()
    {
        var e = Create(new EventInput { Start = D("2026-11-03T10:00"), End = D("2026-11-04T12:00"), AllDay = true });
        Assert.Equal("2026-11-03T00:00:00", Str(e.Start));
        Assert.Equal("2026-11-05T00:00:00", Str(e.End));
    }

    [Fact]
    public void GivesZeroLengthAllDayEventOneDay() =>
        // https://github.com/vkurko/calendar/issues/50
        Assert.Equal("2026-11-04T00:00:00", Str(Create(Iso("2026-11-03", "2026-11-03")).End));

    [Fact]
    public void CollectsResourceIdsAndClassesIntoArrays()
    {
        var e = Create(new EventInput { Start = D("2026-11-03"), ResourceIds = new object[] { 1, "b" }, ClassNames = new[] { "a" } });
        Assert.Equal(new[] { "1", "b" }, e.ResourceIds);
        Assert.Equal(new[] { "a" }, e.ClassNames);
    }

    [Fact]
    public void GivesEventWithoutEndNoLengthOrOneDayIfAllDay()
    {
        var timed = Create(Iso("2026-11-03T10:00:00"));
        Assert.False(timed.AllDay);
        Assert.Equal("2026-11-03T10:00:00", Str(timed.End));
        var allDay = Create(Iso("2026-11-03"));
        Assert.True(allDay.AllDay);
        Assert.Equal("2026-11-04T00:00:00", Str(allDay.End));
    }

    [Fact]
    public void SkipsEventWithoutStart()
    {
        var events = EventFactory.CreateEvents(new[]
        {
            Iso("2026-11-03T10:00:00"),
            new EventInput { End = D("2026-11-03T10:00") },
            new EventInput(),
        });
        Assert.Single(events);
    }

    [Fact]
    public void AppliesDefaults()
    {
        var input = Iso("2026-11-03", "2026-11-04");
        input.Color = "red";
        var e = Create(input);
        Assert.Equal("", e.Title);
        Assert.Equal(EventDisplay.Auto, e.Display);
        Assert.Empty(e.ExtendedProps);
        Assert.Equal("red", e.BackgroundColor);
        Assert.Null(e.LayoutGroup);
        input.LayoutGroup = 7;
        Assert.Equal("7", Create(input).LayoutGroup);
    }

    [Fact]
    public void CopiesExtendedProps()
    {
        var props = new Dictionary<string, object?> { ["a"] = 1 };
        var e = Create(new EventInput { Start = D("2026-11-03"), ExtendedProps = props });
        props["a"] = 2;
        Assert.Equal(1, e.ExtendedProps["a"]);
    }

    // --- eventIntersects

    private static readonly CalendarEvent Event = Create(new EventInput
    {
        Start = D("2026-11-03T10:00"), End = D("2026-11-03T12:00"), ResourceIds = new object[] { "r1" },
    });

    [Fact]
    public void Intersects_ChecksDateRangeWithExclusiveBounds()
    {
        Assert.True(Event.Intersects(D("2026-11-03T11:00"), D("2026-11-03T13:00")));
        Assert.False(Event.Intersects(D("2026-11-03T12:00"), D("2026-11-03T13:00")));
        Assert.False(Event.Intersects(D("2026-11-03T08:00"), D("2026-11-03T10:00")));
    }

    [Fact]
    public void Intersects_ChecksResource()
    {
        Assert.True(Event.Intersects(D("2026-11-03"), D("2026-11-04"), "r1"));
        Assert.False(Event.Intersects(D("2026-11-03"), D("2026-11-04"), "r2"));
    }
}
