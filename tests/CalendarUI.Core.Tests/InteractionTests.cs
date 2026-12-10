using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>tests/unit/interaction.test.js (prepareResize, candidates) and the controller (Action.svelte).</summary>
public class InteractionTests
{
    private static readonly CalendarDuration Snap = CalendarDuration.Parse("00:30");
    private static readonly CalendarDuration Hour = CalendarDuration.Parse("01:00");

    private static CalendarEvent Event(string start, string end, bool allDay = false) =>
        EventFactory.CreateEvent(new EventInput { Id = "e", Start = DateMath.ParseIso(start), End = DateMath.ParseIso(end), AllDay = allDay })!;

    private static (string Date, string MinResize, long? Extra) Strs((DateTime Date, DateTime MinResize, CalendarDuration? Extra) r) =>
        (Str(r.Date), Str(r.MinResize), r.Extra?.Seconds);

    // --- prepareResize

    [Fact]
    public void AnchorsTheEndOfATimedEventToItsLastSlot() =>
        Assert.Equal(("2026-11-03T11:30:00", "2026-11-03T10:30:00", (long?)null),
            Strs(InteractionActions.PrepareResize(Event("2026-11-03T10:00", "2026-11-03T12:00"), false, false, false, Snap)));

    [Fact]
    public void AnchorsTheStartOfATimedEventToItsFirstSlot() =>
        Assert.Equal(("2026-11-03T10:00:00", "2026-11-03T11:30:00", (long?)null),
            Strs(InteractionActions.PrepareResize(Event("2026-11-03T10:00", "2026-11-03T12:00"), true, false, false, Snap)));

    [Fact]
    public void DoesNotLetAnEventShorterThanTheStepGrowByTheLimit()
    {
        var e = Event("2026-11-03T10:00", "2026-11-03T10:15");
        Assert.Equal("2026-11-03T10:15:00", Strs(InteractionActions.PrepareResize(e, false, false, false, Snap)).MinResize);
        Assert.Equal("2026-11-03T10:00:00", Strs(InteractionActions.PrepareResize(e, true, false, false, Snap)).MinResize);
    }

    [Fact]
    public void AddsAStepToAZeroDurationEvent() =>
        Assert.Equal(("2026-11-03T10:00:00", "2026-11-03T10:00:00", (long?)1800),
            Strs(InteractionActions.PrepareResize(Event("2026-11-03T10:00", "2026-11-03T10:00"), false, false, true, Snap)));

    [Fact]
    public void AnchorsAnAllDayEvent()
    {
        var e = Event("2026-11-03", "2026-11-05", allDay: true);
        Assert.Equal(("2026-11-04T00:00:00", "2026-11-04T00:00:00", (long?)null), Strs(InteractionActions.PrepareResize(e, false, true, false, null)));
        Assert.Equal(("2026-11-03T00:00:00", "2026-11-04T00:00:00", (long?)null), Strs(InteractionActions.PrepareResize(e, true, true, false, null)));
    }

    [Fact]
    public void WorksWithoutAStepForATimedEventInAGridOfDays()
    {
        var e = Event("2026-11-03T10:00", "2026-11-04T12:00");
        Assert.Equal(("2026-11-04T00:00:00", "2026-11-03T12:00:00", (long?)null), Strs(InteractionActions.PrepareResize(e, false, true, false, null)));
        Assert.Equal(("2026-11-03T00:00:00", "2026-11-04T10:00:00", (long?)null), Strs(InteractionActions.PrepareResize(e, true, true, false, null)));
    }

    [Fact]
    public void KeepsAtLeastADay()
    {
        var e = Event("2026-11-03T10:00", "2026-11-05T09:00");
        Assert.Equal("2026-11-04T09:00:00", Strs(InteractionActions.PrepareResize(e, false, true, false, null)).MinResize);
        Assert.Equal("2026-11-04T10:00:00", Strs(InteractionActions.PrepareResize(e, true, true, false, null)).MinResize);
    }

