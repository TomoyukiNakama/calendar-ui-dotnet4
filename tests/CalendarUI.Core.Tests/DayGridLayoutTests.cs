using System;
using System.Globalization;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>plugins/day-grid and lib/chunks.js: grid, chunks, stacking, dayMaxEvents.</summary>
public class DayGridLayoutTests
{
    // Simple metrics: header 30, day head 20, events 10 high, foot 15, rows at least 50, gap 5
    private static readonly DayGridMetrics M = new()
    {
        HeaderHeight = 30, DayHeadHeight = 20, EventHeight = 10, DayFootHeight = 15, MinRowHeight = 50, EventColumnGap = 5,
    };

    private static CalendarEngine Engine(Action<CalendarOptions>? configure = null, params EventInput[] events)
    {
        var options = new CalendarOptions
        {
            View = BuiltInViews.DayGridMonth,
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

    private static DayGridLayout Layout(CalendarEngine e, double viewport = 300) => DayGridLayout.Build(e, 700, viewport, M);

    [Fact]
    public void MonthGridHasWholeWeeks()
    {
        var layout = Layout(Engine());
        Assert.Equal(7, layout.Columns);
        Assert.Equal(5, layout.Rows);
        Assert.Equal(35, layout.Cells.Count);
        Assert.Equal(new[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" }, layout.HeaderCells.Select(h => h.Text));
        Assert.Equal(new LayoutRect(100, 0, 100, 30), layout.HeaderCells[1].Bounds);
    }

    [Fact]
    public void CellStates()
    {
        var layout = Layout(Engine(o => o.HighlightedDates = new[] { D("2026-12-24") }));
        var first = layout.Cells[0];
        Assert.Equal(D("2026-11-29"), first.Date);
        Assert.True(first.IsOtherMonth);
        Assert.Equal("29", first.DayText);
        var today = layout.Cells.Single(c => c.IsToday);
        Assert.Equal(D("2026-12-10"), today.Date);
        Assert.False(today.IsOtherMonth);
        Assert.True(layout.Cells.Single(c => c.Date == D("2026-12-24")).IsHighlighted);
        Assert.True(layout.Cells.Last().IsLastRow && layout.Cells.Last().IsLastColumn);
    }

    [Fact]
    public void HiddenDaysReduceColumns()
    {
        var layout = Layout(Engine(o => o.HiddenDays = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday }));
        Assert.Equal(5, layout.Columns);
        Assert.Equal(25, layout.Cells.Count);
        Assert.Equal(140, layout.ColumnWidth);
    }

    [Fact]
    public void WeekNumbersOnFirstDayOfWeek()
    {
        var layout = Layout(Engine(o => o.WeekNumbers = true));
        var numbered = layout.Cells.Where(c => c.WeekNumberText != null).ToArray();
        Assert.Equal(5, numbered.Length);
        Assert.All(numbered, c => Assert.Equal(DayOfWeek.Sunday, c.Date.DayOfWeek));
        // Western weeks: week 1 is 2025-12-28 .. 2026-01-03, so 2026-12-06 starts week 50
        Assert.Equal("W50", numbered[1].WeekNumberText);
    }

    [Fact]
    public void EventsStackBelowTheDayHead()
    {
        var layout = Layout(Engine(null, Ev("a", "2026-12-10"), Ev("b", "2026-12-10T09:00:00")));
        var a = layout.Events.Single(e => e.Event.Id == "a");
        var b = layout.Events.Single(e => e.Event.Id == "b");
        var row = layout.Cells.Single(c => c.Date == D("2026-12-10")).Row;
        Assert.Equal(layout.RowTops[row] + 20, a.Bounds.Y);
        Assert.Equal(a.Bounds.Bottom + 1, b.Bounds.Y);  // eventGap 1
        Assert.Equal(400, a.Bounds.X);                   // Thursday column
        Assert.Equal(95, a.Bounds.Width);                // column minus the gap
        Assert.Equal("", a.TimeText);
        Assert.Equal("9:00 AM", b.TimeText);            // no end in day grids
    }

    [Fact]
    public void MultiDayEventsSpanColumnsAndPushLaterEventsDown()
    {
        var layout = Layout(Engine(null,
            Ev("long", "2026-12-08", "2026-12-11"),   // Tue..Thu (end exclusive)
            Ev("thu", "2026-12-10")));
        var longBox = layout.Events.Single(e => e.Event.Id == "long");
        var thu = layout.Events.Single(e => e.Event.Id == "thu");
        Assert.Equal(3, longBox.Span);
        Assert.Equal(3 * 100 - 5, longBox.Bounds.Width);
        Assert.Equal(longBox.Bounds.Bottom + 1, thu.Bounds.Y);
    }

    [Fact]
    public void EventsCrossingWeeksAreSplitAndClipped()
    {
        var layout = Layout(Engine(null, Ev("x", "2026-12-11", "2026-12-15")));  // Fri..Mon
        var parts = layout.Events.Where(e => e.Event.Id == "x").OrderBy(e => e.Row).ToArray();
        Assert.Equal(2, parts.Length);
        Assert.Equal((2, false, true), (parts[0].Span, parts[0].StartClipped, parts[0].EndClipped));
        Assert.Equal((2, true, false), (parts[1].Span, parts[1].StartClipped, parts[1].EndClipped));
        Assert.Equal(0, parts[1].Column);
    }

    [Fact]
    public void RowsGrowWithEventsAndFillTheViewport()
    {
        var events = Enumerable.Range(0, 6).Select(i => Ev("e" + i, "2026-12-10")).ToArray();
        var layout = Layout(Engine(null, events), viewport: 100);
        var row = layout.Cells.Single(c => c.Date == D("2026-12-10")).Row;
        // 20 + 6 * 10 + 5 * 1 = 85, plus the gap
        Assert.Equal(90, layout.RowHeights[row]);
        Assert.Equal(50, layout.RowHeights[0]);
        Assert.True(layout.BodyHeight > 100);

        var tall = Layout(Engine(), viewport: 500);
        Assert.All(tall.RowHeights, h => Assert.Equal(100, h));
    }

    [Fact]
    public void DayMaxEventsHidesWhatDoesNotFitAndCountsIt()
    {
        var events = Enumerable.Range(0, 6).Select(i => Ev("e" + i, "2026-12-10")).ToArray();
        // 5 rows in 300: 60 each; room above the foot is 45: 20 + 10 + 1 + 10 = 41 fits two events
        var layout = Layout(Engine(o => o.DayMaxEvents = true, events), viewport: 300);
        Assert.True(layout.IsUniform);
        Assert.All(layout.RowHeights, h => Assert.Equal(60, h));
        Assert.Equal(2, layout.Events.Count(e => !e.IsHidden));
        var cell = layout.Cells.Single(c => c.Date == D("2026-12-10"));
        Assert.Equal(4, cell.HiddenCount);
        Assert.Equal("+4 more", cell.MoreLinkText);
        Assert.NotNull(cell.MoreLinkBounds);
        Assert.Null(layout.Cells.Single(c => c.Date == D("2026-12-11")).MoreLinkText);

        var popup = layout.GetPopupEvents(cell);
        Assert.Equal(6, popup.Count);
        Assert.Equal("December 10, 2026", layout.GetPopupTitle(cell));
    }

    [Fact]
    public void PopupCutsMultiDayEventsToTheDay()
    {
        var layout = Layout(Engine(o => o.DayMaxEvents = true, Ev("long", "2026-12-08", "2026-12-11")));
        var cell = layout.Cells.Single(c => c.Date == D("2026-12-09"));
        var e = Assert.Single(layout.GetPopupEvents(cell));
        Assert.Equal((D("2026-12-09"), D("2026-12-10")), (e.Start, e.End));
        Assert.True(e.StartClipped && e.EndClipped);
    }

    [Fact]
    public void BackgroundEventsCoverWholeCellsAndAreNotStacked()
    {
        var bg = Ev("bg", "2026-12-14", "2026-12-16");
        bg.Display = EventDisplay.Background;
        var layout = Layout(Engine(null, bg, Ev("a", "2026-12-14")));
        var box = Assert.Single(layout.BackgroundEvents);
        Assert.Equal(2, box.Span);
        Assert.Equal(layout.RowHeights[box.Row], box.Bounds.Height);
        Assert.Equal(layout.RowTops[box.Row] + 20, layout.Events.Single().Bounds.Y);
    }

    [Fact]
    public void ColorsFollowTheOptionPriority()
    {
        var own = Ev("own", "2026-12-10");
        own.Color = "red";
        var layout = Layout(Engine(o => { o.EventColor = "blue"; o.EventTextColor = "white"; }, own, Ev("other", "2026-12-11")));
        Assert.Equal("red", layout.Events.Single(e => e.Event.Id == "own").BackgroundColor);
        Assert.Equal("blue", layout.Events.Single(e => e.Event.Id == "other").BackgroundColor);
        Assert.Equal("white", layout.Events.Single(e => e.Event.Id == "other").TextColor);
    }

    [Fact]
    public void DaysOutsideValidRangeAreDisabledAndGetNoEvents()
    {
        var layout = Layout(Engine(o => o.ValidRange = new ValidRange(D("2026-12-05"), null),
            Ev("x", "2026-12-03", "2026-12-08")));
        Assert.True(layout.Cells.Single(c => c.Date == D("2026-12-04")).IsDisabled);
        // Dec 3 .. 7 crosses a week: the first part starts at the first valid day
        var parts = layout.Events.OrderBy(e => e.Row).ToArray();
        Assert.Equal(2, parts.Length);
        Assert.Equal((D("2026-12-05"), 1), (parts[0].Start, parts[0].Span));
        Assert.True(parts[0].StartClipped);
        Assert.Equal(D("2026-12-06"), parts[1].Start);
    }

    [Fact]
    public void HitTesting()
    {
        var layout = Layout(Engine(null, Ev("a", "2026-12-10")));
        var a = layout.Events.Single();
        Assert.Same(a, layout.EventAt(a.Bounds.X + 1, a.Bounds.Y + 1));
        Assert.Equal(D("2026-12-10"), layout.CellAt(a.Bounds.X + 1, a.Bounds.Y + 1)!.Date);
        Assert.Null(layout.EventAt(1, 1));
    }

    [Fact]
    public void WeekAndDayGridViews()
    {
        var week = Layout(Engine(o => o.View = BuiltInViews.DayGridWeek));
        Assert.Equal((7, 1), (week.Columns, week.Rows));
        Assert.Equal("Sun, 12/6", week.HeaderCells[0].Text);
        Assert.DoesNotContain(week.Cells, c => c.IsOtherMonth);
        var day = Layout(Engine(o => o.View = BuiltInViews.DayGridDay));
        Assert.Equal((1, 1), (day.Columns, day.Rows));
        Assert.Equal("Thursday", day.HeaderCells[0].Text);
    }
}
