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
    }
}
