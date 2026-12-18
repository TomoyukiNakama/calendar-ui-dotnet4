using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>lib/resources.js, the resource options and plugins/resource-time-grid (docs/spec/11-resources.md).</summary>
public class ResourceTests
{
    // As TimeGridLayoutTests: sidebar 71; header rows 30 high
    private static readonly TimeGridMetrics M = new()
    {
        HeaderHeight = 30, EventHeight = 10, EventColumnGap = 5, SidebarPadding = 10, LabelHeight = 10,
    };

    private static ResourceInput[] Rooms() => new[]
    {
        new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#ff0000" },
        new ResourceInput { Id = 2, Title = "Room B" },
    };

    private static EventInput Ev(string id, string start, string? end, params object[] resourceIds)
    {
        var e = EventInput.FromIso(start, end, id);
        e.Id = id;
        e.ResourceIds = resourceIds;
        return e;
    }

    private static CalendarEngine Engine(string view, Action<CalendarOptions>? configure = null, params EventInput[] events)
    {
        var options = new CalendarOptions
        {
            View = view,
            Culture = CultureInfo.GetCultureInfo("en-US"),
            Resources = Rooms(),
            Events = events,
        };
        configure?.Invoke(options);
        return new CalendarEngine(options, Clock());
    }

    private static TimeGridLayout Layout(CalendarEngine e, double width = 771) => TimeGridLayout.Build(e, width, M, _ => 50);

    // --- normalization

    [Fact]
    public void ResourcesAreNormalizedIntoAFlatTree()
    {
        var resources = CalendarResource.CreateResources(new[]
        {
            new ResourceInput
            {
                Id = 1, Title = "Building",
                Children = new[] { new ResourceInput { Id = 11, Title = "Floor 1" }, new ResourceInput { Id = 12 } },
            },
            new ResourceInput(),
        });
        Assert.Equal(new[] { "1", "11", "12", "" }, resources.Select(r => r.Id));
        Assert.Equal(new[] { 0, 1, 1, 0 }, resources.Select(r => r.Level));
        Assert.Same(resources[0], resources[1].Parent);
        Assert.Equal(new[] { "11", "12" }, resources[0].Children.Select(r => r.Id));
        Assert.Equal("", resources[2].Title);
    }

    [Fact]
    public void EventsTakeTheColorsOfTheirFirstResource()
    {
        var engine = Engine(BuiltInViews.TimeGridWeek, null,
            Ev("1", "2026-12-08T10:00", "2026-12-08T11:00", 2, "a"),
            Ev("2", "2026-12-09T10:00", "2026-12-09T11:00", 2));
        var layout = Layout(engine);
        Assert.Equal("#ff0000", layout.Events.Single(b => b.Event.Id == "1").BackgroundColor);
        Assert.Null(layout.Events.Single(b => b.Event.Id == "2").BackgroundColor);
    }

    [Fact]
    public void FilterEventsWithResourcesHidesEventsWithoutAKnownResource()
    {
        var engine = Engine(BuiltInViews.TimeGridWeek, o => o.FilterEventsWithResources = true,
            Ev("1", "2026-12-08T10:00", "2026-12-08T11:00", "a"),
            Ev("2", "2026-12-08T10:00", "2026-12-08T11:00", "x"),
            Ev("3", "2026-12-08T10:00", "2026-12-08T11:00"));
        Assert.Equal(new[] { "1" }, engine.FilteredEvents.Select(e => e.Id));
    }

