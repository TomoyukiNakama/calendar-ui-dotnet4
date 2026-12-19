using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CalendarUI.WinForms;

/// <summary>The time grid views (timeGridWeek/Day): layout and painting of <see cref="CalendarUI.TimeGridLayout"/>.</summary>
public partial class EventCalendarControl
{
    private readonly Timer _nowTimer = CreateNowTimer();
    private Rectangle _timeFixedBounds;
    private string? _scrolledFor;

    private static Timer CreateNowTimer() => new() { Interval = 30_000 };

    /// <summary>The current time grid layout; null in other views or before the first layout.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TimeGridLayout? TimeGridLayout { get; private set; }

    /// <inheritdoc/>
    protected override void OnCreateControl()
    {
        base.OnCreateControl();
        // The now indicator moves every minute (NowIndicator.svelte follows mainState.now)
        _nowTimer.Tick += (_, _) =>
        {
            if (TimeGridLayout != null && Engine.GetOption(CalendarOptionKeys.NowIndicator)) InvalidateLayout();
        };
        _nowTimer.Start();
    }

    private void LayoutTimeGrid(GdiDrawing d, Rectangle inner)
    {
        var metrics = TimeGridMetrics.FromFont(d.FontPixels, d.LineHeight, d.SmallLineHeight);
        double Measure(string text) => GdiDrawing.MeasureText(text, d.Font).Width;
        var layout = CalendarUI.TimeGridLayout.Build(Engine, inner.Width, metrics, Measure);
        var fixedHeight = (int)Math.Ceiling(layout.FixedHeight);
        _bodyViewport = Rectangle.FromLTRB(inner.X, inner.Y + fixedHeight, inner.Right, inner.Bottom);
        var scrollWidth = SystemInformation.VerticalScrollBarWidth;
        if (layout.BodyHeight > _bodyViewport.Height + 0.5 && inner.Width > scrollWidth)
        {
            // The scroll bar takes its width from the whole view, so the header columns stay above the body columns
            layout = CalendarUI.TimeGridLayout.Build(Engine, inner.Width - scrollWidth, metrics, Measure);
            _bodyViewport.Width -= scrollWidth;
            ShowScrollBar(layout.BodyHeight, (int)Engine.GetOption(CalendarOptionKeys.SlotHeight));
        }
        else
        {
            _scrollBar.Visible = false;
            _scrollBar.Value = 0;
        }
        _timeFixedBounds = new Rectangle(inner.X, inner.Y, _bodyViewport.Width, fixedHeight);
        TimeGridLayout = layout;

        // Scroll to scrollTime when the view or its dates change (View.svelte scrollToTime)
        var key = $"{Engine.View.Type}|{Engine.ActiveRange.Start:O}|{Engine.GetOption(CalendarOptionKeys.ScrollTime)}";
        if (key != _scrolledFor)
        {
            _scrolledFor = key;
            if (_scrollBar.Visible)
            {
                _scrollBar.Value = Math.Max(0, Math.Min(_scrollBar.Maximum - _scrollBar.LargeChange + 1, (int)Math.Round(layout.InitialScrollY)));
            }
        }
    }

