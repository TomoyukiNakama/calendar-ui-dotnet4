using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>Toolbar.svelte / Buttons.svelte: items, texts, disabled and active states, actions.</summary>
public class ToolbarTests
{
    private static CalendarEngine Engine(Action<CalendarOptions>? configure = null)
    {
        var options = new CalendarOptions { Culture = CultureInfo.GetCultureInfo("en-US") };
        configure?.Invoke(options);
        return new CalendarEngine(options, Clock());
    }

    private static ToolbarItem Item(CalendarEngine e, string name) =>
        e.Toolbar.Sections.SelectMany(s => s).SelectMany(g => g.Items).Single(i => i.Name == name);

    [Fact]
    public void DefaultToolbar()
    {
        var engine = Engine();
        Assert.Equal("title", Assert.Single(Assert.Single(engine.Toolbar.Start).Items).Name);
        Assert.Empty(engine.Toolbar.Center);
        Assert.Equal(2, engine.Toolbar.End.Count);
        Assert.Equal(new[] { "prev", "next" }, engine.Toolbar.End[1].Items.Select(i => i.Name));
        Assert.Equal("December 2026", Item(engine, "title").Text);
        Assert.Equal("Previous month", Item(engine, "prev").ToolTip);
    }

    [Fact]
    public void TodayIsDisabledWhileTodayIsShown()
    {
        var engine = Engine();
        Assert.False(Item(engine, "today").IsEnabled);
        engine.Next();
        Assert.True(Item(engine, "today").IsEnabled);
        engine.InvokeToolbarItem(Item(engine, "today"));
        Assert.Equal(D("2026-12-10"), engine.Date);
    }

    [Fact]
    public void ViewButtonsAreActiveForTheCurrentView()
    {
        var engine = Engine(o => o.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,listDay unknown"));
        var group = Assert.Single(engine.Toolbar.End);
        Assert.Equal(new[] { "Month", "Week", "Day" }, group.Items.Select(i => i.Text));
        Assert.True(Item(engine, "dayGridMonth").IsActive);
        engine.InvokeToolbarItem(Item(engine, "timeGridWeek"));
        Assert.Equal("timeGridWeek", engine.View.Type);
        Assert.True(Item(engine, "timeGridWeek").IsActive);
        Assert.Equal("Dec 6 – 12, 2026", Item(engine, "title").Text);
        Assert.Equal("Next week", Item(engine, "next").ToolTip);
    }

    [Fact]
    public void ValidRangeDisablesNavigation()
    {
        // The November view ends on Dec 5 and the February view starts on Jan 31: both entirely outside
        var engine = Engine(o => o.ValidRange = new ValidRange(D("2026-12-06"), D("2027-01-30")));
        Assert.False(Item(engine, "prev").IsEnabled);
        Assert.True(Item(engine, "next").IsEnabled);
        engine.Next();
        Assert.True(Item(engine, "prev").IsEnabled);
        Assert.False(Item(engine, "next").IsEnabled);
        engine.InvokeToolbarItem(Item(engine, "next"));  // disabled: no-op
        Assert.Equal(D("2027-01-10"), engine.Date);
    }

    [Fact]
    public void ButtonTextOverridesAndJapanese()
    {
        var engine = Engine(o =>
        {
            o.Culture = CultureInfo.GetCultureInfo("ja-JP");
            o.HeaderToolbar = new HeaderToolbar("title", "", "today dayGridMonth,timeGridWeek");
            o.ButtonText = new Dictionary<string, string> { ["timeGridWeek"] = "1週間" };
        });
        Assert.Equal("今日", Item(engine, "today").Text);
        Assert.Equal("月", Item(engine, "dayGridMonth").Text);
        Assert.Equal("1週間", Item(engine, "timeGridWeek").Text);
        Assert.Equal("2026年12月", Item(engine, "title").Text);
        Assert.Equal("閉じる", engine.GetButtonText("close"));
    }

    [Fact]
    public void ViewTitles()
    {
        var engine = Engine(o => o.View = BuiltInViews.TimeGridDay);
        Assert.Equal("December 10, 2026", engine.View.Title);
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.ListYear);
        Assert.Equal("2026", engine.View.Title);
    }
}