    [Fact]
    public void ViewResourcesFollowFilterResourcesWithEventsAndFallBackToAPlaceholder()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridWeek, null, Ev("1", "2026-12-08T10:00", "2026-12-08T11:00", 2));
        Assert.Equal(new[] { "a", "2" }, engine.ViewResources.Select(r => r.Id));
        engine.SetOption(CalendarOptionKeys.FilterResourcesWithEvents, true);
        Assert.Equal(new[] { "2" }, engine.ViewResources.Select(r => r.Id));
        engine.Next();
        Assert.Equal(new[] { "" }, engine.ViewResources.Select(r => r.Id));   // no events: one column without resource

        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridWeek);
        Assert.Empty(engine.ViewResources);
    }

    [Fact]
    public void ResourceLabelContentReplacesTheTitle()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridDay, o => o.ResourceLabelContent = i => i.Resource.Id == "a" ? "A!" : null);
        Assert.Equal(new[] { "A!", "Room B" }, Layout(engine).HeaderCells.Select(c => c.Text));
    }

    // --- resource time grid

    [Fact]
    public void ResourceTimeGridDayHasAColumnPerResource()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridDay, null,
            Ev("1", "2026-12-10T10:00", "2026-12-10T11:00", "a"),
            Ev("2", "2026-12-10T10:00", "2026-12-10T11:00", 2, "a"),
            Ev("3", "2026-12-10T10:00", "2026-12-10T11:00"),
            Ev("4", "2026-12-10", null, 2));
        var layout = Layout(engine);
        Assert.True(layout.HasResources);
        Assert.Equal(2, layout.DayColumns.Count);
        Assert.Equal(350, layout.ColumnWidth);
        Assert.Equal(new[] { "a", "2" }, layout.DayColumns.Select(c => c.Resource!.Id));
        Assert.All(layout.DayColumns, c => Assert.Equal(D("2026-12-10"), c.Date));

        // One header row with the resource titles
        Assert.Equal(30, layout.HeaderHeight);
        Assert.Equal(new[] { "Room A", "Room B" }, layout.HeaderCells.Select(c => c.Text));
        Assert.Equal(new LayoutRect(71 + 350, 0, 350, 30), layout.HeaderCells[1].Bounds);
        Assert.Same(layout.DayColumns[1].Resource, layout.HeaderCells[1].Resource);

        // Events show in the columns of their resources; one without resources nowhere
        Assert.Equal(new[] { ("1", 0), ("2", 0), ("2", 1) }.OrderBy(x => x),
            layout.Events.Select(b => (b.Event.Id, b.Column)).OrderBy(x => x));
        Assert.Equal("#ff0000", layout.Events.First(b => b.Event.Id == "2" && b.Column == 0).BackgroundColor);
        Assert.Null(layout.Events.First(b => b.Event.Id == "2" && b.Column == 1).BackgroundColor);
        var allDay = Assert.Single(layout.AllDayEvents);
        Assert.Equal(1, allDay.Column);
        Assert.Equal(30, layout.AllDayBounds.Y);

        // Hits carry the resource
        var hit = layout.HitAt(71 + 400, 20 * 24)!.Value;
        Assert.Equal(("2", D("2026-12-10T10:00")), (hit.Resource!.Id, hit.Date));
        Assert.Equal("a", layout.AllDayHitAt(100)!.Value.Resource!.Id);
    }

    [Fact]
    public void ResourceTimeGridWeekPutsResourcesAboveDates()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridWeek, o => o.NowIndicator = true,
            Ev("1", "2026-12-09", "2026-12-11", 2));
        var layout = Layout(engine, 71 + 1400);
        Assert.Equal(14, layout.DayColumns.Count);
        Assert.Equal(60, layout.HeaderHeight);
        Assert.Equal(60, layout.AllDayBounds.Y);

        // Row 1: a cell per resource over its 7 days; row 2: the days
        var top = layout.HeaderCells.Where(c => c.Bounds.Y == 0).ToArray();
        Assert.Equal(new[] { "Room A", "Room B" }, top.Select(c => c.Text));
        Assert.Equal(700, top[0].Bounds.Width);
        var days = layout.HeaderCells.Where(c => c.Bounds.Y == 30).ToArray();
        Assert.Equal(14, days.Length);
        Assert.Equal("Sun, 12/6", days[7].Text);
        Assert.Null(days[7].Resource);

        Assert.True(layout.DayColumns[6].EndsGroup);
        Assert.False(layout.DayColumns[13].EndsGroup);
        Assert.Equal("2", layout.DayColumns[7].Resource!.Id);

        // The all-day event spans two days of resource 2
        var box = Assert.Single(layout.AllDayEvents);
        Assert.Equal((10, 2), (box.Column, box.Span));

        // Now indicator: today (Thursday) in each resource
        Assert.Equal(new[] { 71 + 400.0, 71 + 1100.0 }, layout.NowIndicators.Select(r => r.X));
        Assert.All(layout.NowIndicators, r => Assert.Equal(100, r.Width));
    }

    [Fact]
    public void DatesAboveResourcesSwapsTheHeaderRows()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridWeek, o =>
        {
            o.DatesAboveResources = true;
            o.NowIndicator = true;
        }, Ev("1", "2026-12-09", "2026-12-11", 2, "a"));
        var layout = Layout(engine, 71 + 1400);
        var top = layout.HeaderCells.Where(c => c.Bounds.Y == 0).ToArray();
        Assert.Equal(7, top.Length);
        Assert.Equal(("Sun, 12/6", 200.0), (top[0].Text, top[0].Bounds.Width));
        var resources = layout.HeaderCells.Where(c => c.Bounds.Y == 30).Select(c => c.Text).ToArray();
        Assert.Equal(new[] { "Room A", "Room B" }, resources.Take(2));
        Assert.Equal(new[] { "a", "2", "a" }, layout.DayColumns.Take(3).Select(c => c.Resource!.Id));
        Assert.True(layout.DayColumns[1].EndsGroup);

        // An all-day event of two resources over two days: one part per column
        Assert.Equal(new[] { 6, 7, 8, 9 }, layout.AllDayEvents.Select(b => b.Column).OrderBy(c => c));
        Assert.All(layout.AllDayEvents, b => Assert.Equal(1, b.Span));

        // Today's columns are adjacent: one line over both resources
        var now = Assert.Single(layout.NowIndicators);
        Assert.Equal((71 + 800.0, 200.0), (now.X, now.Width));
    }

    // --- interactions

    private static DateHit Hit(TimeGridLayout layout, string resourceId, string time)
    {
        var column = layout.DayColumns.First(c => c.Resource!.Id == resourceId);
        var hit = layout.HitAt(column.Bounds.X + 1, (D(time) - column.Start).TotalHours * 48)!.Value;
        Assert.Equal(D(time), hit.Date);
        return hit;
    }

    [Fact]
    public void DraggingToAnotherResourceMovesTheEvent()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridDay, o => o.Editable = true,
            Ev("1", "2026-12-10T10:00", "2026-12-10T11:00", "a", "x"));
        EventChangeEventArgs? drop = null;
        engine.EventDrop += (_, e) => drop = e;
        var layout = Layout(engine);
        var ia = engine.Interaction;
        ia.PointerDownOnEvent(engine.GetEventById("1")!, Hit(layout, "a", "2026-12-10T10:00"), new PointerPoint(0, 0));
        ia.PointerMove(new PointerPoint(400, 40), Hit(layout, "2", "2026-12-10T11:00"));
        Assert.Equal(new[] { "x", "2" }, engine.InteractionPreview!.ResourceIds);
        Assert.Equal(1, Layout(engine).Events.Single(b => b.IsPreview).Column);
        ia.PointerUp(new PointerPoint(400, 40), Hit(layout, "2", "2026-12-10T11:00"));

        Assert.NotNull(drop);
        Assert.Equal(new[] { "x", "2" }, engine.GetEventById("1")!.ResourceIds);
        Assert.Equal(D("2026-12-10T11:00"), drop!.Event.Start);
        Assert.Equal(("a", "2"), (drop.OldResource!.Id, drop.NewResource!.Id));
        drop.Revert();
        Assert.Equal(new[] { "a", "x" }, engine.GetEventById("1")!.ResourceIds);
    }

    [Fact]
    public void DraggingInTheSameResourceKeepsItAndReportsNoResource()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridDay, o => o.Editable = true,
            Ev("1", "2026-12-10T10:00", "2026-12-10T11:00", "a"));
        EventChangeEventArgs? drop = null;
        engine.EventDrop += (_, e) => drop = e;
        var layout = Layout(engine);
        engine.Interaction.PointerDownOnEvent(engine.GetEventById("1")!, Hit(layout, "a", "2026-12-10T10:00"), new PointerPoint(0, 0));
        engine.Interaction.PointerMove(new PointerPoint(0, 40), Hit(layout, "a", "2026-12-10T12:00"));
        engine.Interaction.PointerUp(new PointerPoint(0, 40), Hit(layout, "a", "2026-12-10T12:00"));
        Assert.Equal(new[] { "a" }, engine.GetEventById("1")!.ResourceIds);
        Assert.Null(drop!.OldResource);
        Assert.Null(drop.NewResource);
    }

    [Fact]
    public void SelectionsStayInTheirResourceAndReportIt()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridDay, o => o.Selectable = true);
        SelectEventArgs? select = null;
        engine.Select += (_, e) => select = e;
        var layout = Layout(engine);
        var ia = engine.Interaction;
        ia.PointerDownOnDate(Hit(layout, "2", "2026-12-10T10:00"), new PointerPoint(0, 0));
        ia.PointerMove(new PointerPoint(0, 40), Hit(layout, "2", "2026-12-10T11:00"));
        ia.PointerMove(new PointerPoint(-300, 80), Hit(layout, "a", "2026-12-10T12:00"));  // ignored: other resource
        Assert.Equal(D("2026-12-10T11:30"), engine.Selection!.End);
        var selection = Assert.Single(Layout(engine).Selection);
        Assert.Equal(71 + 350, selection.X);
        ia.PointerUp(new PointerPoint(-300, 80), Hit(layout, "a", "2026-12-10T12:00"));
        Assert.Equal(("2", D("2026-12-10T10:00"), D("2026-12-10T11:30")), (select!.Resource!.Id, select.Start, select.End));
    }

    [Fact]
    public void DateClickAndPointerCarryTheResource()
    {
        var engine = Engine(BuiltInViews.ResourceTimeGridDay, o => o.Pointer = true);
        DateClickEventArgs? click = null;
        engine.DateClick += (_, e) => click = e;
        var layout = Layout(engine);
        var hit = Hit(layout, "2", "2026-12-10T10:00");
        engine.Interaction.Hover(hit);
        var pointer = Layout(engine).Events.Single(b => b.IsPointer);
        Assert.Equal(1, pointer.Column);
        engine.Interaction.PointerDownOnDate(hit, new PointerPoint(0, 0));
        engine.Interaction.PointerUp(new PointerPoint(0, 0), hit);
        Assert.Equal("2", click!.Resource!.Id);
    }

    [Fact]
    public void ResourceTimeGridViewsAreKnownWithTheirDefaults()
    {
        Assert.True(BuiltInViews.TryGet(BuiltInViews.ResourceTimeGridWeek, out var week));
        Assert.Equal((ViewFamily.TimeGrid, true), (week.Family, week.HasResources));
        var engine = Engine(BuiltInViews.ResourceTimeGridDay);
        Assert.Equal("December 10, 2026", engine.View.Title);
        Assert.Equal("Day", engine.GetButtonText(BuiltInViews.ResourceTimeGridDay));
        Assert.Equal("Week", engine.GetButtonText(BuiltInViews.ResourceTimeGridWeek));
    }
}