    // --- candidates

    [Fact]
    public void DragMovesBothDates()
    {
        var e = Event("2026-11-03T10:00", "2026-11-03T12:00");
        var (start, end) = InteractionActions.DragCandidate(e, CalendarDuration.Create(days: 1, seconds: 1800));
        Assert.Equal(("2026-11-04T10:30:00", "2026-11-04T12:30:00"), (Str(start), Str(end)));
    }

    [Fact]
    public void ResizeOfTheEndStopsAtTheLimit()
    {
        var e = Event("2026-11-03T10:00", "2026-11-03T12:00");
        var (_, min, _) = InteractionActions.PrepareResize(e, false, false, false, Snap);
        var r = InteractionActions.ResizeCandidate(e.Start, e.End, e, Hour, false, min);
        Assert.Equal(("2026-11-03T10:00:00", "2026-11-03T13:00:00", 3600L), (Str(r.Start), Str(r.End), r.Delta.Seconds));
        r = InteractionActions.ResizeCandidate(e.Start, e.End, e, CalendarDuration.FromSeconds(-4 * 3600), false, min);
        Assert.Equal(("2026-11-03T10:00:00", "2026-11-03T10:30:00", -5400L), (Str(r.Start), Str(r.End), r.Delta.Seconds));
    }

    [Fact]
    public void ResizeOfTheStartStopsAtTheLimit()
    {
        var e = Event("2026-11-03T10:00", "2026-11-03T12:00");
        var (_, min, _) = InteractionActions.PrepareResize(e, true, false, false, Snap);
        var r = InteractionActions.ResizeCandidate(e.Start, e.End, e, CalendarDuration.FromSeconds(-3600), true, min);
        Assert.Equal(("2026-11-03T09:00:00", "2026-11-03T12:00:00", -3600L), (Str(r.Start), Str(r.End), r.Delta.Seconds));
        r = InteractionActions.ResizeCandidate(e.Start, e.End, e, CalendarDuration.FromSeconds(4 * 3600), true, min);
        Assert.Equal(("2026-11-03T11:30:00", "2026-11-03T12:00:00", 5400L), (Str(r.Start), Str(r.End), r.Delta.Seconds));
    }

    [Fact]
    public void ResizeTakesTheSideItDoesNotChangeFromTheBase()
    {
        var e = Event("2026-11-03T10:00", "2026-11-03T12:00");
        var r = InteractionActions.ResizeCandidate(D("2026-11-03T09:00"), D("2026-11-03T14:00"), e, Hour, false, e.Start);
        Assert.Equal(("2026-11-03T09:00:00", "2026-11-03T13:00:00"), (Str(r.Start), Str(r.End)));
    }

    [Fact]
    public void SelectExtendsForwardsAndBackwards()
    {
        DateTime s = D("2026-11-03T10:00"), e = D("2026-11-03T10:30");
        Assert.Equal(("2026-11-03T10:00:00", "2026-11-03T10:30:00"), Strs2(InteractionActions.SelectCandidate(s, e, CalendarDuration.Zero, Snap)));
        Assert.Equal(("2026-11-03T10:00:00", "2026-11-03T11:30:00"), Strs2(InteractionActions.SelectCandidate(s, e, Hour, Snap)));
        Assert.Equal(("2026-11-03T09:00:00", "2026-11-03T10:30:00"),
            Strs2(InteractionActions.SelectCandidate(s, e, CalendarDuration.FromSeconds(-3600), Snap)));
        Assert.Equal(("2026-11-01T00:00:00", "2026-11-04T00:00:00"),
            Strs2(InteractionActions.SelectCandidate(D("2026-11-03"), D("2026-11-04"), CalendarDuration.FromDays(-2), CalendarDuration.FromDays(1))));
    }

    private static (string, string) Strs2((DateTime Start, DateTime End) r) => (Str(r.Start), Str(r.End));

