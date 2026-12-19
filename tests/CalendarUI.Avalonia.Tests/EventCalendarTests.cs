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

        [Fact]
        public void DragAnEventInTheTimeGrid() => Headless.Run(() =>
        {
            EventChangeEventArgs? drop = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.TimeGridWeek;
                c.Engine.SetOption(CalendarOptionKeys.Editable, true);
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
            });
            calendar.EventDrop += (_, e) => drop = e;
            var view = calendar.GetVisualDescendants().OfType<TimeGridView>().Single();
            var body = (Visual)view.GetVisualDescendants().OfType<ScrollViewer>().Single().Content!;
            var box = view.Layout!.Events.Single();
            var slot = calendar.Engine.GetOption(CalendarOptionKeys.SlotHeight);
            var from = new Point(box.Bounds.X + 5, box.Bounds.Y + 5);
            Point W(Point p) => body.TranslatePoint(p, window)!.Value;

            window.MouseDown(W(from), MouseButton.Left);
            // One day to the right and two slots (an hour) down
            var to = new Point(from.X + view.Layout.DayColumns[0].Bounds.Width, from.Y + 2 * slot);
            window.MouseMove(W(new Point(from.X + 10, from.Y)));
            window.MouseMove(W(to));
            Dispatcher();
            Assert.Equal("a", calendar.Engine.GhostEventId);
            Assert.Contains(view.Layout!.Events, b => b.IsPreview);
            window.MouseUp(W(to), MouseButton.Left);
            Dispatcher();

            Assert.NotNull(drop);
            Assert.Equal(new DateTime(2026, 12, 11, 10, 0, 0), calendar.Engine.GetEventById("a")!.Start);
            Assert.DoesNotContain(view.Layout!.Events, b => b.IsPreview || b.IsGhost);
            window.Close();
        });

        [Fact]
        public void DragAnEventToAnotherResource() => Headless.Run(() =>
        {
            EventChangeEventArgs? drop = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.ResourceTimeGridDay;
                c.Engine.SetOption(CalendarOptionKeys.Editable, true);
                c.CalendarResources = new[] { new ResourceInput { Id = "r1", Title = "Room 1" }, new ResourceInput { Id = "r2", Title = "Room 2" } };
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0), ResourceIds = new object[] { "r1" } },
                };
            });
            calendar.EventDrop += (_, e) => drop = e;
            var view = calendar.GetVisualDescendants().OfType<TimeGridView>().Single();
            Assert.Equal(new[] { "Room 1", "Room 2" }, view.Layout!.HeaderCells.Select(c => c.Text));
            var body = (Visual)view.GetVisualDescendants().OfType<ScrollViewer>().Single().Content!;
            var box = view.Layout.Events.Single();
            var from = new Point(box.Bounds.X + 5, box.Bounds.Y + 5);
            var to = new Point(from.X + view.Layout.ColumnWidth, from.Y);
            Point W(Point p) => body.TranslatePoint(p, window)!.Value;

            window.MouseDown(W(from), MouseButton.Left);
            window.MouseMove(W(new Point(from.X + 10, from.Y)));
            window.MouseMove(W(to));
            window.MouseUp(W(to), MouseButton.Left);
            Dispatcher();

            Assert.Equal("r2", drop?.NewResource?.Id);
            Assert.Equal(new[] { "r2" }, calendar.Engine.GetEventById("a")!.ResourceIds);
            Assert.Equal(1, view.Layout!.Events.Single().Column);
            window.Close();
        });

        [Fact]
        public void TimelineScrollsToScrollTimeAndDragsAlongTheTime() => Headless.Run(() =>
        {
            EventChangeEventArgs? drop = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.TimelineDay;
                c.Engine.SetOption(CalendarOptionKeys.Editable, true);
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
            });
            calendar.EventDrop += (_, e) => drop = e;
            Dispatcher();
            var view = calendar.GetVisualDescendants().OfType<TimelineView>().Single();
            var layout = view.Layout!;
            Assert.Equal(48 * 32, layout.GridWidth);
            Assert.Equal(12 * 32, view.ScrollOffset.X);   // scrollTime 6:00
            var body = (Visual)view.GetVisualDescendants().OfType<ScrollViewer>().Single().Content!;
            var box = layout.Events.Single();
            var from = new Point(box.Bounds.X + 5, box.Bounds.Y + 5);
            var to = new Point(from.X + 2 * 32, from.Y);   // one hour later
            Point W(Point p) => body.TranslatePoint(p, window)!.Value;

            window.MouseDown(W(from), MouseButton.Left);
            window.MouseMove(W(new Point(from.X + 10, from.Y)));
            window.MouseMove(W(to));
            window.MouseUp(W(to), MouseButton.Left);
            Dispatcher();

            Assert.Equal(new DateTime(2026, 12, 10, 10, 0, 0), drop?.Event.Start);
            Assert.Equal(20 * 32, view.Layout!.Events.Single().Bounds.X);
            window.Close();
        });

        [Fact]
        public void ResourceTimelineCollapsesNestedResources() => Headless.Run(() =>
        {
            ResourceExpandEventArgs? expand = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.ResourceTimelineWeek;
                c.CalendarResources = new[]
                {
                    new ResourceInput
                    {
                        Id = "b", Title = "Building",
                        Children = new[] { new ResourceInput { Id = "r1", Title = "Room 1" }, new ResourceInput { Id = "r2", Title = "Room 2" } },
                    },
                };
            });
            calendar.ResourceExpandChanged += (_, e) => expand = e;
            Dispatcher();
            var view = calendar.GetVisualDescendants().OfType<TimelineView>().Single();
            Assert.Equal(new[] { "Building", "Room 1", "Room 2" }, view.Layout!.Rows.Select(r => r.Label));
            Assert.True(view.Layout.SidebarWidth > 0);
            var expander = view.Layout.Rows[0].ExpanderBounds!.Value;
            var sidebar = view.GetVisualDescendants().OfType<Control>().Single(c => c.GetType().Name == "TimelineSidebar");
            var p = sidebar.TranslatePoint(new Point(expander.X + expander.Width / 2, expander.Y + expander.Height / 2), window)!.Value;

            window.MouseDown(p, MouseButton.Left);
            window.MouseUp(p, MouseButton.Left);
            Dispatcher();

            Assert.False(expand?.Expanded);
            Assert.Equal(new[] { "Building" }, view.Layout!.Rows.Select(r => r.Label));
            window.Close();
        });

        [Fact]
        public void SelectAndClickDaysInTheMonth() => Headless.Run(() =>
        {
            SelectEventArgs? select = null;
            DateClickEventArgs? click = null;
            var (window, calendar) = Show(c => c.Engine.SetOption(CalendarOptionKeys.Selectable, true));
            calendar.Select += (_, e) => select = e;
            calendar.DateClick += (_, e) => click = e;
            var view = View(calendar);
            var body = (Visual)view.GetVisualDescendants().OfType<ScrollViewer>().Single().Content!;
            Point Center(DateTime date)
            {
                var b = view.Layout!.Cells.Single(c => c.Date == date).Bounds;
                return body.TranslatePoint(new Point(b.X + b.Width / 2, b.Y + b.Height / 2), window)!.Value;
            }

            window.MouseDown(Center(new DateTime(2026, 12, 14)), MouseButton.Left);
            window.MouseMove(Center(new DateTime(2026, 12, 15)));
            window.MouseMove(Center(new DateTime(2026, 12, 16)));
            Dispatcher();
            Assert.Single(view.Layout!.Selection);
            window.MouseUp(Center(new DateTime(2026, 12, 16)), MouseButton.Left);
            Assert.Equal((new DateTime(2026, 12, 14), new DateTime(2026, 12, 17), true), (select!.Start, select.End, select.AllDay));
            Assert.Null(click);

            // A click: dateClick, and the selection goes away
            window.MouseDown(Center(new DateTime(2026, 12, 22)), MouseButton.Left);
            window.MouseUp(Center(new DateTime(2026, 12, 22)), MouseButton.Left);
            Dispatcher();
            Assert.Equal(new DateTime(2026, 12, 22), click!.Date);
            Assert.Null(calendar.Engine.Selection);
            Assert.Empty(view.Layout!.Selection);
            window.Close();
        });

        [Fact]
        public void CustomDrawingThemeAndCustomButtons() => Headless.Run(() =>
        {
            var drawn = new System.Collections.Generic.List<string>();
            var clicks = 0;
            var (window, calendar) = Show(c =>
            {
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
                c.Engine.SetOption(CalendarOptionKeys.CustomButtons,
                    new System.Collections.Generic.Dictionary<string, CustomButton> { ["add"] = new("Add", () => clicks++) });
                c.HeaderToolbar = new HeaderToolbar("prev,next add", "title", "");
                c.CustomDrawEvent += (_, e) =>
                {
                    drawn.Add(e.Event.Id);
                    e.Context.FillRectangle(global::Avalonia.Media.Brushes.Black, e.Bounds);
                    e.Handled = true;
                };
                c.CalendarTheme = CalendarTheme.Dark;
            });
            // Draw the body (the headless platform does not render without Skia)
            var body = (Visual)View(calendar).GetVisualDescendants().OfType<ScrollViewer>().Single().Content!;
            using (var context = new global::Avalonia.Media.DrawingGroup().Open())
            {
                body.Render(context);
            }
            Assert.Contains("a", drawn);

            ToolbarButton(calendar, "add").RaiseEvent(new global::Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(1, clicks);

            var brush = (global::Avalonia.Media.ISolidColorBrush)calendar.Resources["EcBackgroundBrush"]!;
            Assert.Equal(global::Avalonia.Media.Color.Parse("#171717"), brush.Color);
            Assert.Equal(global::Avalonia.Media.Color.Parse("#171717"), ((global::Avalonia.Media.ISolidColorBrush)calendar.Background!).Color);
            window.Close();
        });

        [Fact]
        public void ANullThemeMeansTheLightTheme() => Headless.Run(() =>
        {
            var (window, calendar) = Show(c => c.CalendarTheme = CalendarTheme.Dark);
            calendar.CalendarTheme = null!;
            Assert.Same(CalendarTheme.Light, calendar.CalendarTheme);
            var brush = (global::Avalonia.Media.ISolidColorBrush)calendar.Resources["EcBackgroundBrush"]!;
            Assert.Equal(global::Avalonia.Media.Color.Parse(CalendarTheme.Light.Background), brush.Color);
            window.Close();
        });
    }
}
