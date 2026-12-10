using System;
using System.Globalization;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>plugins/time-grid and lib/slots.js: slots, labels, overlap groups, all-day row, now indicator.</summary>
public class TimeGridLayoutTests
{
    // Header 30, all-day events 10 high, gap 5, sidebar padding 10; every label measures 50, so the sidebar is
    // 50 + 2 * 10 + 1 = 71 and with a width of 771 the 7 columns are 100 wide.
    private static readonly TimeGridMetrics M = new()
    {
        HeaderHeight = 30, EventHeight = 10, EventColumnGap = 5, SidebarPadding = 10, LabelHeight = 10,
    };

    private static CalendarEngine Engine(Action<CalendarOptions>? configure = null, params EventInput[] events)
    {
        var options = new CalendarOptions
        {
            View = BuiltInViews.TimeGridWeek,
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

    private static TimeGridLayout Layout(CalendarEngine e) => TimeGridLayout.Build(e, 771, M, _ => 50);

    private static TimeGridEventBox Box(TimeGridLayout layout, string id) => layout.Events.Single(b => b.Event.Id == id);

    [Fact]
    public void SlotsLabelsAndLines()
    {
        var layout = Layout(Engine());
        Assert.Equal(71, layout.SidebarWidth);
        Assert.Equal(100, layout.ColumnWidth);
        Assert.Equal(7, layout.DayColumns.Count);
        Assert.Equal(48 * 24, layout.BodyHeight);

        // 30 minute slots: a label every hour, the first one hidden
        Assert.Equal(23, layout.SlotLabels.Count);
        Assert.Equal((48.0, "1:00 AM"), (layout.SlotLabels[0].Y, layout.SlotLabels[0].Text));
        Assert.Equal(47, layout.SlotLines.Count);
        Assert.False(layout.SlotLines[0].IsMajor);   // 0:30
        Assert.True(layout.SlotLines[1].IsMajor);    // 1:00

        Assert.Equal(new DateTime(2026, 12, 6), layout.DayColumns[0].Date);
        Assert.True(layout.DayColumns[4].IsToday);
        Assert.Equal(71 + 400, layout.DayColumns[4].Bounds.X);
    }

    [Fact]
    public void SlotLabelIntervalAndDuration()
    {
        var layout = Layout(Engine(o =>
        {
            o.SlotDuration = TimeSpan.FromHours(1);
            o.SlotMinTime = TimeSpan.FromHours(8);
            o.SlotMaxTime = TimeSpan.FromHours(18);
        }));
        Assert.Equal(10 * 24, layout.BodyHeight);
        Assert.Equal(9, layout.SlotLabels.Count);
        Assert.Equal("9:00 AM", layout.SlotLabels[0].Text);
        Assert.All(layout.SlotLines, l => Assert.True(l.IsMajor));

        layout = Layout(Engine(o => o.SlotLabelInterval = TimeSpan.FromHours(3)));
        Assert.Equal(7, layout.SlotLabels.Count);   // 0, 3, ..., 21 without the first
        Assert.Equal("3:00 AM", layout.SlotLabels[0].Text);
    }

    [Fact]
    public void EventPositionFromTime()
    {
        var layout = Layout(Engine(null, Ev("a", "2026-12-10T09:00", "2026-12-10T10:00")));
        var box = Box(layout, "a");
        Assert.Equal(4, box.Column);
        Assert.Equal(new LayoutRect(471, 18 * 24, 95, 48), box.Bounds);
        Assert.Equal("9:00 – 10:00 AM", box.TimeText);
    }

    [Fact]
    public void ZeroDurationEventsAreOneSlotHigh()
    {
        var layout = Layout(Engine(null, Ev("a", "2026-12-10T09:00", "2026-12-10T09:00")));
        Assert.Equal(24, Box(layout, "a").Bounds.Height);
    }

    [Fact]
    public void OverlappingEventsShareTheColumn()
    {
        var events = new[]
        {
            Ev("a", "2026-12-10T09:00", "2026-12-10T10:00"),
            Ev("b", "2026-12-10T09:30", "2026-12-10T11:00"),
            Ev("c", "2026-12-10T10:00", "2026-12-10T10:30"),
            Ev("d", "2026-12-10T12:00", "2026-12-10T13:00"),
        };
        var layout = Layout(Engine(null, events));
        Assert.Equal((0, 2), (Box(layout, "a").GroupColumn, Box(layout, "a").GroupColumns));
        Assert.Equal((1, 2), (Box(layout, "b").GroupColumn, Box(layout, "b").GroupColumns));
        Assert.Equal((0, 2), (Box(layout, "c").GroupColumn, Box(layout, "c").GroupColumns));
        Assert.Equal((0, 1), (Box(layout, "d").GroupColumn, Box(layout, "d").GroupColumns));

        // slotEventOverlap: the first column is 1.5 shares wide, the last one share; later columns on top
        Assert.Equal((471, 71.25), (Box(layout, "a").Bounds.X, Box(layout, "a").Bounds.Width));
        Assert.Equal((471 + 47.5, 47.5), (Box(layout, "b").Bounds.X, Box(layout, "b").Bounds.Width));
        Assert.Equal("b", layout.Events.Last().Event.Id);

        layout = Layout(Engine(o => o.SlotEventOverlap = false, events));
        Assert.Equal(47.5, Box(layout, "a").Bounds.Width);
        Assert.Equal(95, Box(layout, "d").Bounds.Width);
    }

    [Fact]
    public void EventsCrossingMidnightAreSplit()
    {
        var layout = Layout(Engine(null, Ev("a", "2026-12-10T22:00", "2026-12-11T02:00")));
        var parts = layout.Events.OrderBy(b => b.Column).ToArray();
        Assert.Equal(2, parts.Length);
        Assert.Equal((4, 44 * 24.0, 4 * 24.0), (parts[0].Column, parts[0].Bounds.Y, parts[0].Bounds.Height));
        Assert.True(parts[0].EndClipped);
        Assert.Equal((5, 0.0, 4 * 24.0), (parts[1].Column, parts[1].Bounds.Y, parts[1].Bounds.Height));
        Assert.True(parts[1].StartClipped);
    }

    [Fact]
    public void AllDayRowStacksEvents()
    {
        var layout = Layout(Engine(null,
            Ev("long", "2026-12-08", "2026-12-11"),
            Ev("one", "2026-12-09"),
            Ev("timed", "2026-12-09T09:00", "2026-12-09T10:00")));
        Assert.True(layout.HasAllDay);
        Assert.Equal("All-day", layout.AllDayText);
        var longBox = layout.AllDayEvents.Single(b => b.Event.Id == "long");
        var oneBox = layout.AllDayEvents.Single(b => b.Event.Id == "one");
        Assert.Equal(new LayoutRect(71 + 200, 30 + 1, 295, 10), longBox.Bounds);
        Assert.Equal(30 + 1 + 10 + 1, oneBox.Bounds.Y);   // below "long" with the event gap 1
        // min(slot height 24) < 1 + 10 + 1 + 10 + 5 = 27 -> 27, plus the border
        Assert.Equal(28, layout.AllDayBounds.Height);
        Assert.Equal(30 + 28, layout.FixedHeight);
        Assert.Single(layout.Events);

        layout = Layout(Engine(o => o.AllDaySlot = false, Ev("long", "2026-12-08", "2026-12-11")));
        Assert.False(layout.HasAllDay);
        Assert.Empty(layout.AllDayEvents);
        Assert.Equal(30, layout.FixedHeight);
    }

    [Fact]
    public void BackgroundEventsCoverTheirTime()
    {
        var bg = Ev("bg", "2026-12-10T12:00", "2026-12-10T14:00");
        bg.Display = EventDisplay.Background;
        var layout = Layout(Engine(null, bg));
        Assert.Empty(layout.Events);
        Assert.Equal(new LayoutRect(471, 24 * 24, 100, 96), layout.BackgroundEvents.Single().Bounds);
    }

    [Fact]
    public void NowIndicatorAndScrollTime()
    {
        var layout = Layout(Engine(o => o.NowIndicator = true));
        // The clock is at 09:30 on Thursday 2026-12-10
        Assert.Equal(new LayoutRect(471, 19 * 24, 100, 0), layout.NowIndicator);
        // scrollTime 06:00 -> half a slot above it
        Assert.Equal((12 - 0.5) * 24, layout.InitialScrollY);

        Assert.Null(Layout(Engine()).NowIndicator);
        var engine = Engine(o => o.NowIndicator = true);
        engine.Next();
        Assert.Null(Layout(engine).NowIndicator);
    }

    [Fact]
    public void FlexibleSlotTimeLimitsWidenToEvents()
    {
        var engine = Engine(o =>
        {
            o.SlotMinTime = TimeSpan.FromHours(8);
            o.SlotMaxTime = TimeSpan.FromHours(18);
            o.FlexibleSlotTimeLimits = true;
        }, Ev("early", "2026-12-08T06:30", "2026-12-08T07:00"), Ev("late", "2026-12-09T19:00", "2026-12-09T20:00"));
        var layout = Layout(engine);
        Assert.Equal(6.5 * 3600, layout.SlotMin.Seconds);
        Assert.Equal(20 * 3600, layout.SlotMax.Seconds);
        Assert.Equal(0, Box(layout, "early").Bounds.Y);

        engine.SetOption(CalendarOptionKeys.FlexibleSlotTimeLimits, false);
        layout = Layout(engine);
        Assert.Equal(8 * 3600, layout.SlotMin.Seconds);
        Assert.DoesNotContain(layout.Events, b => b.Event.Id == "early");
    }

    [Fact]
    public void SlotMaxTimePastMidnightExtendsTheActiveRange()
    {
        var engine = Engine(o =>
        {
            o.View = BuiltInViews.TimeGridDay;
            o.SlotMaxTime = TimeSpan.FromHours(30);
        }, Ev("night", "2026-12-11T02:00", "2026-12-11T03:00"));
        Assert.Equal((D("2026-12-10"), D("2026-12-11T06:00")), (engine.ActiveRange.Start, engine.ActiveRange.End));
        Assert.Single(engine.ViewDates);
        var layout = Layout(engine);
        Assert.Equal(60 * 24, layout.BodyHeight);
        Assert.Equal(52 * 24, Box(layout, "night").Bounds.Y);
    }

    [Fact]
    public void HitTesting()
    {
        var layout = Layout(Engine(null, Ev("a", "2026-12-10T09:00", "2026-12-10T10:00")));
        Assert.Null(layout.ColumnAt(10));
        Assert.Equal(D("2026-12-10T09:30"), layout.TimeAt(480, 19 * 24 + 3));
        Assert.Equal("a", layout.EventAt(480, 18 * 24 + 10)!.Event.Id);
        Assert.Null(layout.EventAt(480, 11 * 24));
    }
}