    [Fact]
    public void EditabilityFollowsTheReferenceOrder()
    {
        var e = Event("2026-11-03T10:00", "2026-11-03T12:00");
        Assert.False(InteractionActions.IsDraggable(e, null, false));
        Assert.True(InteractionActions.IsDraggable(e, null, true));
        Assert.False(InteractionActions.IsDraggable(e, false, true));
        Assert.True(InteractionActions.IsDraggable(e with { Editable = true }, null, false));
        Assert.False(InteractionActions.IsDraggable(e with { StartEditable = false, Editable = true }, true, true));
        Assert.True(InteractionActions.IsResizable(e with { DurationEditable = true }, false, false));
        Assert.False(InteractionActions.IsDraggable(e with { Display = EventDisplay.Background }, true, true));
    }

    [Fact]
    public void ScrollNearEdges()
    {
        Assert.Equal(0, InteractionActions.ScrollNearEdges(100, 0, 300));
        Assert.Equal(-8, InteractionActions.ScrollNearEdges(-50, 0, 300));
        Assert.Equal(-4, InteractionActions.ScrollNearEdges(12, 0, 300));
        Assert.Equal(4, InteractionActions.ScrollNearEdges(288, 0, 300));
    }

    [Fact]
    public void ResizerAt()
    {
        var b = new LayoutRect(0, 0, 100, 20);
        Assert.False(InteractionActions.ResizerAt(b, 95, 10, false, false));
        Assert.Null(InteractionActions.ResizerAt(b, 50, 10, false, true));
        Assert.True(InteractionActions.ResizerAt(b, 3, 10, false, true));
        Assert.Null(InteractionActions.ResizerAt(b, 3, 10, false, false));
        Assert.False(InteractionActions.ResizerAt(b, 50, 15, true, false));
    }

    // --- controller

    private static CalendarEngine Engine(Action<CalendarOptions>? configure = null)
    {
        var options = new CalendarOptions
        {
            View = BuiltInViews.TimeGridWeek,
            Culture = CultureInfo.GetCultureInfo("en-US"),
            Editable = true,
            Events = new[]
            {
                new EventInput { Id = "a", Title = "A", Start = D("2026-12-10T09:00"), End = D("2026-12-10T10:00") },
                new EventInput { Id = "d", Title = "D", Start = D("2026-12-08"), End = D("2026-12-09"), AllDay = true },
            },
        };
        configure?.Invoke(options);
        var engine = new CalendarEngine(options, Clock());
        engine.Initialize();
        return engine;
    }

    private static DateHit Timed(string date) => new(D(date), false);

    private static PointerPoint P(double x, double y) => new(x, y);

    [Fact]
    public void ClickWithoutMovingRaisesEventClick()
    {
        var engine = Engine();
        var clicks = new List<string>();
        var drops = 0;
        engine.EventClick += (_, e) => clicks.Add(e.Event.Id);
        engine.EventDrop += (_, _) => drops++;
        var ia = engine.Interaction;
        ia.PointerDownOnEvent(engine.GetEventById("a")!, Timed("2026-12-10T09:30"), P(0, 0));
        ia.PointerMove(P(3, 0), Timed("2026-12-10T09:30"));
        Assert.False(ia.IsInteracting);
        ia.PointerUp(P(3, 0), Timed("2026-12-10T09:30"));
        Assert.Equal(new[] { "a" }, clicks);
        Assert.Equal(0, drops);
        Assert.Equal(InteractionKind.None, ia.Kind);
    }

