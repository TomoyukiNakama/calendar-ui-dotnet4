using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CalendarUI.WinForms;

/// <summary>The timeline views (timeline… and resourceTimeline…): layout and painting of <see cref="CalendarUI.TimelineLayout"/>.</summary>
public partial class EventCalendarControl
{
    private readonly HScrollBar _hScrollBar = CreateHScrollBar();
    private Rectangle _timelineHeaderBounds;
    private Rectangle _timelineSidebarBounds;
    private string? _timelineScrolledFor;
    private string? _expanderToolTip;

    private static HScrollBar CreateHScrollBar() => new() { Visible = false, TabStop = false };

    /// <summary>The current timeline layout; null in other views or before the first layout.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TimelineLayout? TimelineLayout { get; private set; }

    /// <summary>The horizontal scroll offset of the timeline body, in pixels; 0 in other views.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int ScrollOffsetX
    {
        get => ScrollX;
        set
        {
            if (!_layoutValid) PerformCalendarLayout();
            if (!_hScrollBar.Visible) return;
            _hScrollBar.Value = Math.Max(0, Math.Min(MaxScrollX, value));
        }
    }

    private int ScrollX => _hScrollBar.Visible ? _hScrollBar.Value : 0;

    private int MaxScrollX => Math.Max(0, _hScrollBar.Maximum - _hScrollBar.LargeChange + 1);

    private void InitTimeline()
    {
        _hScrollBar.ValueChanged += (_, _) => Invalidate();
        Controls.Add(_hScrollBar);
    }

    private void LayoutTimeline(GdiDrawing d, Rectangle inner)
    {
        var metrics = TimelineMetrics.FromFont(d.FontPixels, d.LineHeight, d.SmallLineHeight);
        double Measure(string text) => GdiDrawing.MeasureText(text, d.Font).Width;
        var scrollWidth = SystemInformation.VerticalScrollBarWidth;
        var scrollHeight = SystemInformation.HorizontalScrollBarHeight;
        int width = inner.Width, height = inner.Height;
        CalendarUI.TimelineLayout layout = null!;
        bool horizontal = false, vertical = false;
        // The scroll bars take space from the body, which may make the other one necessary
        for (var pass = 0; pass < 3; pass++)
        {
            layout = CalendarUI.TimelineLayout.Build(Engine, width, height, metrics, Measure);
            var bodyWidth = width - layout.SidebarWidth;
            var bodyHeight = height - layout.HeaderHeight;
            var needH = layout.GridWidth > bodyWidth + 0.5;
            var needV = layout.BodyHeight > bodyHeight + 0.5;
            if (needH == horizontal && needV == vertical) break;
            horizontal = needH;
            vertical = needV;
            width = inner.Width - (vertical ? scrollWidth : 0);
            height = inner.Height - (horizontal ? scrollHeight : 0);
        }
        var sidebar = (int)Math.Ceiling(layout.SidebarWidth);
        var header = (int)Math.Ceiling(layout.HeaderHeight);
        _timelineHeaderBounds = new Rectangle(inner.X, inner.Y, width, header);
        _timelineSidebarBounds = new Rectangle(inner.X, inner.Y + header, sidebar, Math.Max(0, height - header));
        _bodyViewport = new Rectangle(inner.X + sidebar, inner.Y + header, Math.Max(0, width - sidebar), Math.Max(0, height - header));
        if (vertical)
        {
            ShowScrollBar(layout.BodyHeight, (int)metrics.EventHeight);
        }
        else
        {
            _scrollBar.Visible = false;
            _scrollBar.Value = 0;
        }
        if (horizontal)
        {
            _hScrollBar.SetBounds(_bodyViewport.X, _bodyViewport.Bottom, _bodyViewport.Width, scrollHeight);
            _hScrollBar.Maximum = (int)Math.Ceiling(layout.GridWidth);
            _hScrollBar.LargeChange = Math.Max(1, _bodyViewport.Width);
            _hScrollBar.SmallChange = Math.Max(1, (int)Engine.GetOption(CalendarOptionKeys.SlotWidth));
            _hScrollBar.Value = Math.Min(_hScrollBar.Value, MaxScrollX);
            _hScrollBar.Visible = true;
        }
        else
        {
            _hScrollBar.Visible = false;
            _hScrollBar.Value = 0;
        }
        TimelineLayout = layout;

        // Scroll to scrollTime when the view or its dates change (View.svelte scrollToTime)
        var key = $"{Engine.View.Type}|{Engine.ActiveRange.Start:O}|{Engine.GetOption(CalendarOptionKeys.ScrollTime)}";
        if (key != _timelineScrolledFor)
        {
            _timelineScrolledFor = key;
            if (_hScrollBar.Visible) _hScrollBar.Value = Math.Max(0, Math.Min(MaxScrollX, (int)Math.Round(layout.InitialScrollX)));
            if (_scrollBar.Visible) _scrollBar.Value = 0;
        }
    }

