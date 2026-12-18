using System;
using System.Globalization;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>plugins/timeline: columns, header rows, event rows, hit testing, scrollTime (docs/spec/11-resources.md §5).</summary>
public class TimelineLayoutTests
{
    // Header rows 30, events 10 high, gap 5, rows at least 20; slots 32 wide (the default slotWidth)
    private static readonly TimelineMetrics M = new()
    {
        HeaderHeight = 30, EventHeight = 10, EventColumnGap = 5, MinRowHeight = 20, MinDayWidth = 40, SidebarPadding = 10,
        IndentWidth = 16,
    };

    private static CalendarEngine Engine(string view, Action<CalendarOptions>? configure = null, params EventInput[] events)
    {
        var options = new CalendarOptions
        {
            View = view,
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

    private static TimelineLayout Layout(CalendarEngine e, double width = 800, double height = 400) =>
        TimelineLayout.Build(e, width, height, M, _ => 50);

    [Fact]
    public void TimelineViewsAreKnownWithTheirDefaults()
    {
        Assert.True(BuiltInViews.TryGet(BuiltInViews.TimelineWeek, out var week));
        Assert.Equal((ViewFamily.Timeline, false), (week.Family, week.HasResources));
        var engine = Engine(BuiltInViews.TimelineMonth);
        Assert.Equal(CalendarDuration.FromDays(1), engine.GetOption(CalendarOptionKeys.SlotDuration));
        Assert.Equal("December 2026", engine.View.Title);
        Assert.Equal("Month", engine.GetButtonText(BuiltInViews.TimelineMonth));
        Assert.Equal(new DateTime(2026, 12, 1), engine.ActiveRange.Start);   // no whole weeks
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimelineDay);
        Assert.Equal("December 10, 2026", engine.View.Title);
        Assert.Equal(32, engine.GetOption(CalendarOptionKeys.SlotWidth));
    }

    [Fact]
    public void DayColumnsAreAsWideAsTheirSlots()
    {
        var layout = Layout(Engine(BuiltInViews.TimelineWeek));
        Assert.False(layout.IsMonthView);
        Assert.Equal(0, layout.SidebarWidth);
        Assert.Equal(7, layout.Columns.Count);
        Assert.Equal(48 * 32, layout.Columns[0].Bounds.Width);
        Assert.Equal(7 * 48 * 32, layout.GridWidth);
        Assert.True(layout.Columns[4].IsToday);

        // Rows: days, then slot labels every hour (2 slots of 30 minutes)
        Assert.Equal(60, layout.HeaderHeight);
        var days = layout.HeaderCells.Where(c => c.Kind == TimelineHeaderKind.Day).ToArray();
        Assert.Equal(("Sun, 12/6", 0.0), (days[0].Text, days[0].Bounds.Y));
        var slots = layout.HeaderCells.Where(c => c.Kind == TimelineHeaderKind.Slot).ToArray();
        Assert.Equal(7 * 24, slots.Length);
        Assert.Equal(("12:00 AM", 30.0, 64.0), (slots[0].Text, slots[0].Bounds.Y, slots[0].Bounds.Width));
        Assert.Equal("1:00 AM", slots[1].Text);
        // A line at every label and between the days
        Assert.Equal(7 * 24 - 1, layout.GridLines.Count);
        Assert.Equal(64, layout.GridLines[0]);

        // The single row fills the view
        var row = Assert.Single(layout.Rows);
        Assert.Null(row.Resource);
        Assert.Equal(400 - 60, row.Bounds.Height);
    }

    [Fact]
    public void SlotLimitsAndTheLastLabel()
    {
        var layout = Layout(Engine(BuiltInViews.TimelineDay, o =>
        {
            o.SlotMinTime = TimeSpan.FromHours(8);
            o.SlotMaxTime = TimeSpan.FromHours(10.5);
        }));
        Assert.Equal(5 * 32, layout.GridWidth);
        var slots = layout.HeaderCells.Where(c => c.Kind == TimelineHeaderKind.Slot).ToArray();
        Assert.Equal(new[] { "8:00 AM", "9:00 AM", "10:00 AM" }, slots.Select(s => s.Text));
        Assert.Equal(32, slots[2].Bounds.Width);   // the last label spans the only slot left
        Assert.Equal("Thursday", layout.HeaderCells.Single(c => c.Kind == TimelineHeaderKind.Day).Text);
    }

    [Fact]
    public void EventsArePlacedByTimeAndStackedWhenTheyOverlap()
    {
        var engine = Engine(BuiltInViews.TimelineDay, null,
            Ev("a", "2026-12-10T09:00", "2026-12-10T10:00"),
            Ev("b", "2026-12-10T09:30", "2026-12-10T11:00"),
            Ev("c", "2026-12-10T10:00", "2026-12-10T10:30"),
            Ev("d", "2026-12-09T20:00", "2026-12-10T01:00"),
            Ev("x", "2026-12-11T09:00", "2026-12-11T10:00"));
        var layout = Layout(engine);
        TimelineEventBox Box(string id) => layout.Events.Single(b => b.Event.Id == id);

        Assert.Equal(new LayoutRect(18 * 32, 1, 2 * 32, 10), Box("a").Bounds);
        // b overlaps a: below it (gap 1); c starts when a ends: next to it at the top
        Assert.Equal(12, Box("b").Bounds.Y);
        Assert.Equal((20 * 32.0, 1.0), (Box("c").Bounds.X, Box("c").Bounds.Y));
        // d is cut at the start of the day
        Assert.Equal(new LayoutRect(0, 1, 2 * 32, 10), Box("d").Bounds with { Y = 1 });
        Assert.True(Box("d").StartClipped);
        Assert.DoesNotContain(layout.Events, b => b.Event.Id == "x");
    }

    [Fact]
    public void RowsGrowWithTheirEvents()
    {
        var events = Enumerable.Range(0, 40).Select(i => Ev("e" + i, "2026-12-10T09:00", "2026-12-10T10:00")).ToArray();
        var layout = Layout(Engine(BuiltInViews.TimelineDay, null, events));
        var row = Assert.Single(layout.Rows);
        // 40 events of 10 with gaps of 1 from 1, then the gap below
        Assert.Equal(Math.Ceiling(1 + 40 * 10 + 39 * 1 + 5 + 1.0), row.Bounds.Height);
        Assert.Equal(row.Bounds.Height, layout.BodyHeight);
    }

    [Fact]
    public void LayoutGroupsAreLaidOutAsUnits()
    {
        var a = Ev("a", "2026-12-10T09:00", "2026-12-10T10:00");
        var b = Ev("b", "2026-12-10T11:00", "2026-12-10T12:00");
        a.LayoutGroup = b.LayoutGroup = "g";
        var c = Ev("c", "2026-12-10T10:00", "2026-12-10T10:30");
        var layout = Layout(Engine(BuiltInViews.TimelineDay, null, a, b, c));
        // c is between a and b in time, but the unit of a and b takes 9:00–12:00: c goes below it
        Assert.Equal(1, layout.Events.Single(x => x.Event.Id == "b").Bounds.Y);
        Assert.Equal(12, layout.Events.Single(x => x.Event.Id == "c").Bounds.Y);
    }

    [Fact]
    public void MonthViewHasADayPerColumnAndAMonthRowOnlyWhenUseful()
    {
        var engine = Engine(BuiltInViews.TimelineMonth, null,
            Ev("a", "2026-12-08", "2026-12-10"),
            Ev("t", "2026-12-15T09:00", "2026-12-15T10:00"));
        var layout = Layout(engine, 31 * 40 + 100);
        Assert.True(layout.IsMonthView);
        Assert.Equal(31, layout.Columns.Count);
        Assert.Equal(43, layout.Columns[0].Bounds.Width);   // the width shared out (at least MinDayWidth)
        // One whole month: no month row, no slot row
        Assert.Equal(30, layout.HeaderHeight);
        Assert.Equal("1 Tue", layout.HeaderCells[0].Text);
        // Events fill their days less the gap
        var a = layout.Events.Single(b => b.Event.Id == "a");
        Assert.Equal(new LayoutRect(7 * 43, 1, 2 * 43 - 5, 10), a.Bounds);
        Assert.Equal(14 * 43, layout.Events.Single(b => b.Event.Id == "t").Bounds.X);
        Assert.Null(layout.NowIndicatorX);
        Assert.Equal(9 * 43, layout.InitialScrollX);   // today

        // The hit is a day
        var hit = layout.HitAt(9 * 43 + 5, 3)!.Value;
        Assert.Equal((D("2026-12-10"), true), (hit.Date, hit.AllDay));

        // The year view has a month row
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimelineYear);
        layout = Layout(engine);
        Assert.Equal(365, layout.Columns.Count);
        Assert.Equal(40, layout.Columns[0].Bounds.Width);
        var months = layout.HeaderCells.Where(c => c.Kind == TimelineHeaderKind.Month).ToArray();
        Assert.Equal(12, months.Length);
        Assert.Equal(("January", 31 * 40.0), (months[0].Text, months[0].Bounds.Width));
        Assert.Equal(60, layout.HeaderHeight);
    }