    [Fact]
    public void DragShowsAPreviewAndDropsTheEvent()
    {
        var engine = Engine();
        var log = new List<string>();
        EventChangeEventArgs? drop = null;
        engine.EventDragStart += (_, e) => log.Add("start " + e.Event.Id);
        engine.EventDragStop += (_, e) => log.Add("stop " + Str(e.Event.Start));
        engine.EventDrop += (_, e) => { log.Add("drop"); drop = e; };
        var ia = engine.Interaction;

        ia.PointerDownOnEvent(engine.GetEventById("a")!, Timed("2026-12-10T09:30"), P(0, 0));
        ia.PointerMove(P(0, 40), Timed("2026-12-11T11:00"));
        Assert.True(ia.IsInteracting);
        Assert.Equal("a", engine.GhostEventId);
        Assert.Equal((D("2026-12-11T10:30"), EventDisplay.Preview), (engine.InteractionPreview!.Start, engine.InteractionPreview.Display));
        var layout = TimeGridLayout.Build(engine, 771, new TimeGridMetrics { SidebarPadding = 10 }, _ => 50);
        Assert.True(layout.Events.Single(b => !b.IsPreview).IsGhost);
        Assert.Equal(5, layout.Events.Single(b => b.IsPreview).Column);

        // A hit in the other grid kind is ignored: the preview stays
        ia.PointerMove(P(0, 60), new DateHit(D("2026-12-12"), true));
        Assert.Equal(D("2026-12-11T10:30"), engine.InteractionPreview!.Start);

        ia.PointerUp(P(0, 40), Timed("2026-12-11T11:00"));
        Assert.Equal(new[] { "start a", "stop 2026-12-10T09:00:00", "drop" }, log);
        Assert.Equal((D("2026-12-11T10:30"), D("2026-12-11T11:30")), (engine.GetEventById("a")!.Start, engine.GetEventById("a")!.End));
        Assert.Equal(CalendarDuration.FromSeconds(86400 + 5400), drop!.Delta);
        Assert.Null(engine.InteractionPreview);
        Assert.Null(engine.GhostEventId);

        drop.Revert();
        Assert.Equal(D("2026-12-10T09:00"), engine.GetEventById("a")!.Start);
    }

    [Fact]
    public void ConstraintKeepsTheLastAllowedPosition()
    {
        var engine = Engine(o => o.DragConstraint = info => info.Event.Start.Day != 12);
        var ia = engine.Interaction;
        ia.PointerDownOnEvent(engine.GetEventById("a")!, Timed("2026-12-10T09:00"), P(0, 0));
        ia.PointerMove(P(10, 0), Timed("2026-12-11T09:00"));
        ia.PointerMove(P(20, 0), Timed("2026-12-12T09:00"));
        Assert.True(ia.IsRefused);
        Assert.Equal(D("2026-12-11T09:00"), engine.InteractionPreview!.Start);
        ia.PointerUp(P(20, 0), Timed("2026-12-12T09:00"));
        // Released on a refused position: the event stays where it was
        Assert.Equal(D("2026-12-10T09:00"), engine.GetEventById("a")!.Start);
    }

    [Fact]
    public void EscapeCancelsADrag()
    {
        var engine = Engine();
        var drops = 0;
        var stops = 0;
        engine.EventDrop += (_, _) => drops++;
        engine.EventDragStop += (_, _) => stops++;
        var ia = engine.Interaction;
        ia.PointerDownOnEvent(engine.GetEventById("a")!, Timed("2026-12-10T09:00"), P(0, 0));
        ia.PointerMove(P(10, 0), Timed("2026-12-11T09:00"));
        ia.Cancel();
        Assert.Equal((0, 1), (drops, stops));
        Assert.Equal(D("2026-12-10T09:00"), engine.GetEventById("a")!.Start);
        Assert.Null(engine.InteractionPreview);
    }

    [Fact]
    public void ResizeTheEnd()
    {
        var engine = Engine();
        EventChangeEventArgs? resize = null;
        engine.EventResize += (_, e) => resize = e;
        var ia = engine.Interaction;
        ia.PointerDownOnResizer(engine.GetEventById("a")!, false, false, Timed("2026-12-10T09:30"), P(0, 0));
        // The anchor is the last slot (09:30): the pointer at 11:00 adds 1.5 hours
        ia.PointerMove(P(0, 50), Timed("2026-12-10T11:00"));
        ia.PointerUp(P(0, 50), Timed("2026-12-10T11:00"));
        Assert.Equal(D("2026-12-10T11:30"), engine.GetEventById("a")!.End);
        Assert.Equal(5400, resize!.EndDelta.Seconds);
        Assert.Equal(0, resize.StartDelta.Seconds);
    }

