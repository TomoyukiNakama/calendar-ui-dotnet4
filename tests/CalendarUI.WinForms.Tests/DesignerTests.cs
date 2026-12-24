using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CalendarUI.WinForms.Design;
using Xunit;

namespace CalendarUI.WinForms.Tests
{
    /// <summary>The control on a real Windows Forms design surface (docs/spec/09-designer.md §2).</summary>
    public class DesignerTests
    {
        private static void Sta(Action action)
        {
            Exception? error = null;
            var thread = new Thread(() =>
            {
                try { action(); }
                catch (Exception ex) { error = ex; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (error != null) throw new Exception("Failed on the STA thread", error);
        }

        private sealed class Surface : IDisposable
        {
            public Surface()
            {
                Design = new DesignSurface();
                Design.BeginLoad(typeof(UserControl));
                Host = (IDesignerHost)Design.GetService(typeof(IDesignerHost))!;
                Calendar = (EventCalendarControl)Host.CreateComponent(typeof(EventCalendarControl), "calendar1");
                Calendar.Size = new Size(900, 600);
                Calendar.Culture = CultureInfo.GetCultureInfo("en-US");
                ((Control)Host.RootComponent).Controls.Add(Calendar);
                var changes = (IComponentChangeService)Design.GetService(typeof(IComponentChangeService))!;
                changes.ComponentChanged += (_, e) =>
                {
                    if (e.Component == Calendar && e.Member != null) Changed.Add(e.Member.Name);
                };
            }

            public DesignSurface Design { get; }
            public IDesignerHost Host { get; }
            public EventCalendarControl Calendar { get; }
            public List<string> Changed { get; } = new();

            public EventCalendarControlDesigner Designer => (EventCalendarControlDesigner)Host.GetDesigner(Calendar)!;

            public void Dispose() => Design.Dispose();
        }

        private static Point? FindToolbarItem(EventCalendarControl calendar, string name)
        {
            calendar.PerformCalendarLayout();
            for (var y = 0; y < 60; y += 2)
                for (var x = 0; x < calendar.Width; x += 2)
                    if (calendar.ToolbarItemAt(new Point(x, y))?.Name == name) return new Point(x, y);
            return null;
        }

        private static bool HitTest(ControlDesigner designer, Point screen) =>
            (bool)typeof(ControlDesigner).GetMethod("GetHitTest", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(designer, new object[] { screen })!;

        [Fact]
        public void The_designer_lets_toolbar_buttons_work_and_saves_a_view_change() => Sta(() =>
        {
            using var s = new Surface();
            var calendar = s.Calendar;
            Assert.IsType<EventCalendarControlDesigner>(s.Designer);
            calendar.HeaderToolbar = new HeaderToolbar("title", "", "dayGridMonth,timeGridWeek prev,next");

            var button = FindToolbarItem(calendar, "timeGridWeek");
            Assert.NotNull(button);
            Assert.True(HitTest(s.Designer, calendar.PointToScreen(button!.Value)));
            Assert.False(HitTest(s.Designer, calendar.PointToScreen(new Point(450, 400))));   // the body: select / move the control

            s.Changed.Clear();
            Assert.True(calendar.ClickToolbarItem("timeGridWeek"));
            Assert.Equal("timeGridWeek", calendar.View);
            Assert.Contains("View", s.Changed);             // the designer saves it

            s.Changed.Clear();
            var start = calendar.Engine.CurrentRange.Start;
            Assert.True(calendar.ClickToolbarItem("next"));
            Assert.True(calendar.Engine.CurrentRange.Start > start);
            Assert.Empty(s.Changed);                         // navigation is a preview only
        });

        [Fact]
        public void Verbs_and_smart_tag_navigate_and_set_options() => Sta(() =>
        {
            using var s = new Surface();
            var calendar = s.Calendar;
            Assert.Equal(new[] { "Previous", "Next", "Today" }, s.Designer.Verbs.Cast<DesignerVerb>().Select(v => v.Text));

            var start = calendar.Engine.CurrentRange.Start;
            s.Designer.Verbs.Cast<DesignerVerb>().Single(v => v.Text == "Next").Invoke();
            Assert.True(calendar.Engine.CurrentRange.Start > start);
            s.Designer.Verbs.Cast<DesignerVerb>().Single(v => v.Text == "Today").Invoke();
            Assert.Equal(start, calendar.Engine.CurrentRange.Start);

            var list = s.Designer.ActionLists.OfType<EventCalendarActionList>().Single();
            var items = list.GetSortedActionItems().OfType<DesignerActionPropertyItem>().Select(i => i.MemberName).ToArray();
            Assert.Equal(new[] { "View", "FirstDay", "CalendarTheme", "Editable", "Selectable" }, items);

            s.Changed.Clear();
            list.View = "listWeek";
            list.CalendarTheme = CalendarTheme.Dark;
            list.Editable = true;
            Assert.Equal("listWeek", calendar.View);
            Assert.Equal(CalendarTheme.Dark, calendar.CalendarTheme);
            Assert.True(calendar.Editable);
            Assert.Equal(new[] { "View", "CalendarTheme", "Editable" }, s.Changed);
        });

        [Fact]
        public void Designer_properties_are_not_written_when_default_and_round_trip_through_code_serialization() => Sta(() =>
        {
            using var s = new Surface();
            var calendar = s.Calendar;
            calendar.Culture = null;
            var calendarProperties = TypeDescriptor.GetProperties(calendar).Cast<PropertyDescriptor>()
                .Where(p => p.Category.StartsWith("Calendar", StringComparison.Ordinal)).ToArray();
            Assert.True(calendarProperties.Length >= 25);
            Assert.All(calendarProperties, p => Assert.False(p.ShouldSerializeValue(calendar), p.Name + " is written by default"));

            calendar.View = "timeGridWeek";
            calendar.FirstDay = DayOfWeek.Monday;
            calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
            calendar.HeaderToolbar = HeaderToolbar.Parse("title | dayGridMonth,timeGridWeek | today prev,next");
            calendar.CalendarTheme = CalendarTheme.Dark;
            calendar.SlotDuration = TimeSpan.FromMinutes(15);
            calendar.SlotMinTime = TimeSpan.FromHours(8);
            calendar.SlotMaxTime = TimeSpan.FromHours(20);
            calendar.SlotHeight = 30;
            calendar.EventColor = Color.Red;
            calendar.Editable = true;
            calendar.NoEventsContent = "No events";

            var serializer = new CodeDomComponentSerializationService(s.Design);
            var store = serializer.CreateStore();
            serializer.Serialize(store, calendar);
            store.Close();
            var copy = serializer.Deserialize(store).OfType<EventCalendarControl>().Single();

            Assert.NotSame(calendar, copy);
            Assert.Equal("timeGridWeek", copy.View);
            Assert.Equal(DayOfWeek.Monday, copy.FirstDay);
            Assert.Equal("ja-JP", copy.Culture?.Name);
            Assert.Equal(calendar.HeaderToolbar, copy.HeaderToolbar);
            Assert.Equal(CalendarTheme.Dark, copy.CalendarTheme);
            Assert.Equal(TimeSpan.FromMinutes(15), copy.SlotDuration);
            Assert.Equal(TimeSpan.FromHours(8), copy.SlotMinTime);
            Assert.Equal(TimeSpan.FromHours(20), copy.SlotMaxTime);
            Assert.Equal(30, copy.SlotHeight);
            Assert.Equal(Color.Red.ToArgb(), copy.EventColor.ToArgb());
            Assert.Equal("#FF0000", copy.Engine.GetOption(CalendarOptionKeys.EventColor));
            Assert.True(copy.Editable);
            Assert.Equal("No events", copy.NoEventsContent);
        });

        [Fact]
        public void Property_grid_converters_offer_views_and_themes_and_edit_the_toolbar()
        {
            var calendar = new EventCalendarControl();
            var properties = TypeDescriptor.GetProperties(calendar);

            var views = properties["View"]!.Converter.GetStandardValues()!.Cast<string>().ToArray();
            Assert.Contains("timeGridWeek", views);
            Assert.Contains("listMonth", views);

            var theme = properties["CalendarTheme"]!.Converter;
            Assert.Equal(new[] { "Light", "Dark" }, theme.GetStandardValues()!.Cast<CalendarTheme>().Select(t => theme.ConvertToString(t)));
            Assert.Equal("Custom", theme.ConvertToString(CalendarTheme.Light with { Background = "#000000" }));

            var toolbar = properties["HeaderToolbar"]!;
            Assert.Equal("title | | today prev,next", toolbar.Converter.ConvertToString(calendar.HeaderToolbar));
            var parts = toolbar.Converter.GetProperties(calendar.HeaderToolbar)!.Cast<PropertyDescriptor>().Select(p => p.Name);
            Assert.Equal(new[] { "Start", "Center", "End" }, parts);
            var edited = (HeaderToolbar)toolbar.Converter.CreateInstance(new Dictionary<string, object>
            {
                ["Start"] = "prev,next today", ["Center"] = "title", ["End"] = "dayGridMonth,listWeek",
            })!;
            toolbar.SetValue(calendar, edited);
            Assert.Equal("prev,next today | title | dayGridMonth,listWeek", toolbar.Converter.ConvertToString(calendar.HeaderToolbar));
            Assert.True(toolbar.ShouldSerializeValue(calendar));
            toolbar.ResetValue(calendar);
            Assert.Equal(HeaderToolbar.Default, calendar.HeaderToolbar);
        }
    }
}
