using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using CalendarUI.Avalonia.Views;
using Xunit;

namespace CalendarUI.Avalonia.Tests
{
    public class EventCalendarTests
    {
        private sealed class FixedClock : ICalendarClock
        {
            public DateTime Now => new DateTime(2026, 12, 10, 9, 30, 0);
        }

        private static (Window Window, EventCalendar Calendar) Show(Action<EventCalendar>? setup = null, double height = 700)
        {
            var calendar = new EventCalendar(new CalendarEngine(clock: new FixedClock()))
            {
                Culture = System.Globalization.CultureInfo.GetCultureInfo("en-US"),
            };
            setup?.Invoke(calendar);
            var window = new Window { Width = 900, Height = height, Content = calendar };
            window.Show();
            Dispatcher();
            return (window, calendar);
        }

        private static void Dispatcher() => global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        private static DayGridView View(EventCalendar calendar) =>
            calendar.GetVisualDescendants().OfType<DayGridView>().Single();

        private static Button ToolbarButton(EventCalendar calendar, string name) =>
            calendar.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "ec-" + name);

        private static EventInput[] BusyDay(int count) =>
            Enumerable.Range(0, count).Select(i => new EventInput
            {
                Id = "e" + i, Title = "Event " + i,
                Start = new DateTime(2026, 12, 16, 9 + i, 0, 0), End = new DateTime(2026, 12, 16, 9 + i, 30, 0),
            }).ToArray();

        [Fact]
        public void MonthViewIsLaidOutWithToolbar() => Headless.Run(() =>
        {
            var (window, calendar) = Show();
            var layout = View(calendar).Layout;
            Assert.NotNull(layout);
            Assert.Equal(35, layout!.Cells.Count);  // Nov 29 .. Jan 2: five weeks
            Assert.Equal(7, layout.HeaderCells.Count);
            var title = calendar.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Classes.Contains("ec-title"));
            Assert.Equal("December 2026", title.Text);
            Assert.False(ToolbarButton(calendar, "today").IsEnabled);
            window.Close();
        });

        [Fact]
        public void ToolbarButtonsNavigate() => Headless.Run(() =>
        {
            var (window, calendar) = Show();
            ToolbarButton(calendar, "next").RaiseEvent(new global::Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            Dispatcher();
            Assert.Equal(new DateTime(2027, 1, 10), calendar.Engine.Options.Date);
            var title = calendar.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Classes.Contains("ec-title"));
            Assert.Equal("January 2027", title.Text);
            Assert.True(ToolbarButton(calendar, "today").IsEnabled);
            window.Close();
        });

        [Fact]
        public void PropertiesAreForwardedToTheEngine() => Headless.Run(() =>
        {
            var (window, calendar) = Show(c =>
            {
                c.FirstDay = DayOfWeek.Monday;
                c.WeekNumbers = true;
                c.Culture = System.Globalization.CultureInfo.GetCultureInfo("ja-JP");
            });
            var layout = View(calendar).Layout!;
            Assert.Equal("月", layout.HeaderCells[0].Text);
            Assert.Equal("W49", layout.Cells[0].WeekNumberText);

            calendar.View = BuiltInViews.DayGridWeek;
            Dispatcher();
            Assert.Equal(7, View(calendar).Layout!.Cells.Count);
            window.Close();
        });

        [Fact]
        public void MoreLinkOpensPopup() => Headless.Run(() =>
        {
            var (window, calendar) = Show(c =>
            {
                c.DayMaxEvents = true;
                c.Events = BusyDay(8);
            });
            var view = View(calendar);
            var cell = view.Layout!.Cells.Single(c => c.Date == new DateTime(2026, 12, 16));
            Assert.True(cell.HiddenCount > 0);
            var link = cell.MoreLinkBounds!.Value;

            // Click the link: body coordinates -> window coordinates
            var body = view.GetVisualDescendants().OfType<ScrollViewer>().Single();
            var point = body.TranslatePoint(new Point(link.X + 2, link.Y + link.Height / 2), window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Dispatcher();

            Assert.Equal(new DateTime(2026, 12, 16), view.PopupDate);
            Assert.Equal(8, view.Layout.GetPopupEvents(cell).Count);

            window.KeyPress(Key.Escape, RawInputModifiers.None, PhysicalKey.Escape, null);
            Dispatcher();
            Assert.Null(view.PopupDate);
            window.Close();
        });

        [Fact]
        public void TallRowsScroll() => Headless.Run(() =>
        {
            var (window, calendar) = Show(c => c.Events = BusyDay(12), height: 400);
            var view = View(calendar);
            var scroll = view.GetVisualDescendants().OfType<ScrollViewer>().Single();
            Assert.True(view.Layout!.BodyHeight > scroll.Viewport.Height);
            Assert.True(scroll.Extent.Height > scroll.Viewport.Height);
            Assert.DoesNotContain(view.Layout.Events, e => e.IsHidden);
            window.Close();
        });

        [Fact]
        public void ObservableEventsAreFollowed() => Headless.Run(() =>
        {
            var events = new System.Collections.ObjectModel.ObservableCollection<EventInput>();
            var (window, calendar) = Show(c => c.Events = events);
            Assert.Empty(View(calendar).Layout!.Events);
            events.Add(new EventInput { Title = "New", Start = new DateTime(2026, 12, 11), AllDay = true });
            Dispatcher();
            Assert.Single(View(calendar).Layout!.Events);
            window.Close();
        });

        [Fact]
        public void TimeGridViewScrollsToScrollTime() => Headless.Run(() =>
        {
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.TimeGridWeek;
                c.Engine.SetOption(CalendarOptionKeys.NowIndicator, true);
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                    new EventInput { Id = "b", Title = "B", Start = new DateTime(2026, 12, 8), End = new DateTime(2026, 12, 10), AllDay = true },
                };
            });
            var view = calendar.GetVisualDescendants().OfType<TimeGridView>().Single();
            var layout = view.Layout!;
            Assert.Equal(7, layout.DayColumns.Count);
            Assert.Single(layout.Events);
            Assert.Single(layout.AllDayEvents);
            Assert.NotNull(layout.NowIndicator);
            Assert.Equal(layout.InitialScrollY, view.ScrollOffset, 3);

            // Back to the month view and again: the day grid comes back
            calendar.View = BuiltInViews.DayGridMonth;
            Dispatcher();
            Assert.Single(calendar.GetVisualDescendants().OfType<DayGridView>());
            window.Close();
        });

        [Fact]
        public void ListViewShowsDaysOrNoEvents() => Headless.Run(() =>
        {
            CalendarView? clicked = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.ListWeek;
                c.Engine.SetOption(CalendarOptionKeys.NoEventsClick, v => clicked = v);
                c.Events = BusyDay(0).Concat(new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                }).ToArray();
            });
            var view = calendar.GetVisualDescendants().OfType<ListView>().Single();
            Assert.Single(view.Layout!.Days);
            Assert.Equal("9:00 – 10:00 AM", view.Layout.Events.Single().TimeText);

            calendar.Next();
            Dispatcher();
            Assert.True(view.Layout!.IsEmpty);
            var body = view.GetVisualDescendants().OfType<ScrollViewer>().Single();
            var point = body.TranslatePoint(new Point(100, 20), window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.Equal(BuiltInViews.ListWeek, clicked?.Type);
            window.Close();
        });
    }
}
