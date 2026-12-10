using System;
using Avalonia.Controls;
using Xunit;

namespace CalendarUI.Avalonia.Tests
{
    /// <summary>Options set in compiled XAML and as styled properties (docs/spec/09-designer.md §3).</summary>
    public class DesignerTests
    {
        [Fact]
        public void Options_written_in_xaml_reach_the_engine() => Headless.Run(() =>
        {
            var view = new DesignerXamlView();
            var calendar = view.FindControl<EventCalendar>("Calendar")!;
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
        public void Option_properties_default_to_the_option_defaults_and_clear_with_empty_text() => Headless.Run(() =>
        {
            var calendar = new EventCalendar();
            Assert.True(calendar.AllDaySlot);
            Assert.Equal(TimeSpan.FromMinutes(30), calendar.SlotDuration);
            Assert.Equal(TimeSpan.FromHours(24), calendar.SlotMaxTime);
            Assert.Equal(TimeSpan.FromHours(6), calendar.ScrollTime);
            Assert.Equal(24, calendar.SlotHeight);
            Assert.True(calendar.UnselectAuto);
            Assert.True(calendar.DragScroll);
            Assert.Null(calendar.EventColor);

            calendar.ScrollTime = TimeSpan.FromHours(9);
            calendar.EventTextColor = "black";
            calendar.Pointer = true;
            Assert.Equal(CalendarDuration.FromSeconds(9 * 3600), calendar.Engine.GetOption(CalendarOptionKeys.ScrollTime));
            Assert.Equal("black", calendar.Engine.GetOption(CalendarOptionKeys.EventTextColor));
            Assert.True(calendar.Engine.GetOption(CalendarOptionKeys.Pointer));

            calendar.EventTextColor = "";
            Assert.Null(calendar.Engine.GetOption(CalendarOptionKeys.EventTextColor));
        });
    }
}