    [Fact]
    public void WeekNumbersAddARowUnlessTheViewIsOneWeek()
    {
        var engine = Engine(BuiltInViews.TimelineWeek, o => o.WeekNumbers = true);
        Assert.DoesNotContain(Layout(engine).HeaderCells, c => c.Kind == TimelineHeaderKind.Week);
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimelineMonth);
        var weeks = Layout(engine).HeaderCells.Where(c => c.Kind == TimelineHeaderKind.Week).ToArray();
        Assert.Equal(5, weeks.Length);
        Assert.Equal("W49", weeks[0].Text);
    }

    [Fact]
    public void HitsAreSnappedTimes()
    {
        var engine = Engine(BuiltInViews.TimelineDay);
        var layout = Layout(engine);
        var hit = layout.HitAt(18 * 32 + 40, 5)!.Value;   // in the second half of the 9:00 slot
        Assert.Equal((D("2026-12-10T09:30"), false), (hit.Date, hit.AllDay));
        Assert.Null(layout.HitAt(-1, 5));
        Assert.Equal(D("2026-12-10T00:00"), layout.HitAt(-1, -1, clamp: true)!.Value.Date);
        engine.SetOption(CalendarOptionKeys.SnapDuration, CalendarDuration.Parse("00:15"));
        Assert.Equal(D("2026-12-10T09:15"), Layout(engine).HitAt(18 * 32 + 20, 5)!.Value.Date);
    }

    [Fact]
    public void NowIndicatorAndScrollTime()
    {
        var engine = Engine(BuiltInViews.TimelineWeek, o => o.NowIndicator = true);
        var layout = Layout(engine);
        // Thursday 9:30
        Assert.Equal(4 * 48 * 32 + 19 * 32, layout.NowIndicatorX);
        // scrollTime 6:00 of today
        Assert.Equal(4 * 48 * 32 + 12 * 32, layout.InitialScrollX);
        engine.Next();
        layout = Layout(engine);
        Assert.Null(layout.NowIndicatorX);
        Assert.Equal(12 * 32, layout.InitialScrollX);   // the first day
    }

    [Fact]
    public void DraggingSelectingAndBackgroundEvents()
    {
        var bg = Ev("bg", "2026-12-10T12:00", "2026-12-10T13:00");
        bg.Display = EventDisplay.Background;
        var engine = Engine(BuiltInViews.TimelineDay, o =>
        {
            o.Editable = true;
            o.Selectable = true;
        }, Ev("a", "2026-12-10T09:00", "2026-12-10T10:00"), bg);
        var layout = Layout(engine);
        var bgBox = Assert.Single(layout.BackgroundEvents);
        Assert.Equal(new LayoutRect(24 * 32, 0, 2 * 32, 400 - 60 - 1), bgBox.Bounds);

        // Drag a by an hour
        var ia = engine.Interaction;
        ia.PointerDownOnEvent(engine.GetEventById("a")!, layout.HitAt(18 * 32 + 5, 5)!.Value, new PointerPoint(0, 0));
        ia.PointerMove(new PointerPoint(64, 0), layout.HitAt(20 * 32 + 5, 5));
        var preview = Layout(engine).Events.Single(b => b.IsPreview);
        Assert.Equal((20 * 32.0, 1.0), (preview.Bounds.X, preview.Bounds.Y));
        ia.PointerUp(new PointerPoint(64, 0), layout.HitAt(20 * 32 + 5, 5));
        Assert.Equal(D("2026-12-10T10:00"), engine.GetEventById("a")!.Start);

        // Select 14:00–15:30
        ia.PointerDownOnDate(layout.HitAt(28 * 32 + 5, 50)!.Value, new PointerPoint(0, 0));
        ia.PointerMove(new PointerPoint(100, 0), layout.HitAt(30 * 32 + 5, 50));
        var selection = Assert.Single(Layout(engine).Selection);
        Assert.Equal(new LayoutRect(28 * 32, 0, 3 * 32, 400 - 60 - 1), selection);
    }

    // --- resourceTimeline (P12, docs/spec/11-resources.md §6)

    private static ResourceInput[] Nested() => new[]
    {
        new ResourceInput
        {
            Id = "b", Title = "Building",
            Children = new[]
            {
                new ResourceInput { Id = "r1", Title = "Room 1", EventBackgroundColor = "#111111" },
                new ResourceInput { Id = "f", Title = "Floor", Children = new[] { new ResourceInput { Id = "r2", Title = "Room 2" } } },
            },
        },
        new ResourceInput { Id = "x", Title = "Other" },
    };

    private static EventInput In(EventInput e, params object[] ids)
    {
        e.ResourceIds = ids;
        return e;
    }

    [Fact]
    public void ResourceTimelineHasARowPerResourceWithLabelsAndExpanders()
    {
        var engine = Engine(BuiltInViews.ResourceTimelineDay, o => o.Resources = Nested(),
            In(Ev("a", "2026-12-10T09:00", "2026-12-10T10:00"), "r1"),
            In(Ev("b", "2026-12-10T09:30", "2026-12-10T10:30"), "r1", "x"),
            Ev("none", "2026-12-10T09:00", "2026-12-10T10:00"));
        var layout = Layout(engine);
        Assert.True(layout.HasResources);
        Assert.Equal(new[] { "Building", "Room 1", "Floor", "Room 2", "Other" }, layout.Rows.Select(r => r.Label));
        // Labels: padding, a level of indentation (16) each, and the room of the expanders on every row (any nesting)
        Assert.Equal(new[] { 26.0, 42, 42, 58, 26 }, layout.Rows.Select(r => r.LabelX));
        // The widest label (50) at level 2 with the expander room, padding on both sides, the border
        Assert.Equal(2 * 16 + 16 + 50 + 2 * 10 + 1, layout.SidebarWidth);
        var building = layout.Rows[0];
        Assert.True(building.HasChildren && building.IsExpanded);
        Assert.Equal(("\u2212", "Collapse"), (building.ExpanderText, building.ExpanderToolTip));
        Assert.Equal(10, building.ExpanderBounds!.Value.X);
        Assert.Null(layout.Rows[1].ExpanderBounds);

        // Events in the rows of their resources, colored by the row's resource; not those without resources
        Assert.Equal(new[] { ("a", 1), ("b", 1), ("b", 4) }, layout.Events.Select(b => (b.Event.Id!, b.Row)));
        Assert.Equal("#111111", layout.Events.First(b => b.Event.Id == "a").BackgroundColor);
        // Two overlapping events make row 1 higher; the last row fills the view
        Assert.Equal(Math.Ceiling(1 + 10 + 1 + 10 + 5 + 1.0), layout.Rows[1].Bounds.Height);
        Assert.Equal(400 - 60, layout.BodyHeight);
        // The hit is in the row's resource
        var row4 = layout.Rows[4].Bounds;
        Assert.Equal("x", layout.HitAt(18 * 32, row4.Y + 2)!.Value.Resource!.Id);
    }

    [Fact]
    public void CollapsingAResourceHidesItsDescendants()
    {
        var engine = Engine(BuiltInViews.ResourceTimelineWeek, o => o.Resources = Nested());
        ResourceExpandEventArgs? args = null;
        engine.ResourceExpandChanged += (_, e) => args = e;
        var layout = Layout(engine);
        Assert.Equal(new[] { "Building", "Room 1", "Floor", "Room 2", "Other" }, layout.Rows.Select(r => r.Label));

        engine.SetResourceExpanded(layout.Rows[2].Resource!, false);
        layout = Layout(engine);
        Assert.Equal(new[] { "Building", "Room 1", "Floor", "Other" }, layout.Rows.Select(r => r.Label));
        Assert.Equal(("+", "Expand"), (layout.Rows[2].ExpanderText, layout.Rows[2].ExpanderToolTip));
        Assert.Equal(("f", false, BuiltInViews.ResourceTimelineWeek), (args!.Resource.Id, args.Expanded, args.View.Type));

        engine.SetResourceExpanded(layout.Rows[0].Resource!, false);
        Assert.Equal(new[] { "Building", "Other" }, Layout(engine).Rows.Select(r => r.Label));
        // Time grids show all resources
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.ResourceTimeGridDay);
        Assert.Equal(5, engine.ViewResources.Count);
    }

    [Fact]
    public void ResourcesCanStartCollapsed()
    {
        var resources = Nested();
        resources[0].Children!.OfType<ResourceInput>().Last().Expanded = true;   // Floor
        var engine = Engine(BuiltInViews.ResourceTimelineWeek, o =>
        {
            o.Resources = resources;
            o.ResourcesInitiallyExpanded = false;
        });
        Assert.Equal(new[] { "Building", "Other" }, Layout(engine).Rows.Select(r => r.Label));
        engine.SetResourceExpanded(engine.ViewResources[0], true);
        // Floor was given expanded: Room 2 shows with it
        Assert.Equal(new[] { "Building", "Room 1", "Floor", "Room 2", "Other" }, Layout(engine).Rows.Select(r => r.Label));
    }

    [Fact]
    public void FlatResourcesHaveNoExpanderRoomAndTheTextsAreLocalized()
    {
        var engine = Engine(BuiltInViews.ResourceTimelineMonth, o =>
        {
            o.Resources = new[] { new ResourceInput { Id = "a", Title = "A" } };
            o.ButtonText = new System.Collections.Generic.Dictionary<string, string> { ["collapse"] = "Close" };
        });
        var layout = Layout(engine);
        Assert.Equal(10, layout.Rows.Single().LabelX);
        Assert.True(layout.IsMonthView);
        engine.SetOption(CalendarOptionKeys.Resources, Nested());
        Assert.Equal("Close", Layout(engine).Rows[0].ExpanderToolTip);
        engine.SetOption(CalendarOptionKeys.Culture, CultureInfo.GetCultureInfo("ja-JP"));
        engine.SetOption(CalendarOptionKeys.ButtonText, new System.Collections.Generic.Dictionary<string, string>());
        engine.SetResourceExpanded(engine.ViewResources[0], false);
        Assert.Equal("展開", Layout(engine).Rows[0].ExpanderToolTip);
    }

    [Fact]
    public void DraggingToAnotherRowMovesTheEventToItsResource()
    {
        var engine = Engine(BuiltInViews.ResourceTimelineDay, o =>
        {
            o.Resources = Nested();
            o.Editable = true;
        }, In(Ev("a", "2026-12-10T09:00", "2026-12-10T10:00"), "r1"));
        var layout = Layout(engine);
        var from = layout.HitAt(18 * 32 + 5, layout.Rows[1].Bounds.Y + 3)!.Value;
        var to = layout.HitAt(18 * 32 + 5, layout.Rows[3].Bounds.Y + 3)!.Value;
        var ia = engine.Interaction;
        ia.PointerDownOnEvent(engine.GetEventById("a")!, from, new PointerPoint(0, 0));
        ia.PointerMove(new PointerPoint(0, 50), to);
        var preview = Layout(engine).Events.Single(b => b.IsPreview);
        Assert.Equal(3, preview.Row);
        EventChangeEventArgs? drop = null;
        engine.EventDrop += (_, e) => drop = e;
        ia.PointerUp(new PointerPoint(0, 50), to);
        Assert.Equal(new[] { "r2" }, engine.GetEventById("a")!.ResourceIds);
        Assert.Equal(("r1", "r2"), (drop!.OldResource!.Id, drop.NewResource!.Id));
    }
}
