using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CalendarUI.Wpf.Views;
using Xunit;
using ListView = CalendarUI.Wpf.Views.ListView;

namespace CalendarUI.Wpf.Tests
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
            var window = new Window
            {
                Width = 900, Height = height, Content = calendar,
                WindowStyle = WindowStyle.None, ShowInTaskbar = false, ShowActivated = false,
                WindowStartupLocation = WindowStartupLocation.Manual, Left = -20000, Top = -20000,
            };
            window.Show();
            Wpf.DoEvents();
            return (window, calendar);
        }

        private static T View<T>(EventCalendar calendar) where T : FrameworkElement => Assert.IsType<T>(calendar.CurrentView);

        private static CalendarToolbar Toolbar(EventCalendar calendar) => Wpf.Descendants<CalendarToolbar>(calendar).Single();

        private static void Click(EventCalendar calendar, string item)
        {
            var button = Toolbar(calendar).ButtonOf(item);
            Assert.NotNull(button);
            button!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            Wpf.DoEvents();
        }

        private static string Title(EventCalendar calendar) =>
            Wpf.Descendants<TextBlock>(Toolbar(calendar)).Single(t => !(VisualTreeHelper.GetParent(t) is ContentPresenter)).Text;

        private static EventInput[] BusyDay(int count) =>
            Enumerable.Range(0, count).Select(i => new EventInput
            {
                Id = "e" + i, Title = "Event " + i,
                Start = new DateTime(2026, 12, 16, 9 + i, 0, 0), End = new DateTime(2026, 12, 16, 9 + i, 30, 0),
            }).ToArray();

        [Fact]
        public void MonthViewIsLaidOutWithToolbar() => Wpf.Run(() =>
        {
            var (window, calendar) = Show();
            var layout = View<DayGridView>(calendar).Layout;
            Assert.NotNull(layout);
            Assert.Equal(35, layout!.Cells.Count);  // Nov 29 .. Jan 2: five weeks
            Assert.Equal(7, layout.HeaderCells.Count);
            Assert.Equal("December 2026", Title(calendar));
            Assert.False(Toolbar(calendar).ButtonOf("today")!.IsEnabled);
            window.Close();
        });

        [Fact]
        public void ToolbarButtonsNavigateAndSwitchViews() => Wpf.Run(() =>
        {
            var (window, calendar) = Show(c => c.HeaderToolbar = HeaderToolbar.Parse("title | | today prev,next dayGridMonth,timeGridWeek,listWeek"));
            Click(calendar, "next");
            Assert.Equal(new DateTime(2027, 1, 10), calendar.Engine.Options.Date);
            Assert.Equal("January 2027", Title(calendar));
            Assert.True(Toolbar(calendar).ButtonOf("today")!.IsEnabled);

            Click(calendar, "timeGridWeek");
            Assert.Equal("timeGridWeek", calendar.View);     // the property follows the view button
            Assert.IsType<TimeGridView>(calendar.CurrentView);
            Assert.True(Toolbar(calendar).ButtonOf("timeGridWeek")!.IsActive);
            window.Close();
        });

        [Fact]
        public void PropertiesAreForwardedToTheEngine() => Wpf.Run(() =>
        {
            var (window, calendar) = Show(c =>
            {
                c.FirstDay = DayOfWeek.Monday;
                c.WeekNumbers = true;
                c.Culture = System.Globalization.CultureInfo.GetCultureInfo("ja-JP");
            });
            var layout = View<DayGridView>(calendar).Layout!;
            Assert.Equal("月", layout.HeaderCells[0].Text);
            Assert.Equal("W49", layout.Cells[0].WeekNumberText);

            calendar.View = BuiltInViews.DayGridWeek;
            Wpf.DoEvents();
            Assert.Equal(7, View<DayGridView>(calendar).Layout!.Cells.Count);

            calendar.SlotMinTime = TimeSpan.FromHours(8);
            calendar.Editable = true;
            calendar.EventColor = "red";
            Assert.Equal(CalendarDuration.FromSeconds(8 * 3600), calendar.Engine.GetOption(CalendarOptionKeys.SlotMinTime));
            Assert.True(calendar.Engine.GetOption(CalendarOptionKeys.Editable));
            Assert.Equal("red", calendar.Engine.GetOption(CalendarOptionKeys.EventColor));
            window.Close();
        });

        [Fact]
        public void MoreLinkOpensPopup() => Wpf.Run(() =>
        {
            var (window, calendar) = Show(c =>
            {
                c.DayMaxEvents = true;
                c.Events = BusyDay(8);
            });
            var view = View<DayGridView>(calendar);
            var cell = view.Layout!.Cells.Single(c => c.Date == new DateTime(2026, 12, 16));
            Assert.True(cell.HiddenCount > 0);
            var link = cell.MoreLinkBounds!.Value;

            Assert.True(view.Body.PointerDown(new Point(link.X + 2, link.Y + link.Height / 2)));
            Wpf.DoEvents();
            Assert.Equal(new DateTime(2026, 12, 16), view.PopupDate);
            Assert.Equal(8, view.Layout.GetPopupEvents(cell).Count);

            var escape = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(window)!, 0, Key.Escape)
            {
                RoutedEvent = Keyboard.KeyDownEvent,
            };
            view.RaiseEvent(escape);
            Assert.Null(view.PopupDate);
            window.Close();
        });

        [Fact]
        public void TallRowsScrollAndObservableEventsAreFollowed() => Wpf.Run(() =>
        {
            var events = new System.Collections.ObjectModel.ObservableCollection<EventInput>(BusyDay(12));
            var (window, calendar) = Show(c => c.Events = events, height: 400);
            var view = View<DayGridView>(calendar);
            var scroll = Wpf.Descendants<ScrollViewer>(view).Single();
            Assert.True(scroll.ExtentHeight > scroll.ViewportHeight);
            Assert.DoesNotContain(view.Layout!.Events, e => e.IsHidden);

            events.Add(new EventInput { Title = "New", Start = new DateTime(2026, 12, 11), AllDay = true });
            Wpf.DoEvents();
            Assert.Equal(13, view.Layout!.Events.Count);
            window.Close();
        });

        [Fact]
        public void TimeGridViewScrollsToScrollTime() => Wpf.Run(() =>
        {
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.TimeGridWeek;
                c.NowIndicator = true;
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                    new EventInput { Id = "b", Title = "B", Start = new DateTime(2026, 12, 8), End = new DateTime(2026, 12, 10), AllDay = true },
                };
            });
            var view = View<TimeGridView>(calendar);
            var layout = view.Layout!;
            Assert.Equal(7, layout.DayColumns.Count);
            Assert.Single(layout.Events);
            Assert.Single(layout.AllDayEvents);
            Assert.NotNull(layout.NowIndicator);
            Assert.Equal(layout.InitialScrollY, view.ScrollOffset, 3);

            calendar.View = BuiltInViews.DayGridMonth;
            Wpf.DoEvents();
            Assert.IsType<DayGridView>(calendar.CurrentView);
            window.Close();
        });

        [Fact]
        public void ListViewShowsDaysOrNoEvents() => Wpf.Run(() =>
        {
            CalendarView? clicked = null;
            CalendarEventEventArgs? eventClick = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.ListWeek;
                c.Engine.SetOption(CalendarOptionKeys.NoEventsClick, v => clicked = v);
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
            });
            calendar.EventClick += (_, e) => eventClick = e;
            var view = View<ListView>(calendar);
            Assert.Single(view.Layout!.Days);
            var row = view.Layout.Events.Single();
            Assert.Equal("9:00 – 10:00 AM", row.TimeText);
            Assert.True(view.Body.Click(new Point(row.Bounds.X + 50, row.Bounds.Y + row.Bounds.Height / 2)));
            Assert.Equal("a", eventClick?.Event.Id);

            calendar.Next();
            Wpf.DoEvents();
            Assert.True(view.Layout!.IsEmpty);
            Assert.True(view.Body.Click(new Point(100, 20)));
            Assert.Equal(BuiltInViews.ListWeek, clicked?.Type);
            window.Close();
        });

        [Fact]
        public void DragAnEventToAnotherResource() => Wpf.Run(() =>
        {
            EventChangeEventArgs? drop = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.ResourceTimeGridDay;
                c.Editable = true;
                c.CalendarResources = new[] { new ResourceInput { Id = "r1", Title = "Room 1" }, new ResourceInput { Id = "r2", Title = "Room 2" } };
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0), ResourceIds = new object[] { "r1" } },
                };
            });
            calendar.EventDrop += (_, e) => drop = e;
            var view = View<TimeGridView>(calendar);
            Assert.Equal(new[] { "Room 1", "Room 2" }, view.Layout!.HeaderCells.Select(c => c.Text));
            var box = view.Layout.Events.Single();
            var from = new Point(box.Bounds.X + 5, box.Bounds.Y + 5);
            var to = new Point(from.X + view.Layout.ColumnWidth, from.Y);

            Assert.True(view.Body.PointerDown(from));
            view.Body.PointerMove(new Point(from.X + 10, from.Y));
            view.Body.PointerMove(to);
            view.Body.PointerUp(to);
            Wpf.DoEvents();

            Assert.Equal("r2", drop?.NewResource?.Id);
            Assert.Equal(new[] { "r2" }, calendar.Engine.GetEventById("a")!.ResourceIds);
            Assert.Equal(1, view.Layout!.Events.Single().Column);
            window.Close();
        });

        [Fact]
        public void TimelineScrollsToScrollTimeAndDragsAlongTheTime() => Wpf.Run(() =>
        {
            EventChangeEventArgs? drop = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.TimelineDay;
                c.Editable = true;
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
            });
            calendar.EventDrop += (_, e) => drop = e;
            Wpf.DoEvents();
            var view = View<TimelineView>(calendar);
            Assert.Equal(48 * 32, view.Layout!.GridWidth);
            Assert.Equal(12 * 32, view.ScrollOffset.X);   // scrollTime 6:00
            var box = view.Layout.Events.Single();
            var from = new Point(box.Bounds.X + 5, box.Bounds.Y + 5);
            var to = new Point(from.X + 2 * 32, from.Y);

            Assert.True(view.Body.PointerDown(from));
            view.Body.PointerMove(new Point(from.X + 10, from.Y));
            view.Body.PointerMove(to);
            view.Body.PointerUp(to);
            Wpf.DoEvents();

            Assert.Equal(new DateTime(2026, 12, 10, 10, 0, 0), drop?.Event.Start);
            Assert.Equal(20 * 32, view.Layout!.Events.Single().Bounds.X);
            window.Close();
        });

        [Fact]
        public void ResourceTimelineCollapsesNestedResources() => Wpf.Run(() =>
        {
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
            var view = View<TimelineView>(calendar);
            Assert.Equal(new[] { "Building", "Room 1", "Room 2" }, view.Layout!.Rows.Select(r => r.Label));
            var expander = view.Layout.Rows[0].ExpanderBounds!.Value;

            Assert.True(view.Sidebar.Click(new Point(expander.X + expander.Width / 2, expander.Y + expander.Height / 2)));
            Wpf.DoEvents();

            Assert.Equal(new[] { "Building" }, view.Layout!.Rows.Select(r => r.Label));
            window.Close();
        });

        [Fact]
        public void DragAnEventInTheTimeGrid() => Wpf.Run(() =>
        {
            EventChangeEventArgs? drop = null;
            var (window, calendar) = Show(c =>
            {
                c.View = BuiltInViews.TimeGridWeek;
                c.Editable = true;
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
            });
            calendar.EventDrop += (_, e) => drop = e;
            var view = View<TimeGridView>(calendar);
            var box = view.Layout!.Events.Single();
            var slot = calendar.Engine.GetOption(CalendarOptionKeys.SlotHeight);
            var from = new Point(box.Bounds.X + 5, box.Bounds.Y + 5);

            Assert.True(view.Body.PointerDown(from));
            // One day to the right and two slots (an hour) down
            var to = new Point(from.X + view.Layout.DayColumns[0].Bounds.Width, from.Y + 2 * slot);
            view.Body.PointerMove(new Point(from.X + 10, from.Y));
            view.Body.PointerMove(to);
            Wpf.DoEvents();
            Assert.Equal("a", calendar.Engine.GhostEventId);
            Assert.Contains(view.Layout!.Events, b => b.IsPreview);
            Assert.True(view.Body.PointerUp(to));
            Wpf.DoEvents();

            Assert.NotNull(drop);
            Assert.Equal(new DateTime(2026, 12, 11, 10, 0, 0), calendar.Engine.GetEventById("a")!.Start);
            Assert.DoesNotContain(view.Layout!.Events, b => b.IsPreview || b.IsGhost);
            window.Close();
        });

        [Fact]
        public void SelectAndClickDaysInTheMonth() => Wpf.Run(() =>
        {
            SelectEventArgs? select = null;
            DateClickEventArgs? click = null;
            var (window, calendar) = Show(c => c.Selectable = true);
            calendar.Select += (_, e) => select = e;
            calendar.DateClick += (_, e) => click = e;
            var view = View<DayGridView>(calendar);
            Point Center(DateTime date)
            {
                var b = view.Layout!.Cells.Single(c => c.Date == date).Bounds;
                return new Point(b.X + b.Width / 2, b.Y + b.Height / 2);
            }

            view.Body.PointerDown(Center(new DateTime(2026, 12, 14)));
            view.Body.PointerMove(Center(new DateTime(2026, 12, 15)));
            view.Body.PointerMove(Center(new DateTime(2026, 12, 16)));
            Wpf.DoEvents();
            Assert.Single(view.Layout!.Selection);
            view.Body.PointerUp(Center(new DateTime(2026, 12, 16)));
            Assert.Equal((new DateTime(2026, 12, 14), new DateTime(2026, 12, 17), true), (select!.Start, select.End, select.AllDay));
            Assert.Null(click);

            // A click: dateClick, and the selection goes away
            view.Body.PointerDown(Center(new DateTime(2026, 12, 22)));
            view.Body.PointerUp(Center(new DateTime(2026, 12, 22)));
            Wpf.DoEvents();
            Assert.Equal(new DateTime(2026, 12, 22), click!.Date);
            Assert.Null(calendar.Engine.Selection);
            Assert.Empty(view.Layout!.Selection);
            window.Close();
        });

        [Fact]
        public void CustomDrawingThemeAndCustomButtons() => Wpf.Run(() =>
        {
            var drawn = new List<string>();
            var clicks = 0;
            var (window, calendar) = Show(c =>
            {
                c.Events = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
                c.Engine.SetOption(CalendarOptionKeys.CustomButtons,
                    new Dictionary<string, CustomButton> { ["add"] = new("Add", () => clicks++) });
                c.HeaderToolbar = new HeaderToolbar("prev,next add", "title", "");
                c.CustomDrawEvent += (_, e) =>
                {
                    drawn.Add(e.Event.Id);
                    e.Context.DrawRectangle(Brushes.Black, null, e.Bounds);
                    e.Handled = true;
                };
                c.CalendarTheme = CalendarTheme.Dark;
            });

            // Render the whole control: the custom drawing runs and the dark colors are used
            var bitmap = new RenderTargetBitmap((int)calendar.ActualWidth, (int)calendar.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(calendar);
            Assert.Contains("a", drawn);
            var view = View<DayGridView>(calendar);
            var cell = view.Layout!.Cells.Single(c => c.Date == new DateTime(2026, 12, 22)).Bounds;
            var origin = view.Body.TranslatePoint(new Point(cell.X + cell.Width / 2, cell.Y + cell.Height - 4), calendar);
            Assert.Equal(Color.FromRgb(0x17, 0x17, 0x17), Pixel(bitmap, origin));

            Click(calendar, "add");
            Assert.Equal(1, clicks);
            Assert.Equal(Color.FromRgb(0x17, 0x17, 0x17), ((SolidColorBrush)calendar.Background).Color);
            window.Close();
        });

        private static Color Pixel(BitmapSource bitmap, Point p)
        {
            var pixel = new byte[4];
            bitmap.CopyPixels(new Int32Rect((int)p.X, (int)p.Y, 1, 1), pixel, 4, 0);
            return Color.FromRgb(pixel[2], pixel[1], pixel[0]);
        }
    }
}