    [Fact]
    public void ResizeFromStartNeedsTheOption()
    {
        var engine = Engine();
        var ia = engine.Interaction;
        ia.PointerDownOnResizer(engine.GetEventById("a")!, true, false, Timed("2026-12-10T09:00"), P(0, 0));
        Assert.Equal(InteractionKind.Drag, ia.Kind);
        ia.Cancel();

        engine.SetOption(CalendarOptionKeys.EventResizableFromStart, true);
        ia.PointerDownOnResizer(engine.GetEventById("a")!, true, false, Timed("2026-12-10T09:00"), P(0, 0));
        Assert.Equal(InteractionKind.ResizeStart, ia.Kind);
        ia.PointerMove(P(0, 50), Timed("2026-12-10T08:00"));
        ia.PointerUp(P(0, 50), Timed("2026-12-10T08:00"));
        Assert.Equal(D("2026-12-10T08:00"), engine.GetEventById("a")!.Start);
    }

    [Fact]
    public void NotEditableEventsOnlyClick()
    {
        var engine = Engine(o => o.Editable = false);
        var ia = engine.Interaction;
        ia.PointerDownOnEvent(engine.GetEventById("a")!, Timed("2026-12-10T09:00"), P(0, 0));
        Assert.Equal(InteractionKind.EventClick, ia.Kind);
        ia.PointerMove(P(50, 50), Timed("2026-12-11T09:00"));
        Assert.False(ia.IsInteracting);
        ia.PointerUp(P(50, 50), Timed("2026-12-11T09:00"));
        Assert.Equal(D("2026-12-10T09:00"), engine.GetEventById("a")!.Start);
    }

    [Fact]
    public void DateClickAndSelect()
    {
        var engine = Engine();
        var clicks = new List<DateTime>();
        var selects = new List<(DateTime, DateTime, bool)>();
        var unselects = 0;
        engine.DateClick += (_, e) => clicks.Add(e.Date);
        engine.Select += (_, e) => selects.Add((e.Start, e.End, e.AllDay));
        engine.Unselected += (_, _) => unselects++;
        var ia = engine.Interaction;

        // Not selectable: a click
        ia.PointerDownOnDate(Timed("2026-12-09T14:00"), P(0, 0));
        ia.PointerUp(P(0, 0), Timed("2026-12-09T14:00"));
        Assert.Equal(new[] { D("2026-12-09T14:00") }, clicks);

        engine.SetOption(CalendarOptionKeys.Selectable, true);
        ia.PointerDownOnDate(Timed("2026-12-09T14:00"), P(0, 0));
        ia.PointerMove(P(0, 30), Timed("2026-12-09T15:00"));
        Assert.Equal((D("2026-12-09T14:00"), D("2026-12-09T15:30")), (engine.Selection!.Start, engine.Selection.End));
        var layout = TimeGridLayout.Build(engine, 771, new TimeGridMetrics { SidebarPadding = 10 }, _ => 50);
        Assert.Equal(new LayoutRect(71 + 300, 28 * 24, 100, 3 * 24), layout.Selection.Single());
        ia.PointerUp(P(0, 30), Timed("2026-12-09T15:00"));
        Assert.Equal(new[] { (D("2026-12-09T14:00"), D("2026-12-09T15:30"), false) }, selects);
        Assert.NotNull(engine.Selection);

        // A click elsewhere clears the selection (unselectAuto) and is a date click
        ia.PointerDownOnDate(Timed("2026-12-10T08:00"), P(0, 0));
        ia.PointerUp(P(0, 0), Timed("2026-12-10T08:00"));
        Assert.Null(engine.Selection);
        Assert.Equal(1, unselects);
        Assert.Equal(2, clicks.Count);
    }

