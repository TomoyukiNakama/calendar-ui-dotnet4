using System;
using System.Windows.Markup;
using Xunit;

namespace CalendarUI.Wpf.Tests
{
    /// <summary>Options written as XAML attributes, as the WPF designer and XAML loader read them (docs/spec/10-wpf.md).</summary>
    public class XamlTests
    {
        [Fact]
        public void Options_written_in_xaml_reach_the_engine() => Wpf.Run(() =>
        {
            const string xaml = @"
<cal:EventCalendar xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                   xmlns:cal='urn:calendarui-wpf'
                   View='timeGridWeek' FirstDay='Monday'
                   HeaderToolbar='title | dayGridMonth,timeGridWeek | today prev,next'
                   CalendarTheme='Dark' Culture='ja-JP'
                   SlotDuration='00:15:00' SlotMinTime='08:00:00' SlotMaxTime='20:00:00' SlotHeight='30'
                   AllDaySlot='False' NowIndicator='True' Editable='True' Selectable='True'
                   EventColor='#FF0000' NoEventsContent='No events' />";
            var calendar = (EventCalendar)XamlReader.Parse(xaml);
            var engine = calendar.Engine;

            Assert.Equal("timeGridWeek", engine.Options.View);
            Assert.Equal(DayOfWeek.Monday, engine.GetOption(CalendarOptionKeys.FirstDay));
            Assert.Equal(new HeaderToolbar("title", "dayGridMonth,timeGridWeek", "today prev,next"), engine.GetOption(CalendarOptionKeys.HeaderToolbar));
            Assert.Same(CalendarTheme.Dark, calendar.CalendarTheme);
            Assert.Equal("ja-JP", engine.GetOption(CalendarOptionKeys.Culture)?.Name);
            Assert.Equal(CalendarDuration.FromSeconds(15 * 60), engine.GetOption(CalendarOptionKeys.SlotDuration));
            Assert.Equal(CalendarDuration.FromSeconds(8 * 3600), engine.GetOption(CalendarOptionKeys.SlotMinTime));
            Assert.Equal(CalendarDuration.FromSeconds(20 * 3600), engine.GetOption(CalendarOptionKeys.SlotMaxTime));
            Assert.Equal(30, engine.GetOption(CalendarOptionKeys.SlotHeight));
            Assert.False(engine.GetOption(CalendarOptionKeys.AllDaySlot));
            Assert.True(engine.GetOption(CalendarOptionKeys.NowIndicator));
            Assert.True(engine.GetOption(CalendarOptionKeys.Editable));
            Assert.True(engine.GetOption(CalendarOptionKeys.Selectable));
            Assert.Equal("#FF0000", engine.GetOption(CalendarOptionKeys.EventColor));
            Assert.Equal("No events", engine.GetOption(CalendarOptionKeys.NoEventsContent));
        });

        [Fact]
        public void Option_properties_default_to_the_option_defaults() => Wpf.Run(() =>
        {
            var calendar = new EventCalendar();
            Assert.Equal("dayGridMonth", calendar.View);
            Assert.Equal(HeaderToolbar.Default, calendar.HeaderToolbar);
            Assert.Same(CalendarTheme.Light, calendar.CalendarTheme);
            Assert.True(calendar.AllDaySlot);
            Assert.Equal(TimeSpan.FromMinutes(30), calendar.SlotDuration);
            Assert.Equal(TimeSpan.FromHours(24), calendar.SlotMaxTime);
            Assert.Equal(TimeSpan.FromHours(6), calendar.ScrollTime);
            Assert.Equal(24, calendar.SlotHeight);
            Assert.True(calendar.UnselectAuto);
            Assert.Null(calendar.EventColor);

            calendar.EventTextColor = "black";
            calendar.EventTextColor = "";
            Assert.Null(calendar.Engine.GetOption(CalendarOptionKeys.EventTextColor));
        });
    }
}