    private void PaintTimeline(Graphics g, GdiDrawing d, TimelineLayout layout)
    {
        var theme = d.Theme;
        var m = layout.Metrics;
        using var borderPen = new Pen(d.Border);
        var sidebar = _timelineSidebarBounds.Width;
        var scrollX = ScrollX;
        var scrollY = ScrollY;

        // --- header rows, moved with the horizontal scroll
        var state = g.Save();
        var headerClip = Rectangle.FromLTRB(_timelineHeaderBounds.X + sidebar, _timelineHeaderBounds.Y, _timelineHeaderBounds.Right,
            _timelineHeaderBounds.Bottom);
        g.SetClip(headerClip);
        g.TranslateTransform(headerClip.X - scrollX, headerClip.Y);
        foreach (var cell in layout.HeaderCells)
        {
            var r = GdiDrawing.ToRectangle(cell.Bounds);
            if (r.Right < scrollX || r.X > scrollX + headerClip.Width) continue;
            if (cell.IsHighlighted)
            {
                using var brush = new SolidBrush(d.ColorOf(theme.HighlightBackground));
                g.FillRectangle(brush, r);
            }
            if (cell.Kind == TimelineHeaderKind.Slot)
            {
                GdiDrawing.DrawText(g, cell.Text, d.SmallFont, new Rectangle(r.X + 3, r.Y, r.Width - 6, r.Height - 1), d.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
            else
            {
                // Long cells keep their text in sight while they scroll (.ec-col-head > * is sticky)
                var left = Math.Max(r.X, scrollX);
                var right = Math.Min(r.Right, scrollX + headerClip.Width);
                var textWidth = GdiDrawing.MeasureText(cell.Text, Font).Width;
                var visible = right - left >= textWidth + 6 ? Rectangle.FromLTRB(left, r.Y, right, r.Bottom) : r;
                GdiDrawing.DrawText(g, cell.Text, Font, new Rectangle(visible.X + 3, r.Y, visible.Width - 6, r.Height - 1), d.Text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            if (cell.Bounds.Right < layout.GridWidth - 0.5) g.DrawLine(borderPen, r.Right - 1, r.Y, r.Right - 1, r.Bottom);
            g.DrawLine(borderPen, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
        }
        if (layout.NowIndicatorX is { } nowX)
        {
            // The arrow of the now indicator at the bottom of the header (now-indicator.css :before)
            using var brush = new SolidBrush(d.ColorOf(theme.NowIndicator));
            var x = (float)nowX;
            var y = (float)layout.HeaderHeight;
            var s = 6 * d.Scale;
            g.FillPolygon(brush, new[] { new PointF(x - s, y - s - 1), new PointF(x + s, y - s - 1), new PointF(x, y - 1) });
        }
        g.Restore(state);
        if (sidebar > 0)
        {
            var hb = _timelineHeaderBounds;
            g.DrawLine(borderPen, hb.X + sidebar - 1, hb.Y, hb.X + sidebar - 1, hb.Bottom);
            g.DrawLine(borderPen, hb.X, hb.Bottom - 1, hb.X + sidebar, hb.Bottom - 1);
        }

        // --- sidebar: resource labels and expanders, moved with the vertical scroll
        if (sidebar > 0)
        {
            state = g.Save();
            g.SetClip(_timelineSidebarBounds);
            g.TranslateTransform(_timelineSidebarBounds.X, _timelineSidebarBounds.Y - scrollY);
            foreach (var row in layout.Rows)
            {
                var top = (int)Math.Round(row.Bounds.Y);
                var lineHeight = (int)Math.Min(row.Bounds.Height, m.MinRowHeight);
                if (row.ExpanderBounds is { } e)
                {
                    // A small button with "+" or "−" (Expander.svelte, sidebar.css .ec-expander)
                    var r = GdiDrawing.ToRectangle(e);
                    var radius = 3 * d.Scale;
                    using (var path = GdiDrawing.RoundedRect(new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1, r.Height - 1), radius, radius, radius, radius))
                    using (var fill = new SolidBrush(d.ColorOf(theme.ButtonBackground)))
                    using (var pen = new Pen(d.ColorOf(theme.ButtonBorder)))
                    {
                        g.FillPath(fill, path);
                        g.DrawPath(pen, path);
                    }
                    GdiDrawing.DrawText(g, row.ExpanderText, Font, r, d.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                var labelX = (int)row.LabelX;
                GdiDrawing.DrawText(g, row.Label, Font, new Rectangle(labelX, top, sidebar - labelX - (int)m.SidebarPadding, lineHeight),
                    d.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                if (!row.IsLastRow)
                {
                    var y = (int)Math.Round(row.Bounds.Bottom) - 1;
                    g.DrawLine(borderPen, 0, y, sidebar, y);
                }
            }
            g.Restore(state);
            var sb = _timelineSidebarBounds;
            g.DrawLine(borderPen, sb.Right - 1, sb.Y, sb.Right - 1, sb.Bottom);
        }

        // --- body
        state = g.Save();
        g.SetClip(_bodyViewport);
        g.TranslateTransform(_bodyViewport.X - scrollX, _bodyViewport.Y - scrollY);
        var width = (int)Math.Round(layout.GridWidth);
        var height = (int)Math.Round(layout.BodyHeight);
        foreach (var column in layout.Columns)
        {
            var fill = d.ColorOf(column.IsHighlighted ? theme.HighlightBackground : column.IsToday ? theme.TodayBackground : theme.Background);
            if (column.IsDisabled) fill = GdiDrawing.Blend(d.ColorOf(theme.BackgroundEvent), fill, theme.BackgroundEventOpacity);
            using var brush = new SolidBrush(fill);
            g.FillRectangle(brush, GdiDrawing.ToRectangle(column.Bounds));
        }
        g.SmoothingMode = SmoothingMode.None;
        foreach (var line in layout.GridLines)
        {
            var x = (int)Math.Round(line) - 1;
            g.DrawLine(borderPen, x, 0, x, height);
        }
        foreach (var row in layout.Rows)
        {
            if (row.IsLastRow) continue;
            var y = (int)Math.Round(row.Bounds.Bottom) - 1;
            g.DrawLine(borderPen, 0, y, width, y);
        }
        g.SmoothingMode = SmoothingMode.AntiAlias;
        foreach (var box in layout.BackgroundEvents)
        {
            var color = d.TryColor(box.BackgroundColor) ?? d.ColorOf(theme.BackgroundEvent);
            using var brush = new SolidBrush(Color.FromArgb((int)(theme.BackgroundEventOpacity * 255), color));
            g.FillRectangle(brush, GdiDrawing.ToRectangle(box.Bounds));
        }
        PaintSelection(g, d, layout.Selection, layout.SelectionColor);
        // The text of events starting left of the view stays in sight (events.css sticky .ec-event-title)
        var textLeft = scrollX + (int)Math.Round(d.FontPixels * 0.18);
        foreach (var box in layout.Events)
        {
            DrawEvent(g, d, GdiDrawing.ToRectangle(box.Bounds), box.Event, box.Title, box.TimeText, box.StartClipped, box.EndClipped,
                box.BackgroundColor, box.TextColor, OpacityOf(box.IsGhost, box.IsPreview, box.IsPointer), textLeft);
        }
        if (layout.NowIndicatorX is { } now)
        {
            using var brush = new SolidBrush(d.ColorOf(theme.NowIndicator));
            g.FillRectangle(brush, (float)now - 1, 0, 2, height);
        }
        g.Restore(state);
    }

    /// <summary>A click on the expander of a nested resource in the sidebar: expand or collapse it; true when handled.</summary>
    private bool TimelineSidebarClick(Point p)
    {
        if (TimelineLayout is not { } layout || !_timelineSidebarBounds.Contains(p)) return false;
        var row = layout.ExpanderAt(p.X - _timelineSidebarBounds.X, p.Y - _timelineSidebarBounds.Y + ScrollY);
        if (row?.Resource == null) return false;
        Engine.SetResourceExpanded(row.Resource, !row.IsExpanded);
        return true;
    }

    /// <summary>The row whose expander is under a client point, null elsewhere.</summary>
    private TimelineRow? TimelineExpanderAt(Point p) =>
        TimelineLayout is { } layout && _timelineSidebarBounds.Contains(p)
            ? layout.ExpanderAt(p.X - _timelineSidebarBounds.X, p.Y - _timelineSidebarBounds.Y + ScrollY)
            : null;
}
