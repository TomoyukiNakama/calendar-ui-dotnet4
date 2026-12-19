using System;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>Option layers (storage/options.js): user view > user global > built-in view default > default.</summary>
public class OptionResolutionTests
{
    private static CalendarEngine Engine(CalendarOptions options) => new(options, Clock());

    [Fact]
    public void BuiltInViewDefaultsOverrideGlobalDefaults()
    {
        var engine = Engine(new CalendarOptions { View = BuiltInViews.DayGridMonth });
        Assert.False(engine.GetOption(CalendarOptionKeys.DisplayEventEnd));
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridWeek);
        Assert.True(engine.GetOption(CalendarOptionKeys.DisplayEventEnd));
    }

    [Fact]
    public void UserGlobalOverridesBuiltInViewDefault()
    {
        var engine = Engine(new CalendarOptions { View = BuiltInViews.DayGridMonth, DisplayEventEnd = true });
        Assert.True(engine.GetOption(CalendarOptionKeys.DisplayEventEnd));
    }

    [Fact]
    public void UserViewOptionsOverrideGlobal()
    {
        var options = new CalendarOptions { View = BuiltInViews.TimeGridWeek, FirstDay = DayOfWeek.Monday };
        options.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.FirstDay, DayOfWeek.Wednesday);
        var engine = Engine(options);
        Assert.Equal(DayOfWeek.Wednesday, engine.GetOption(CalendarOptionKeys.FirstDay));
        Assert.Equal(DayOfWeek.Wednesday, engine.ActiveRange.Start.DayOfWeek);

        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.DayGridMonth);
        Assert.Equal(DayOfWeek.Monday, engine.GetOption(CalendarOptionKeys.FirstDay));
        Assert.Equal(DayOfWeek.Monday, engine.ActiveRange.Start.DayOfWeek);
    }

    [Fact]
    public void SetOptionAppliesToAllViewsAndResetRestoresViewDefaults()
    {
        var options = new CalendarOptions { View = BuiltInViews.DayGridMonth };
        options.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.DisplayEventEnd, true);
        var engine = Engine(options);
        Assert.True(engine.GetOption(CalendarOptionKeys.DisplayEventEnd));

        engine.SetOption(CalendarOptionKeys.DisplayEventEnd, false);
        Assert.False(options.Views[BuiltInViews.DayGridMonth].IsSet(CalendarOptionKeys.DisplayEventEnd));
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridWeek);
        Assert.False(engine.GetOption(CalendarOptionKeys.DisplayEventEnd));

        engine.ResetOption(CalendarOptionKeys.DisplayEventEnd);
        Assert.True(engine.GetOption(CalendarOptionKeys.DisplayEventEnd));   // timeGrid default
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.DayGridMonth);
        Assert.False(engine.GetOption(CalendarOptionKeys.DisplayEventEnd));  // dayGrid default
    }

    [Fact]
    public void CustomViewInheritsFromItsType()
    {
        var options = new CalendarOptions { View = "fourDays" };
        options.Views["fourDays"].Type = BuiltInViews.TimeGridDay;
        options.Views["fourDays"].Duration = CalendarDuration.FromDays(4);
        var engine = Engine(options);
        Assert.Equal(ViewFamily.TimeGrid, engine.ViewDefinition.Family);
        Assert.Equal("fourDays", engine.View.Type);
        Assert.Equal(new DateRange(D("2026-12-10"), D("2026-12-14")), engine.ActiveRange);
        engine.Next();
        Assert.Equal(D("2026-12-14"), engine.Date);
    }

    [Fact]
    public void UnknownViewThrows()
    {
        var engine = Engine(new CalendarOptions());
        Assert.Throws<InvalidOperationException>(() => engine.SetOption(CalendarOptionKeys.View, "nope"));
    }

    [Fact]
    public void ResetDateGoesToToday()
    {
        var engine = Engine(new CalendarOptions { Date = D("2027-05-01") });
        engine.ResetOption(CalendarOptionKeys.Date);
        Assert.Equal(D("2026-12-10"), engine.Date);
    }

    [Fact]
    public void ValuesAreNormalizedWhenSet()
    {
        var options = new CalendarOptions
        {
            Date = D("2027-05-01T13:45"),
            ValidRange = new ValidRange(D("2027-01-01T08:00"), null),
        };
        Assert.Equal(D("2027-05-01"), options.Date);
        Assert.Equal(D("2027-01-01"), options.ValidRange.Start);
        Assert.True(options.ValidRange.IsOutside(D("2026-12-31")));
        Assert.False(options.ValidRange.IsOutside(D("2030-01-01")));
    }

    [Fact]
    public void SlotDurationMustGoForward()
    {
        var options = new CalendarOptions { SlotDuration = CalendarDuration.FromSeconds(-900) };
        Assert.Equal(CalendarDuration.FromSeconds(1800), options.SlotDuration);
        options.SlotDuration = CalendarDuration.Zero;
        Assert.Equal(CalendarDuration.FromSeconds(1800), options.SlotDuration);
        options.SlotDuration = CalendarDuration.FromDays(1);   // a slot of a day (timelineMonth)
        Assert.Equal(CalendarDuration.FromDays(1), options.SlotDuration);
        options.SlotDuration = CalendarDuration.FromSeconds(900);
        Assert.Equal(CalendarDuration.FromSeconds(900), options.SlotDuration);
    }
}
