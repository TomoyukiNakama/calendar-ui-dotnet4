using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>Ranges, view dates and navigation (storage/derived.js, Calendar.svelte next/prev/gotoDate).</summary>
public class EngineRangeTests
{
    private static CalendarEngine Engine(Action<CalendarOptions>? configure = null)
    {
        var options = new CalendarOptions();
        configure?.Invoke(options);
        return new CalendarEngine(options, Clock());
    }

    [Fact]
    public void DateDefaultsToToday()
    {
        var engine = Engine();
        Assert.Equal(D("2026-12-10"), engine.Date);
        Assert.Equal(D("2026-12-10"), engine.Options.Date);
    }

    [Fact]
    public void MonthViewShowsWholeWeeks()
    {
        var engine = Engine(o => o.View = BuiltInViews.DayGridMonth);
        Assert.Equal(new DateRange(D("2026-12-01"), D("2027-01-01")), engine.CurrentRange);
        // 2026-12-01 is Tuesday, 2027-01-01 is Friday
        Assert.Equal(new DateRange(D("2026-11-29"), D("2027-01-03")), engine.ActiveRange);
        Assert.Equal(35, engine.ViewDates.Count);
        Assert.Equal(D("2026-11-29"), engine.ViewDates[0]);
    }

    [Fact]
    public void MonthViewRespectsFirstDay()
    {
        var engine = Engine(o => { o.View = BuiltInViews.DayGridMonth; o.FirstDay = DayOfWeek.Monday; });
        Assert.Equal(new DateRange(D("2026-11-30"), D("2027-01-04")), engine.ActiveRange);
    }

    [Fact]
    public void WeekViewStartsOnFirstDay()
    {
        var engine = Engine(o => { o.View = BuiltInViews.TimeGridWeek; o.FirstDay = DayOfWeek.Monday; });
        Assert.Equal(new DateRange(D("2026-12-07"), D("2026-12-14")), engine.ActiveRange);
        Assert.Equal(7, engine.ViewDates.Count);
    }

    [Fact]
    public void DayAndYearViews()
    {
        var day = Engine(o => o.View = BuiltInViews.TimeGridDay);
        Assert.Equal(new DateRange(D("2026-12-10"), D("2026-12-11")), day.ActiveRange);
        var year = Engine(o => o.View = BuiltInViews.ListYear);
        Assert.Equal(new DateRange(D("2026-01-01"), D("2027-01-01")), year.ActiveRange);
    }

    [Fact]
    public void ViewObjectDescribesTheRanges()
    {
        var engine = Engine(o => o.View = BuiltInViews.DayGridMonth);
        Assert.Equal("dayGridMonth", engine.View.Type);
        Assert.Equal(D("2026-12-01"), engine.View.CurrentStart);
        Assert.Equal(D("2027-01-03"), engine.View.ActiveEnd);
    }

    [Fact]
    public void HiddenDaysAreLeftOutOfViewDates()
    {
        var engine = Engine(o =>
        {
            o.View = BuiltInViews.TimeGridWeek;
            o.HiddenDays = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday, DayOfWeek.Sunday };
        });
        Assert.Equal(2, engine.GetOption(CalendarOptionKeys.HiddenDays).Count);
        Assert.Equal(5, engine.ViewDates.Count);
        Assert.DoesNotContain(engine.ViewDates, d => d.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday);
    }

    [Fact]
    public void DateMovesToNextVisibleDayWhenWholeRangeIsHidden()
    {
        var engine = Engine(o =>
        {
            o.View = BuiltInViews.TimeGridDay;
            o.Date = D("2026-12-12");  // Saturday
            o.HiddenDays = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday };
        });
        Assert.Equal(D("2026-12-14"), engine.Date);
        Assert.Single(engine.ViewDates);
    }

    [Fact]
    public void NextAndPrevMoveByDuration()
    {
        var engine = Engine(o => o.View = BuiltInViews.DayGridMonth);
        engine.Next();
        Assert.Equal(D("2027-01-10"), engine.Date);
        Assert.Equal(D("2027-01-01"), engine.CurrentRange.Start);
        engine.Prev();
        engine.Prev();
        Assert.Equal(D("2026-11-10"), engine.Date);
    }

    [Fact]
    public void NextUsesDateIncrementWhenSet()
    {
        var engine = Engine(o => { o.View = BuiltInViews.TimeGridWeek; o.DateIncrement = CalendarDuration.FromDays(1); });
        engine.Next();
        Assert.Equal(D("2026-12-11"), engine.Date);
    }

    [Fact]
    public void NextSkipsHiddenDays()
    {
        var engine = Engine(o =>
        {
            o.View = BuiltInViews.TimeGridDay;
            o.Date = D("2026-12-11");  // Friday
            o.HiddenDays = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday };
        });
        engine.Next();
        Assert.Equal(D("2026-12-14"), engine.Date);
    }

    [Fact]
    public void GotoDateSetsMidnightAndGotoTodayReturns()
    {
        var engine = Engine();
        engine.GotoDate(D("2027-03-05T15:00"));
        Assert.Equal(D("2027-03-05"), engine.Date);
        engine.GotoToday();
        Assert.Equal(D("2026-12-10"), engine.Date);
    }

    [Fact]
    public void DatesSetIsRaisedOnInitializeAndWhenTheRangeChanges()
    {
        var engine = Engine(o => o.View = BuiltInViews.DayGridMonth);
        var ranges = new List<DateRange>();
        engine.DatesSet += (_, e) => ranges.Add(new DateRange(e.Start, e.End));

        engine.GotoDate(D("2026-12-20"));  // before Initialize: silent
        Assert.Empty(ranges);

        engine.Initialize();
        Assert.Single(ranges);
        Assert.Equal(new DateRange(D("2026-11-29"), D("2027-01-03")), ranges[0]);

        engine.GotoDate(D("2026-12-05"));  // same month: same range, no event
        Assert.Single(ranges);

        engine.Next();
        Assert.Equal(2, ranges.Count);
        Assert.Equal(D("2026-12-27"), ranges[1].Start);
    }

    [Fact]
    public void StateChangedIsRaisedOncePerBatch()
    {
        var engine = Engine();
        var count = 0;
        engine.StateChanged += (_, _) => count++;
        engine.SetOptions(o => { o.View = BuiltInViews.TimeGridWeek; o.FirstDay = DayOfWeek.Monday; o.Date = D("2027-01-01"); });
        Assert.Equal(1, count);
        Assert.Equal(D("2026-12-28"), engine.ActiveRange.Start);
    }
}