    [Fact]
    public void SelectConstraintAndAllDaySelectionInTheDayGrid()
    {
        var engine = Engine(o =>
        {
            o.View = BuiltInViews.DayGridMonth;
            o.Selectable = true;
            o.SelectConstraint = info => (info.End - info.Start).TotalDays <= 3;
        });
        var ia = engine.Interaction;
        ia.PointerDownOnDate(new DateHit(D("2026-12-14"), true), P(0, 0));
        ia.PointerMove(P(40, 0), new DateHit(D("2026-12-16"), true));
        ia.PointerMove(P(80, 0), new DateHit(D("2026-12-18"), true));
        Assert.True(ia.IsRefused);
        Assert.Equal((D("2026-12-14"), D("2026-12-17")), (engine.Selection!.Start, engine.Selection.End));
        var layout = DayGridLayout.Build(engine, 700, 500, new DayGridMetrics());
        Assert.Single(layout.Selection);
        Assert.Equal(new DateHit(D("2026-12-14"), true), layout.HitAt(150, layout.RowTops[2] + 5));
        // Released on a refused position the selection is dropped (Action.svelte finish), so go back first
        ia.PointerMove(P(40, 0), new DateHit(D("2026-12-16"), true));
        Assert.False(ia.IsRefused);
        ia.PointerUp(P(40, 0), new DateHit(D("2026-12-16"), true));
        Assert.Equal(D("2026-12-17"), engine.Selection!.End);
        engine.Unselect();
        Assert.Null(engine.Selection);
    }

    [Fact]
    public void PointerEventFollowsTheHoveredTime()
    {
        var engine = Engine(o => o.Pointer = true);
        engine.Interaction.Hover(Timed("2026-12-10T13:00"));
        Assert.Equal((D("2026-12-10T13:00"), D("2026-12-10T13:30")), (engine.PointerEvent!.Start, engine.PointerEvent.End));
        var layout = TimeGridLayout.Build(engine, 771, new TimeGridMetrics { SidebarPadding = 10 }, _ => 50);
        Assert.Single(layout.Events, b => b.IsPointer);
        engine.Interaction.Hover(null);
        Assert.Null(engine.PointerEvent);
    }

    [Fact]
    public void TimeGridHitsSnap()
    {
        var engine = Engine(o => o.SnapDuration = TimeSpan.FromMinutes(15));
        var layout = TimeGridLayout.Build(engine, 771, new TimeGridMetrics { SidebarPadding = 10 }, _ => 50);
        // 24px per 30 minutes: 15 minute steps of 12px
        Assert.Equal(Timed("2026-12-10T09:15"), layout.HitAt(480, 18 * 24 + 13));
        Assert.Equal(Timed("2026-12-06T00:00"), layout.HitAt(-100, -50, clamp: true));
        Assert.Equal(new DateHit(D("2026-12-10"), true), layout.AllDayHitAt(480));
    }

    [Fact]
    public void HoverAndPlainClicks()
    {
        var engine = Engine();
        var log = new List<string>();
        engine.EventPointerEnter += (_, e) => log.Add("enter " + e.Event.Id);
        engine.EventPointerLeave += (_, e) => log.Add("leave " + e.Event.Id);
        engine.EventClick += (_, e) => log.Add("click " + e.Event.Id);
        var a = engine.GetEventById("a")!;
        var d = engine.GetEventById("d")!;
        engine.Interaction.HoverEvent(a);
        engine.Interaction.HoverEvent(a);
        engine.Interaction.HoverEvent(d);
        engine.Interaction.HoverEvent(null);
        engine.Interaction.ClickEvent(a);
        Assert.Equal(new[] { "enter a", "leave a", "enter d", "leave d", "click a" }, log);
    }
}