    private void PaintTimeGrid(Graphics g, GdiDrawing d, TimeGridLayout layout)
    {
        var theme = d.Theme;
        var m = layout.Metrics;
        using var borderPen = new Pen(d.Border);
        using var dottedPen = new Pen(d.Border) { DashPattern = new[] { 1f, 2f } };
        var sidebar = (int)layout.SidebarWidth;
        var origin = _timeFixedBounds.Location;

        // --- fixed part: header row and all-day row
        var state = g.Save();
        g.SetClip(_timeFixedBounds);
        g.TranslateTransform(origin.X, origin.Y);
        g.DrawLine(borderPen, sidebar - 1, 0, sidebar - 1, _timeFixedBounds.Height);
        var headerBottom = (int)layout.HeaderHeight - 1;
        g.DrawLine(borderPen, 0, headerBottom, _timeFixedBounds.Width, headerBottom);
        for (var i = 0; i < layout.HeaderCells.Count; i++)
        {
            var cell = layout.HeaderCells[i];
            var r = GdiDrawing.ToRectangle(cell.Bounds);
            GdiDrawing.DrawText(g, cell.Text, Font, new Rectangle(r.X + 3, r.Y, r.Width - 6, r.Height - 1), d.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            if (r.Right < layout.Width - 0.5) g.DrawLine(borderPen, r.Right - 1, r.Y, r.Right - 1, r.Bottom);
            if (r.Bottom < layout.HeaderHeight - 0.5) g.DrawLine(borderPen, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
        }
        if (layout.HasAllDay)
        {
            var allDay = GdiDrawing.ToRectangle(layout.AllDayBounds);
            foreach (var column in layout.DayColumns)
            {
                var cb = GdiDrawing.ToRectangle(column.Bounds);
                var r = new Rectangle(cb.X, allDay.Y, cb.Width, allDay.Height - 1);
                FillDay(g, d, column, r);
                if (!column.IsLastColumn) g.DrawLine(borderPen, r.Right - 1, r.Y, r.Right - 1, r.Bottom);
            }
            var pad = (int)m.SidebarPadding;
            GdiDrawing.DrawText(g, layout.AllDayText, Font, new Rectangle(pad, allDay.Y + (int)m.EventColumnGap, sidebar - 2 * pad - 1, d.LineHeight),
                d.Text, TextFormatFlags.Right);
            g.DrawLine(borderPen, 0, allDay.Bottom - 1, _timeFixedBounds.Width, allDay.Bottom - 1);
            foreach (var box in layout.AllDayBackgroundEvents)
            {
                var color = d.TryColor(box.BackgroundColor) ?? d.ColorOf(theme.BackgroundEvent);
                using var brush = new SolidBrush(Color.FromArgb((int)(theme.BackgroundEventOpacity * 255), color));
                g.FillRectangle(brush, GdiDrawing.ToRectangle(box.Bounds));
            }
            PaintSelection(g, d, layout.AllDaySelection, layout.SelectionColor);
            foreach (var box in layout.AllDayEvents)
            {
                DrawEvent(g, d, GdiDrawing.ToRectangle(box.Bounds), box.Event, box.Title, box.TimeText, box.StartClipped,
                    box.EndClipped, box.BackgroundColor, box.TextColor, OpacityOf(box.IsGhost, box.IsPreview));
            }
        }
        g.Restore(state);

        // --- body
        state = g.Save();
        g.SetClip(_bodyViewport);
        g.TranslateTransform(_bodyViewport.X, _bodyViewport.Y - ScrollY);
        foreach (var column in layout.DayColumns)
        {
            var r = GdiDrawing.ToRectangle(column.Bounds);
            FillDay(g, d, column, r);
            if (!column.IsLastColumn) g.DrawLine(borderPen, r.Right - 1, 0, r.Right - 1, r.Bottom);
        }
        var right = (int)Math.Round(layout.Width);
        g.SmoothingMode = SmoothingMode.None;
        foreach (var line in layout.SlotLines)
        {
            var y = (int)Math.Round(line.Y) - 1;
            g.DrawLine(line.IsMajor ? borderPen : dottedPen, sidebar, y, right, y);
        }
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.DrawLine(borderPen, sidebar - 1, 0, sidebar - 1, (int)layout.BodyHeight);
        foreach (var label in layout.SlotLabels)
        {
            var pad = (int)m.SidebarPadding;
            var y = (int)Math.Round(label.Y - d.LineHeight / 2.0);
            GdiDrawing.DrawText(g, label.Text, Font, new Rectangle(pad, y, sidebar - 2 * pad - 1, d.LineHeight), d.Text, TextFormatFlags.Right);
        }
        foreach (var box in layout.BackgroundEvents)
        {
            var color = d.TryColor(box.BackgroundColor) ?? d.ColorOf(theme.BackgroundEvent);
            using var brush = new SolidBrush(Color.FromArgb((int)(theme.BackgroundEventOpacity * 255), color));
            g.FillRectangle(brush, GdiDrawing.ToRectangle(box.Bounds));
        }
        PaintSelection(g, d, layout.Selection, layout.SelectionColor);
        foreach (var box in layout.Events)
        {
            DrawTimedEvent(g, d, GdiDrawing.ToRectangle(box.Bounds), box, OpacityOf(box.IsGhost, box.IsPreview, box.IsPointer));
        }
        foreach (var now in layout.NowIndicators)
        {
            using var brush = new SolidBrush(d.ColorOf(theme.NowIndicator));
            var y = (float)now.Y;
            g.FillRectangle(brush, (float)now.X, y - 1, (float)now.Width, 2);
            var dot = 6 * d.Scale;
            g.FillEllipse(brush, (float)now.X - dot, y - dot, 2 * dot, 2 * dot);
        }
        g.Restore(state);
    }

    private static void FillDay(Graphics g, GdiDrawing d, TimeGridColumn column, Rectangle r)
    {
        var theme = d.Theme;
        var fill = d.ColorOf(column.IsHighlighted ? theme.HighlightBackground : column.IsToday ? theme.TodayBackground : theme.Background);
        if (column.IsDisabled) fill = GdiDrawing.Blend(d.ColorOf(theme.BackgroundEvent), fill, theme.BackgroundEventOpacity);
        using var brush = new SolidBrush(fill);
        g.FillRectangle(brush, r);
    }

    /// <summary>A timed event: the time on the first line, the title below (events.css .ec-time-grid).</summary>
    private void DrawTimedEvent(Graphics g, GdiDrawing d, Rectangle r, TimeGridEventBox box, double opacity = 1)
    {
        if (r.Width <= 0 || r.Height <= 0) return;
        var theme = d.Theme;
        var fill = Faded(d, d.TryColor(box.BackgroundColor) ?? d.ColorOf(theme.EventBackground), opacity);
        var color = Faded(d, d.TryColor(box.TextColor) ?? d.ColorOf(theme.EventText), opacity);
        if (RaiseCustomDrawEvent(new EventDrawingEventArgs(g, r, box.Event, box.Title, box.TimeText, fill, color, true))) return;
        var radius = 3 * d.Scale;
        using (var path = GdiDrawing.RoundedRect(new RectangleF(r.X, r.Y, r.Width, r.Height), radius, radius, radius, radius))
        using (var brush = new SolidBrush(fill))
        {
            g.FillPath(brush, path);
            if (box.GroupColumns > 1)
            {
                // Overlapping events are separated by a thin line of the background (box-shadow in events.css)
                using var pen = new Pen(d.ColorOf(theme.Background));
                g.DrawPath(pen, path);
            }
        }
        // No IntersectClip here: TextRenderer would apply it without the translation; it clips to its bounds itself
        var x = r.X + 2;
        var y = r.Y + 1;
        var width = r.Width - 4;
        var lineHeight = d.SmallLineHeight;
        if (box.TimeText.Length > 0)
        {
            if (r.Height < 2 * lineHeight + 2)
            {
                // One line only: the title follows the time
                var w = Math.Min(GdiDrawing.MeasureText(box.TimeText, d.SmallFont).Width, width);
                var h = Math.Min(lineHeight, r.Bottom - y);
                GdiDrawing.DrawText(g, box.TimeText, d.SmallFont, new Rectangle(x, y, w, h), color, TextFormatFlags.Left);
                if (width - w - 4 > 4)
                {
                    GdiDrawing.DrawText(g, box.Title, d.SmallFont, new Rectangle(x + w + 4, y, width - w - 4, h), color, TextFormatFlags.Left);
                }
                return;
            }
            GdiDrawing.DrawText(g, box.TimeText, d.SmallFont, new Rectangle(x, y, width, lineHeight), color, TextFormatFlags.Left);
            y += lineHeight;
        }
        if (box.Title.Length > 0)
        {
            TextRenderer.DrawText(g, box.Title, d.SmallFont, Rectangle.FromLTRB(x, y, x + width, r.Bottom), color,
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix |
                TextFormatFlags.PreserveGraphicsTranslateTransform | TextFormatFlags.PreserveGraphicsClipping);
        }
    }
}
