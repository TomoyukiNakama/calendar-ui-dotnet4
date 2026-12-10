using System;
using System.Globalization;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>plugins/list: day headings, rows, background events, validRange, "no events".</summary>
public class ListLayoutTests
{
    private static readonly ListMetrics M = new() { DayHeadHeight = 30, EventHeight = 20, Padding = 10, NoEventsHeight = 100 };

    private static CalendarEngine Engine(Action<CalendarOptions>? configure = null, params EventInput[] events)
    {
        var options = new CalendarOptions
        {
            View = BuiltInViews.ListWeek,
            Culture = CultureInfo.GetCultureInfo("en-US"),
            Events = events,
        };
        configure?.Invoke(options);
        return new CalendarEngine(options, Clock());
    }

    private static EventInput Ev(string id, string start, string? end = null)
    {
        var e = EventInput.FromIso(start, end, id);
        e.Id = id;
        return e;
    }

    [Fact]
    public void DaysWithEventsAreListed()
    {
        var layout = ListLayout.Build(Engine(null,
            Ev("trip", "2026-12-08", "2026-12-10"),
            Ev("meeting", "2026-12-10T09:00", "2026-12-10T10:00"),
            Ev("late", "2026-12-10T22:00", "2026-12-11T01:00")), 500, M);

        Assert.False(layout.IsEmpty);
        Assert.Equal(new[] { D("2026-12-08"), D("2026-12-09"), D("2026-12-10"), D("2026-12-11") }, layout.Days.Select(d => d.Date));
        var day = layout.Days[2];
        Assert.Equal(("Thursday", "December 10, 2026", true), (day.Text, day.SideText, day.IsToday));
        Assert.Equal(new LayoutRect(0, 2 * 30 + 2 * 20, 500, 30), day.Bounds);

        var rows = layout.Events.Where(r => r.Date == D("2026-12-10")).ToArray();
        Assert.Equal(new[] { "meeting", "late" }, rows.Select(r => r.Event.Id));
        Assert.Equal("9:00 – 10:00 AM", rows[0].TimeText);
        Assert.Equal("10:00 PM – 12:00 AM", rows[1].TimeText);
        Assert.Equal("", layout.Events[0].TimeText);   // all-day: no time
        Assert.Equal("12:00 – 1:00 AM", layout.Events.Last().TimeText);
        Assert.Equal(4 * 30 + 5 * 20, layout.BodyHeight);
    }

    [Fact]
    public void BackgroundEventsAndDisabledDaysAreNotListed()
    {
        var bg = Ev("bg", "2026-12-08", "2026-12-09");
        bg.Display = EventDisplay.Background;
        var layout = ListLayout.Build(Engine(o => o.ValidRange = new ValidRange(D("2026-12-09"), null),
            bg, Ev("old", "2026-12-07T09:00", "2026-12-07T10:00")), 500, M);
        Assert.True(layout.IsEmpty);
        Assert.Equal("No events", layout.NoEventsText);
        Assert.Equal(100, layout.BodyHeight);
    }

    [Fact]
    public void NoEventsTextAndClick()
    {
        CalendarView? clicked = null;
        var engine = Engine(o =>
        {
            o.Culture = CultureInfo.GetCultureInfo("ja-JP");
            o.NoEventsClick = v => clicked = v;
        });
        var layout = ListLayout.Build(engine, 500, M);
        Assert.Equal("予定はありません", layout.NoEventsText);
        Assert.False(layout.ClickNoEvents(10, 150));
        Assert.True(layout.ClickNoEvents(10, 50));
        Assert.Equal(BuiltInViews.ListWeek, clicked!.Type);

        engine.SetOption(CalendarOptionKeys.NoEventsContent, "Nothing");
        Assert.Equal("Nothing", ListLayout.Build(engine, 500, M).NoEventsText);
    }

    [Fact]
    public void ViewDefaultsAndStickyHeading()
    {
        var engine = Engine(o => o.View = BuiltInViews.ListMonth, Ev("a", "2026-12-01"), Ev("b", "2026-12-20"));
        Assert.Equal("December 2026", engine.View.Title);
        Assert.Equal((D("2026-12-01"), D("2027-01-01")), (engine.ActiveRange.Start, engine.ActiveRange.End));
        var layout = ListLayout.Build(engine, 500, M);
        Assert.Null(layout.StickyDayAt(-1));
        Assert.Equal(D("2026-12-01"), layout.StickyDayAt(10)!.Date);
        Assert.Equal(D("2026-12-20"), layout.StickyDayAt(60)!.Date);
        Assert.Equal("b", layout.EventAt(5, 85)!.Event.Id);
    }
}
