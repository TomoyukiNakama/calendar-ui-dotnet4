using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Xunit;

namespace CalendarUI.WinForms.Tests
{
    public class EventCalendarControlTests
    {
        private sealed class FixedClock : ICalendarClock
        {
            public DateTime Now => new DateTime(2026, 12, 10, 9, 30, 0);
        }

        /// <summary>Exposes the protected input handlers.</summary>
        private sealed class TestControl : EventCalendarControl
        {
            public TestControl()
                : base(new CalendarEngine(clock: new FixedClock()))
            {
            }

            public void ClickAt(Point p)
            {
                OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, p.X, p.Y, 0));
                OnMouseUp(new MouseEventArgs(MouseButtons.Left, 1, p.X, p.Y, 0));
            }

            public void Down(Point p) => OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, p.X, p.Y, 0));

            public void MoveTo(Point p) => OnMouseMove(new MouseEventArgs(MouseButtons.Left, 0, p.X, p.Y, 0));

            public void Up(Point p) => OnMouseUp(new MouseEventArgs(MouseButtons.Left, 1, p.X, p.Y, 0));

            /// <summary>A point of the body layout in control coordinates.</summary>
            public Point Body(double x, double y) =>
                new((int)Math.Round(BodyBounds.X + x - ScrollOffsetX), (int)Math.Round(BodyBounds.Y + y - ScrollOffset));
        }

        private static TestControl Create(int width = 900, int height = 700, Action<TestControl>? setup = null)
        {
            var control = new TestControl
            {
                Size = new Size(width, height), Font = new Font("Segoe UI", 9f),
                Culture = System.Globalization.CultureInfo.GetCultureInfo("en-US"),
            };
            setup?.Invoke(control);
            control.CreateControl();
            control.PerformCalendarLayout();
            return control;
        }

        private static EventInput[] BusyDay(int count) =>
            Enumerable.Range(0, count).Select(i => new EventInput
            {
                Id = "e" + i, Title = "Event " + i,
                Start = new DateTime(2026, 12, 16, 9 + i, 0, 0), End = new DateTime(2026, 12, 16, 9 + i, 30, 0),
            }).ToArray();

        [Fact]
        public void MonthViewIsLaidOut()
        {
            using var control = Create();
            var layout = control.DayGridLayout;
            Assert.NotNull(layout);
            Assert.Equal(35, layout!.Cells.Count);  // Nov 29 .. Jan 2: five weeks
            Assert.Equal("December 2026", control.Engine.Toolbar.Start.SelectMany(g => g.Items).Single(i => i.Kind == ToolbarItemKind.Title).Text);
        }

        [Fact]
        public void ToolbarItemsNavigate()
        {
            using var control = Create();
            Assert.False(control.ClickToolbarItem("today"));
            Assert.True(control.ClickToolbarItem("next"));
            Assert.Equal(new DateTime(2027, 1, 10), control.Engine.Options.Date);
            Assert.True(control.ClickToolbarItem("today"));
            Assert.Equal(new DateTime(2026, 12, 10), control.Engine.Options.Date);
        }

        [Fact]
        public void PropertiesAreForwardedToTheEngine()
        {
            using var control = Create(setup: c =>
            {
                c.FirstDay = DayOfWeek.Monday;
                c.WeekNumbers = true;
                c.Culture = System.Globalization.CultureInfo.GetCultureInfo("ja-JP");
                c.View = BuiltInViews.DayGridWeek;
            });
            var layout = control.DayGridLayout!;
            Assert.Equal(7, layout.Cells.Count);
            Assert.StartsWith("12/7", layout.HeaderCells[0].Text);
            Assert.Equal("W50", layout.Cells[0].WeekNumberText);
        }

        [Fact]
        public void MoreLinkOpensPopupAndEscapeClosesIt()
        {
            using var control = Create(setup: c =>
            {
                c.DayMaxEvents = true;
                c.CalendarEvents = BusyDay(8);
            });
            var layout = control.DayGridLayout!;
            var cell = layout.Cells.Single(c => c.Date == new DateTime(2026, 12, 16));
            var link = cell.MoreLinkBounds!.Value;

            var body = control.BodyBounds;
            control.ClickAt(new Point(body.X + (int)link.X + 3, body.Y + (int)(link.Y + link.Height / 2)));
            Assert.Equal(new DateTime(2026, 12, 16), control.PopupDate);

            control.ClickAt(new Point(5, control.Height - 5));  // outside the popup
            Assert.Null(control.PopupDate);
        }

        [Fact]
        public void TallRowsShowTheScrollBar()
        {
            using var control = Create(height: 400, setup: c => c.CalendarEvents = BusyDay(12));
            var layout = control.DayGridLayout!;
            Assert.True(layout.BodyHeight > control.BodyBounds.Height);
            var scrollBar = control.Controls.OfType<VScrollBar>().Single();
            Assert.True(scrollBar.Visible);
            Assert.Equal(layout.Width + scrollBar.Width + 2, control.Width);
        }

        [Fact]
        public void DrawsEventsWithTheirColors()
        {
            using var control = Create(setup: c => c.CalendarEvents = new[]
            {
                new EventInput { Title = "Red", Start = new DateTime(2026, 12, 15), AllDay = true, Color = "#FF0000" },
            });
            using var bitmap = new Bitmap(control.Width, control.Height);
            control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, control.Size));

            var box = control.DayGridLayout!.Events.Single();
            var found = false;
            for (var x = 0; x < control.Width && !found; x += 2)
            {
                for (var y = 0; y < control.Height && !found; y += 2)
                {
                    found = bitmap.GetPixel(x, y).ToArgb() == Color.FromArgb(255, 0, 0).ToArgb();
                }
            }
            Assert.True(found, $"no red pixel for {box.Bounds}");
        }

        [Fact]
        public void TimeGridScrollsToScrollTimeAndDrawsTheNowIndicator()
        {
            using var control = Create(setup: c =>
            {
                c.View = BuiltInViews.TimeGridWeek;
                c.Engine.SetOption(CalendarOptionKeys.NowIndicator, true);
                c.Engine.SetOption(CalendarOptionKeys.ScrollTime, CalendarDuration.FromSeconds(8 * 3600));
            });
            var layout = control.TimeGridLayout!;
            Assert.Null(control.DayGridLayout);
            Assert.Equal(7, layout.DayColumns.Count);
            Assert.Equal((int)Math.Round(layout.InitialScrollY), control.ScrollOffset);

            // 09:30 is visible: the red line is drawn there
            var now = layout.NowIndicator!.Value;
            var body = control.BodyBounds;
            using var bitmap = new Bitmap(control.Width, control.Height);
            control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, control.Size));
            var pixel = bitmap.GetPixel(body.X + (int)(now.X + now.Width / 2), body.Y + (int)Math.Round(now.Y) - control.ScrollOffset);
            Assert.Equal(ColorTranslator.FromHtml(CalendarTheme.Light.NowIndicator).ToArgb(), pixel.ToArgb());

            control.ClickToolbarItem("next");
            control.PerformCalendarLayout();
            Assert.Null(control.TimeGridLayout!.NowIndicator);
        }

        [Fact]
        public void ListShowsDaysOrNoEvents()
        {
            CalendarView? clicked = null;
            using var control = Create(height: 300, setup: c =>
            {
                c.View = BuiltInViews.ListMonth;
                c.Engine.SetOption(CalendarOptionKeys.NoEventsClick, v => clicked = v);
                c.CalendarEvents = Enumerable.Range(1, 20).Select(d => new EventInput
                {
                    Title = "E" + d, Start = new DateTime(2026, 12, d, 9, 0, 0), End = new DateTime(2026, 12, d, 10, 0, 0),
                }).ToArray();
            });
            var layout = control.ListLayout!;
            Assert.Equal(20, layout.Days.Count);
            Assert.True(control.Controls.OfType<VScrollBar>().Single().Visible);
            control.ScrollOffset = 100;
            Assert.Equal(100, control.ScrollOffset);

            control.ClickToolbarItem("next");
            control.PerformCalendarLayout();
            Assert.Equal(0, control.ScrollOffset);
            Assert.True(control.ListLayout!.IsEmpty);
            var body = control.BodyBounds;
            control.ClickAt(new Point(body.X + 50, body.Y + 20));
            Assert.Equal(BuiltInViews.ListMonth, clicked?.Type);
        }

        [Fact]
        public void DragAnEventToAnotherResource()
        {
            EventChangeEventArgs? drop = null;
            using var control = Create(setup: c =>
            {
                c.Engine.SetOption(CalendarOptionKeys.View, BuiltInViews.ResourceTimeGridDay);
                c.Engine.SetOption(CalendarOptionKeys.Editable, true);
                c.CalendarResources = new[] { new ResourceInput { Id = "r1", Title = "Room 1" }, new ResourceInput { Id = "r2", Title = "Room 2" } };
                c.CalendarEvents = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0), ResourceIds = new object[] { "r1" } },
                };
            });
            control.EventDrop += (_, e) => drop = e;
            var layout = control.TimeGridLayout!;
            Assert.Equal(new[] { "Room 1", "Room 2" }, layout.HeaderCells.Select(c => c.Text));
            var box = layout.Events.Single();
            double x = box.Bounds.X + 5, y = box.Bounds.Y + 5;

            control.Down(control.Body(x, y));
            control.MoveTo(control.Body(x + 10, y));
            control.MoveTo(control.Body(x + layout.ColumnWidth, y));
            control.Up(control.Body(x + layout.ColumnWidth, y));
            control.PerformCalendarLayout();

            Assert.Equal("r2", drop?.NewResource?.Id);
            Assert.Equal(new[] { "r2" }, control.Engine.GetEventById("a")!.ResourceIds);
            Assert.Equal(1, control.TimeGridLayout!.Events.Single().Column);
        }

        [Fact]
        public void TimelineScrollsToScrollTimeAndDragsAlongTheTime()
        {
            EventChangeEventArgs? drop = null;
            using var control = Create(setup: c =>
            {
                c.Engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimelineDay);
                c.Engine.SetOption(CalendarOptionKeys.Editable, true);
                c.CalendarEvents = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
            });
            control.EventDrop += (_, e) => drop = e;
            var layout = control.TimelineLayout!;
            var slot = control.Engine.GetOption(CalendarOptionKeys.SlotWidth);
            Assert.Equal(48 * slot, layout.GridWidth);
            Assert.Equal(12 * (int)slot, control.ScrollOffsetX);   // scrollTime 6:00
            var box = layout.Events.Single();
            double x = box.Bounds.X + 5, y = box.Bounds.Y + 5;

            control.Down(control.Body(x, y));
            control.MoveTo(control.Body(x + 10, y));
            control.MoveTo(control.Body(x + 2 * slot, y));
            control.Up(control.Body(x + 2 * slot, y));
            control.PerformCalendarLayout();

            Assert.Equal(new DateTime(2026, 12, 10, 10, 0, 0), drop?.Event.Start);
            Assert.Equal(20 * slot, control.TimelineLayout!.Events.Single().Bounds.X);
        }

        [Fact]
        public void ResourceTimelineCollapsesNestedResources()
        {
            using var control = Create(setup: c =>
            {
                c.Engine.SetOption(CalendarOptionKeys.View, BuiltInViews.ResourceTimelineWeek);
                c.CalendarResources = new[]
                {
                    new ResourceInput
                    {
                        Id = "b", Title = "Building",
                        Children = new[] { new ResourceInput { Id = "r1", Title = "Room 1" }, new ResourceInput { Id = "r2", Title = "Room 2" } },
                    },
                };
            });
            var layout = control.TimelineLayout!;
            Assert.Equal(new[] { "Building", "Room 1", "Room 2" }, layout.Rows.Select(r => r.Label));
            var expander = layout.Rows[0].ExpanderBounds!.Value;
            var sidebarX = control.BodyBounds.X - (int)Math.Ceiling(layout.SidebarWidth);

            control.ClickAt(new Point(sidebarX + (int)(expander.X + expander.Width / 2), control.BodyBounds.Y + (int)(expander.Y + expander.Height / 2)));
            control.PerformCalendarLayout();

            Assert.Equal(new[] { "Building" }, control.TimelineLayout!.Rows.Select(r => r.Label));
        }

        [Fact]
        public void DragAnEventInTheTimeGrid()
        {
            EventChangeEventArgs? drop = null;
            using var control = Create(setup: c =>
            {
                c.Engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridWeek);
                c.Engine.SetOption(CalendarOptionKeys.Editable, true);
                c.CalendarEvents = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
            });
            control.EventDrop += (_, e) => drop = e;
            var layout = control.TimeGridLayout!;
            var box = layout.Events.Single();
            var slot = layout.SlotLines.Count > 1 ? layout.SlotLines[1].Y - layout.SlotLines[0].Y : 24;
            double x = box.Bounds.X + 5, y = box.Bounds.Y + 5;
            var dx = layout.DayColumns[0].Bounds.Width;

            control.Down(control.Body(x, y));
            control.MoveTo(control.Body(x + 10, y));
            control.MoveTo(control.Body(x + dx, y + 2 * slot));
            control.PerformCalendarLayout();
            Assert.Contains(control.TimeGridLayout!.Events, b => b.IsPreview);
            Assert.Contains(control.TimeGridLayout.Events, b => b.IsGhost);
            control.Up(control.Body(x + dx, y + 2 * slot));
            control.PerformCalendarLayout();

            Assert.NotNull(drop);
            Assert.Equal(new DateTime(2026, 12, 11, 10, 0, 0), control.Engine.GetEventById("a")!.Start);
            Assert.DoesNotContain(control.TimeGridLayout!.Events, b => b.IsPreview || b.IsGhost);
        }

        [Fact]
        public void SelectAndClickDaysInTheMonth()
        {
            SelectEventArgs? select = null;
            DateClickEventArgs? click = null;
            using var control = Create(setup: c => c.Engine.SetOption(CalendarOptionKeys.Selectable, true));
            control.DatesSelected += (_, e) => select = e;
            control.DateClick += (_, e) => click = e;
            Point Center(DateTime date)
            {
                var b = control.DayGridLayout!.Cells.Single(c => c.Date == date).Bounds;
                return control.Body(b.X + b.Width / 2, b.Y + b.Height / 2);
            }

            control.Down(Center(new DateTime(2026, 12, 14)));
            control.MoveTo(Center(new DateTime(2026, 12, 15)));
            control.MoveTo(Center(new DateTime(2026, 12, 16)));
            control.PerformCalendarLayout();
            Assert.Single(control.DayGridLayout!.Selection);
            control.Up(Center(new DateTime(2026, 12, 16)));
            Assert.Equal((new DateTime(2026, 12, 14), new DateTime(2026, 12, 17), true), (select!.Start, select.End, select.AllDay));
            Assert.Null(click);

            control.ClickAt(Center(new DateTime(2026, 12, 22)));
            control.PerformCalendarLayout();
            Assert.Equal(new DateTime(2026, 12, 22), click!.Date);
            Assert.Empty(control.DayGridLayout!.Selection);
        }

        [Fact]
        public void ClickAnEventInTheList()
        {
            CalendarEventEventArgs? click = null;
            using var control = Create(setup: c =>
            {
                c.Engine.SetOption(CalendarOptionKeys.View, BuiltInViews.ListWeek);
                c.CalendarEvents = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
            });
            control.EventClick += (_, e) => click = e;
            var row = control.ListLayout!.Events.Single().Bounds;
            control.ClickAt(control.Body(row.X + 20, row.Y + row.Height / 2));
            Assert.Equal("a", click!.Event.Id);
        }

        [Fact]
        public void CustomDrawingAndCustomButtons()
        {
            var drawn = new System.Collections.Generic.List<string>();
            var clicks = 0;
            using var control = Create(setup: c =>
            {
                c.CalendarEvents = new[]
                {
                    new EventInput { Id = "a", Title = "A", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
                };
                c.Engine.SetOption(CalendarOptionKeys.CustomButtons,
                    new System.Collections.Generic.Dictionary<string, CustomButton> { ["add"] = new("Add", () => clicks++) });
                c.HeaderToolbar = new HeaderToolbar("prev,next add", "title", "");
                c.CustomDrawEvent += (_, e) =>
                {
                    drawn.Add(e.Event.Id);
                    e.Graphics.FillRectangle(Brushes.Black, e.Bounds);
                    e.Handled = true;
                };
                c.CalendarTheme = CalendarTheme.Dark;
            });
            using (var bitmap = new Bitmap(control.Width, control.Height))
            {
                control.DrawToBitmap(bitmap, new Rectangle(Point.Empty, control.Size));
                // The dark background is painted
                Assert.Equal(ColorTranslator.FromHtml("#171717").ToArgb(), bitmap.GetPixel(control.BodyBounds.X + 20, control.BodyBounds.Bottom - 5).ToArgb());
            }
            Assert.Contains("a", drawn);
            Assert.True(control.ClickToolbarItem("add"));
            Assert.Equal(1, clicks);
        }

        [Fact]
        public void DisposeStopsFollowingTheEventAndResourceCollections()
        {
            var events = new System.Collections.ObjectModel.ObservableCollection<EventInput>();
            var resources = new System.Collections.ObjectModel.ObservableCollection<ResourceInput>();
            var handlers = 0;
            events.CollectionChanged += (_, _) => handlers++;
            resources.CollectionChanged += (_, _) => handlers++;
            var control = Create(setup: c =>
            {
                c.CalendarEvents = events;
                c.CalendarResources = resources;
            });
            Assert.Equal(2, Subscribers(events));
            Assert.Equal(2, Subscribers(resources));

            control.Dispose();
            Assert.Equal(1, Subscribers(events));
            Assert.Equal(1, Subscribers(resources));
        }

        /// <summary>How many handlers follow the collection.</summary>
        private static int Subscribers<T>(System.Collections.ObjectModel.ObservableCollection<T> collection)
        {
            var field = typeof(System.Collections.ObjectModel.ObservableCollection<T>).GetField("CollectionChanged",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
            return ((Delegate?)field.GetValue(collection))?.GetInvocationList().Length ?? 0;
        }
    }
}
