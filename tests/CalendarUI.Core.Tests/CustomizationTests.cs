using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>customButtons, icons and eventContent (P6).</summary>
public class CustomizationTests
{
    private static CalendarEngine Engine(System.Action<CalendarOptions> configure)
    {
        var options = new CalendarOptions
        {
            Culture = CultureInfo.GetCultureInfo("en-US"),
            Events = new[]
            {
                new EventInput { Id = "a", Title = "A", Start = D("2026-12-10T09:00"), End = D("2026-12-10T10:00") },
            },
        };
        configure(options);
        var engine = new CalendarEngine(options, Clock());
        engine.Initialize();
        return engine;
    }

    private static IEnumerable<ToolbarItem> Items(CalendarEngine e) =>
        e.Toolbar.Start.Concat(e.Toolbar.Center).Concat(e.Toolbar.End).SelectMany(g => g.Items);

    [Fact]
    public void CustomButtonsAreToolbarItems()
    {
        var clicks = 0;
        var engine = Engine(o =>
        {
            o.HeaderToolbar = new HeaderToolbar("prev,next myButton", "title", "dayGridMonth,unknown");
            o.CustomButtons = new Dictionary<string, CustomButton> { ["myButton"] = new("Add", () => clicks++, Active: true) };
        });
        var item = Items(engine).Single(i => i.Name == "myButton");
        Assert.Equal((ToolbarItemKind.Custom, "Add", true, true), (item.Kind, item.Text, item.IsActive, item.IsEnabled));
        Assert.DoesNotContain(Items(engine), i => i.Name == "unknown");
        engine.InvokeToolbarItem(item);
        Assert.Equal(1, clicks);
    }

    [Fact]
    public void IconsReplaceTheArrows()
    {
        var engine = Engine(o =>
        {
            o.HeaderToolbar = new HeaderToolbar("prev,next", "", "");
            o.Icons = new Dictionary<string, string> { ["prev"] = "<" };
        });
        Assert.Equal(new[] { "<", "›" }, Items(engine).Select(i => i.Text));
    }

    [Fact]
    public void EventContentReplacesTimeAndTitle()
    {
        var engine = Engine(o =>
        {
            o.View = BuiltInViews.TimeGridWeek;
            o.EventContent = info => info.Event.Id == "a" ? $"[{info.TimeText}] {info.Event.Title} ({info.View.Type})" : null;
        });
        var box = TimeGridLayout.Build(engine, 771, new TimeGridMetrics(), _ => 50).Events.Single();
        Assert.Equal(("", "[9:00 – 10:00 AM] A (timeGridWeek)"), (box.TimeText, box.Title));

        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.DayGridMonth);
        var bar = DayGridLayout.Build(engine, 700, 500, new DayGridMetrics()).Events.Single();
        Assert.Equal("[9:00 AM] A (dayGridMonth)", bar.Title);

        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.ListWeek);
        var row = ListLayout.Build(engine, 700, new ListMetrics()).Events.Single();
        Assert.Equal(("", "[9:00 – 10:00 AM] A (listWeek)"), (row.TimeText, row.Title));

        engine.SetOption(CalendarOptionKeys.EventContent, null);
        Assert.Equal("A", ListLayout.Build(engine, 700, new ListMetrics()).Events.Single().Title);
    }

    [Fact]
    public void ReadmeSnippetsCompile()
    {
        var engine = Engine(_ => { });
        engine.SetOption(CalendarOptionKeys.SlotMinTime, System.TimeSpan.FromHours(8));
        engine.SetOption(CalendarOptionKeys.NowIndicator, true);
        engine.SetOptions(o =>
        {
            o.Editable = true;
            o.Selectable = true;
            o.SnapDuration = System.TimeSpan.FromMinutes(15);
        });
        Assert.Equal(8 * 3600, engine.GetOption(CalendarOptionKeys.SlotMinTime).Seconds);
        Assert.Equal(900, engine.Interaction.SnapDuration.Seconds);
    }
}
