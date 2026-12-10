using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CalendarUI.WinForms;

/// <summary>The list views (listDay/Week/Month/Year): layout and painting of <see cref="CalendarUI.ListLayout"/>.</summary>
public partial class EventCalendarControl
{
    private string? _listScrolledFor;

    /// <summary>The current list layout; null in other views or before the first layout.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ListLayout? ListLayout { get; private set; }

    private void LayoutList(GdiDrawing d, Rectangle inner)
    {
        var metrics = ListMetrics.FromFont(d.FontPixels, d.LineHeight);
        _bodyViewport = inner;
        var layout = CalendarUI.ListLayout.Build(Engine, inner.Width, metrics);
        var scrollWidth = SystemInformation.VerticalScrollBarWidth;
        if (layout.BodyHeight > inner.Height + 0.5 && inner.Width > scrollWidth)
        {
            _bodyViewport.Width -= scrollWidth;
            layout = CalendarUI.ListLayout.Build(Engine, _bodyViewport.Width, metrics);
            ShowScrollBar(layout.BodyHeight, (int)metrics.EventHeight);
        }
        else
        {
            _scrollBar.Visible = false;
            _scrollBar.Value = 0;
        }
        ListLayout = layout;

        // A new range starts at the top
        var key = $"{Engine.View.Type}|{Engine.ActiveRange.Start:O}";
        if (key != _listScrolledFor)
        {
            _listScrolledFor = key;
            if (_scrollBar.Visible) _scrollBar.Value = 0;
        }
    }

    private void PaintList(Graphics g, GdiDrawing d, ListLayout layout)
    {
        var theme = d.Theme;
        var m = layout.Metrics;
        var state = g.Save();
        g.SetClip(_bodyViewport);
        g.TranslateTransform(_bodyViewport.X, _bodyViewport.Y - ScrollY);
        using var borderPen = new Pen(d.Border);

        if (layout.IsEmpty)
        {
            GdiDrawing.DrawText(g, layout.NoEventsText, Font, GdiDrawing.ToRectangle(layout.NoEventsBounds), d.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            g.Restore(state);
            return;
        }

        var padding = (int)m.Padding;
        foreach (var row in layout.Events)
        {
            var r = GdiDrawing.ToRectangle(row.Bounds);
            g.DrawLine(borderPen, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
            var x = r.X + padding;
            var lineTop = r.Y + (r.Height - d.LineHeight) / 2;
            var tag = d.TryColor(row.BackgroundColor) ?? d.ColorOf(theme.EventBackground);
            using (var brush = new SolidBrush(tag))
            using (var path = GdiDrawing.RoundedRect(new RectangleF(x, lineTop, (float)m.TagWidth * d.Scale, d.LineHeight), 2, 2, 2, 2))
            {
                g.FillPath(brush, path);
            }
            x += (int)Math.Round((m.TagWidth + m.TagGap) * d.Scale);
            var right = r.Right - padding;
            if (row.TimeText.Length > 0)
            {
                var w = GdiDrawing.MeasureText(row.TimeText, Font).Width;
                GdiDrawing.DrawText(g, row.TimeText, Font, new Rectangle(x, lineTop, Math.Min(w, right - x), d.LineHeight), d.Text, TextFormatFlags.Left);
                x += Math.Max(w + padding / 2, (int)(d.FontPixels * 8));
            }
            if (right - x > 4)
            {
                GdiDrawing.DrawText(g, row.Event.Title, Font, new Rectangle(x, lineTop, right - x, d.LineHeight), d.Text, TextFormatFlags.Left);
            }
        }
        using var boldFont = new Font(Font, FontStyle.Bold);
        foreach (var day in layout.Days) PaintListDayHead(g, d, boldFont, borderPen, day, (int)day.Bounds.Y, padding);

        // The heading of the day at the top stays visible (days.css: position sticky), pushed up by the next one
        var scroll = ScrollY;
        if (scroll > 0 && layout.StickyDayAt(scroll) is { } sticky)
        {
            var index = layout.Days.ToList().IndexOf(sticky);
            var y = scroll;
            if (index + 1 < layout.Days.Count)
            {
                y = Math.Min(y, (int)(layout.Days[index + 1].Bounds.Y - m.DayHeadHeight));
            }
            PaintListDayHead(g, d, boldFont, borderPen, sticky, y, padding);
        }
        g.Restore(state);
    }

    private static void PaintListDayHead(Graphics g, GdiDrawing d, Font font, Pen borderPen, ListDayHead day, int y, int padding)
    {
        var theme = d.Theme;
        var r = new Rectangle((int)day.Bounds.X, y, (int)Math.Round(day.Bounds.Width), (int)Math.Round(day.Bounds.Height));
        var fill = d.ColorOf(day.IsHighlighted ? theme.HighlightBackground : day.IsToday ? theme.TodayBackground : theme.Background);
        using (var brush = new SolidBrush(fill)) g.FillRectangle(brush, r);
        g.DrawLine(borderPen, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
        if (y > 0) g.DrawLine(borderPen, r.X, r.Y, r.Right, r.Y);
        var inner = Rectangle.FromLTRB(r.X + padding, r.Y, r.Right - padding, r.Bottom);
        GdiDrawing.DrawText(g, day.Text, font, inner, d.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        GdiDrawing.DrawText(g, day.SideText, font, inner, d.Text, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }
}
