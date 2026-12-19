using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace CalendarUI.Wpf.Views;

/// <summary>
/// The timeline views (timelineDay/Week/Month/Year and resourceTimeline…). Lays out with <see cref="TimelineLayout"/> and
/// draws it: a header that scrolls horizontally with the body, a sidebar with the resource labels that scrolls vertically
/// with it (resource timelines), and the body scrolling in both directions.
/// </summary>
public sealed class TimelineView : CompositeElement
{
    private readonly CalendarEngine _engine;
    private readonly TimelineHeader _header;
    private readonly TimelineSidebar _sidebar;
    private readonly ScrollViewer _scroll;
    private readonly TimelineBody _body;
    private readonly DispatcherTimer _nowTimer;
    private CalendarTheme _theme;
    private CalendarDrawing? _drawing;
    private Size _laidOutSize = Size.Empty;
    private string? _scrolledFor;

    internal TimelineView(CalendarEngine engine, CalendarTheme theme)
    {
        _engine = engine;
        _theme = theme;
        _header = new TimelineHeader(this);
        _sidebar = new TimelineSidebar(this);
        _body = new TimelineBody(this);
        _scroll = new ScrollViewer
        {
            Content = _body,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Focusable = false,
        };
        _scroll.ScrollChanged += (_, _) =>
        {
            _header.InvalidateVisual();
            _sidebar.InvalidateVisual();
            _body.InvalidateVisual();   // the sticky event titles
        };
        AddChild(_header);
        AddChild(_sidebar);
        AddChild(_scroll);
        ClipToBounds = true;
        Focusable = true;

        // The now indicator moves every minute (NowIndicator.svelte follows mainState.now)
        _nowTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
        _nowTimer.Tick += (_, _) =>
        {
            if (_engine.GetOption(CalendarOptionKeys.NowIndicator)) Refresh();
        };
        Loaded += (_, _) => _nowTimer.Start();
        Unloaded += (_, _) => _nowTimer.Stop();
    }

    /// <summary>The current layout; null before the first measure.</summary>
    public TimelineLayout? Layout { get; private set; }

    internal ScrollViewer Scroll => _scroll;

    internal CalendarEngine Engine => _engine;

    /// <summary>The scroll offset of the body (X along the time, Y along the rows).</summary>
    public Vector ScrollOffset
    {
        get => new(_scroll.HorizontalOffset, _scroll.VerticalOffset);
        set
        {
            _scroll.ScrollToHorizontalOffset(value.X);
            _scroll.ScrollToVerticalOffset(value.Y);
            _scroll.UpdateLayout();
        }
    }

    internal TimelineBody Body => _body;

    internal TimelineSidebar Sidebar => _sidebar;

    internal CalendarDrawing Drawing => _drawing ??= new CalendarDrawing(this, _theme) { CustomDraw = CustomDraw };

    /// <summary>Set by the EventCalendar: its CustomDrawEvent handlers.</summary>
    internal Func<EventDrawingEventArgs, bool>? CustomDraw { get; set; }

    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.Escape && _engine.Interaction.Kind != InteractionKind.None)
        {
            _engine.Interaction.Cancel();
            e.Handled = true;
        }
    }

    internal void SetTheme(CalendarTheme theme)
    {
        _theme = theme;
        _drawing = null;
        Refresh();
    }

    internal void Refresh()
    {
        _laidOutSize = Size.Empty;
        InvalidateMeasure();
        InvalidateArrange();
        _header.InvalidateVisual();
        _sidebar.InvalidateVisual();
        _body.InvalidateMeasure();
        _body.InvalidateVisual();
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (ViewFonts.IsFontProperty(e.Property))
        {
            _drawing = null;
            Refresh();
        }
    }

    /// <inheritdoc/>
    protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        _drawing = null;
        Refresh();
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = new Size(double.IsInfinity(availableSize.Width) ? 800 : availableSize.Width,
            double.IsInfinity(availableSize.Height) ? 600 : availableSize.Height);
        EnsureLayout(size);
        var layout = Layout!;
        _header.Measure(new Size(size.Width, layout.HeaderHeight));
        _sidebar.Measure(new Size(layout.SidebarWidth, Math.Max(0, size.Height - layout.HeaderHeight)));
        _scroll.Measure(new Size(Math.Max(0, size.Width - layout.SidebarWidth), Math.Max(0, size.Height - layout.HeaderHeight)));
        return size;
    }

    /// <inheritdoc/>
    protected override Size ArrangeOverride(Size finalSize)
    {
        EnsureLayout(finalSize);
        var layout = Layout!;
        var bodyHeight = Math.Max(0, finalSize.Height - layout.HeaderHeight);
        _header.Arrange(new Rect(0, 0, finalSize.Width, layout.HeaderHeight));
        _sidebar.Arrange(new Rect(0, layout.HeaderHeight, layout.SidebarWidth, bodyHeight));
        _scroll.Arrange(new Rect(layout.SidebarWidth, layout.HeaderHeight, Math.Max(0, finalSize.Width - layout.SidebarWidth), bodyHeight));
        ApplyScrollTime();
        return finalSize;
    }

    private void EnsureLayout(Size size)
    {
        if (Layout != null && _laidOutSize == size) return;
        _laidOutSize = size;
        var d = Drawing;
        Func<string, double> measure = t => d.Measure(t, d.FontSize).WidthIncludingTrailingWhitespace;
        Layout = TimelineLayout.Build(_engine, size.Width, size.Height, d.TimelineMetrics, measure);
        // The WPF scroll bars take room (Avalonia overlays them): the last row fills the height left above the horizontal one
        if (Layout.GridWidth > size.Width - Layout.SidebarWidth + 0.5)
        {
            Layout = TimelineLayout.Build(_engine, size.Width, Math.Max(0, size.Height - SystemParameters.HorizontalScrollBarHeight),
                d.TimelineMetrics, measure);
        }
        _header.InvalidateVisual();
        _sidebar.InvalidateVisual();
        _body.InvalidateMeasure();
        _body.InvalidateVisual();
    }

    /// <summary>Scroll to scrollTime when the view or its dates change (View.svelte scrollToTime).</summary>
    private void ApplyScrollTime()
    {
        var key = $"{_engine.View.Type}|{_engine.ActiveRange.Start:O}|{_engine.GetOption(CalendarOptionKeys.ScrollTime)}";
        if (key == _scrolledFor || Layout == null) return;
        _scrolledFor = key;
        var target = Layout.InitialScrollX;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
        {
            _scroll.ScrollToHorizontalOffset(target);
            _scroll.ScrollToVerticalOffset(0);
        }));
    }

    /// <summary>The background of a day: highlight, today, disabled (days.css).</summary>
    internal static void FillDay(DrawingContext context, CalendarDrawing d, bool highlighted, bool today, bool disabled, Rect r)
    {
        var theme = d.Theme;
        context.FillRectangle(d.Brush(highlighted ? theme.HighlightBackground : today ? theme.TodayBackground : theme.Background), r);
        if (disabled)
        {
            using (context.PushOpacityScope(theme.BackgroundEventOpacity))
            {
                context.FillRectangle(d.Brush(theme.BackgroundEvent), r);
            }
        }
    }
}

/// <summary>The header rows (months, week numbers, days, time slots), moved with the horizontal scroll of the body.</summary>
internal sealed class TimelineHeader : FrameworkElement
{
    private readonly TimelineView _view;

    public TimelineHeader(TimelineView view)
    {
        _view = view;
        ClipToBounds = true;
    }

    protected override void OnRender(DrawingContext context)
    {
        var layout = _view.Layout;
        if (layout == null) return;
        var d = _view.Drawing;
        var theme = d.Theme;
        var sidebar = layout.SidebarWidth;
        var offsetX = sidebar - _view.Scroll.HorizontalOffset;
        context.FillRectangle(d.Brush(theme.Background), new Rect(RenderSize));

        using (context.PushClipScope(new Rect(sidebar, 0, Math.Max(0, RenderSize.Width - sidebar), RenderSize.Height)))
        {
            foreach (var cell in layout.HeaderCells)
            {
                var r = CalendarDrawing.ToRect(cell.Bounds);
                r.Offset(offsetX, 0);
                if (r.Right < sidebar || r.X > RenderSize.Width) continue;
                if (cell.IsHighlighted) context.FillRectangle(d.Brush(theme.HighlightBackground), r);
                if (cell.Kind == TimelineHeaderKind.Slot)
                {
                    var text = d.Text(cell.Text, d.SmallFontSize, r.Width - 6);
                    context.DrawText(text, new Point(r.X + 3, r.Y + (r.Height - 1 - text.Height) / 2));
                }
                else
                {
                    // Long cells keep their text in sight while they scroll (.ec-col-head > * is sticky)
                    var text = d.Text(cell.Text, d.FontSize, r.Width - 6);
                    var visible = new Rect(Math.Max(r.X, sidebar), r.Y, Math.Max(0, Math.Min(r.Right, RenderSize.Width) - Math.Max(r.X, sidebar)), r.Height);
                    var x = visible.Width >= text.Width + 6 ? visible.X + (visible.Width - text.Width) / 2 : r.X + (r.Width - text.Width) / 2;
                    context.DrawText(text, new Point(x, r.Y + (r.Height - 1 - text.Height) / 2));
                }
                if (cell.Bounds.Right < layout.GridWidth - 0.5)
                {
                    context.DrawLine(d.BorderPen, new Point(r.Right - 0.5, r.Y), new Point(r.Right - 0.5, r.Bottom));
                }
                context.DrawLine(d.BorderPen, new Point(r.X, r.Bottom - 0.5), new Point(r.Right, r.Bottom - 0.5));
            }
            if (layout.NowIndicatorX is { } now)
            {
                // The arrow of the now indicator at the bottom of the header (now-indicator.css :before)
                var x = now + offsetX;
                var y = layout.HeaderHeight;
                var arrow = new StreamGeometry();
                using (var g = arrow.Open())
                {
                    g.BeginFigure(new Point(x - 6, y - 7), true, true);
                    g.LineTo(new Point(x + 6, y - 7), false, false);
                    g.LineTo(new Point(x, y - 1), false, false);
                }
                context.DrawGeometry(d.Brush(theme.NowIndicator), null, arrow);
            }
        }
        if (sidebar > 0)
        {
            context.DrawLine(d.BorderPen, new Point(sidebar - 0.5, 0), new Point(sidebar - 0.5, RenderSize.Height));
            context.DrawLine(d.BorderPen, new Point(0, RenderSize.Height - 0.5), new Point(sidebar, RenderSize.Height - 0.5));
        }
    }
}

/// <summary>The resource labels of resource timelines, with the expanders of nested resources; moved with the vertical scroll.</summary>
internal sealed class TimelineSidebar : FrameworkElement
{
    private readonly TimelineView _view;

    public TimelineSidebar(TimelineView view)
    {
        _view = view;
        ClipToBounds = true;
    }

    /// <summary>Click on an expander: expand or collapse the resource (Expander.svelte).</summary>
    internal bool Click(Point p)
    {
        var layout = _view.Layout;
        var row = layout?.ExpanderAt(p.X, p.Y + _view.Scroll.VerticalOffset);
        if (row?.Resource == null) return false;
        _view.Engine.SetResourceExpanded(row.Resource, !row.IsExpanded);
        return true;
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        if (Click(e.GetPosition(this))) e.Handled = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var p = e.GetPosition(this);
        var row = _view.Layout?.ExpanderAt(p.X, p.Y + _view.Scroll.VerticalOffset);
        Cursor = row != null ? Cursors.Hand : null;
        ToolTip = row?.ExpanderToolTip;
    }

    protected override void OnRender(DrawingContext context)
    {
        var layout = _view.Layout;
        if (layout == null || layout.SidebarWidth <= 0) return;
        var d = _view.Drawing;
        var m = layout.Metrics;
        var offsetY = -_view.Scroll.VerticalOffset;
        context.FillRectangle(d.Brush(d.Theme.Background), new Rect(RenderSize));
        foreach (var row in layout.Rows)
        {
            var top = row.Bounds.Y + offsetY;
            if (top + row.Bounds.Height < 0 || top > RenderSize.Height) continue;
            var lineTop = top + (Math.Min(row.Bounds.Height, m.MinRowHeight) - d.LineHeight) / 2;
            if (row.ExpanderBounds is { } e)
            {
                // A small button with "+" or "−" (Expander.svelte, sidebar.css .ec-expander)
                var r = new Rect(e.X + 0.5, e.Y + offsetY + 0.5, e.Width - 1, e.Height - 1);
                context.DrawRoundedRectangle(d.Brush(d.Theme.ButtonBackground), new Pen(d.Brush(d.Theme.ButtonBorder), 1), r, 3, 3);
                var icon = d.Text(row.ExpanderText, d.FontSize, e.Width);
                context.DrawText(icon, new Point(e.X + (e.Width - icon.Width) / 2, e.Y + offsetY + (e.Height - icon.Height) / 2));
            }
            var text = d.Text(row.Label, d.FontSize, layout.SidebarWidth - row.LabelX - m.SidebarPadding);
            context.DrawText(text, new Point(row.LabelX, lineTop));
            if (!row.IsLastRow)
            {
                var y = Math.Round(top + row.Bounds.Height) - 0.5;
                context.DrawLine(d.BorderPen, new Point(0, y), new Point(layout.SidebarWidth, y));
            }
        }
        context.DrawLine(d.BorderPen, new Point(layout.SidebarWidth - 0.5, 0), new Point(layout.SidebarWidth - 0.5, RenderSize.Height));
    }
}

/// <summary>Days, rows, events, selection and the now indicator; inside the scroll viewer.</summary>
internal sealed class TimelineBody : InteractiveSurface
{
    private readonly TimelineView _view;

    public TimelineBody(TimelineView view)
    {
        _view = view;
        ClipToBounds = true;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var layout = _view.Layout;
        return layout == null ? default : new Size(layout.GridWidth, layout.BodyHeight);
    }

    protected override void OnRender(DrawingContext context) => Render(context);

    protected override CalendarEngine Engine => _view.Engine;

    protected override bool VerticalResize => false;

    protected override ScrollViewer? ScrollViewer => _view.Scroll;

    protected override EventTarget? EventAt(Point p) =>
        _view.Layout?.EventAt(p.X, p.Y) is { } box ? new EventTarget(box.Event, box.Bounds, box.Start == box.End) : null;

    protected override DateHit? HitAt(Point p, bool clamp) => _view.Layout?.HitAt(p.X, p.Y, clamp);

    private void Render(DrawingContext context)
    {
        var layout = _view.Layout;
        if (layout == null) return;
        var d = _view.Drawing;
        var theme = d.Theme;
        var width = layout.GridWidth;
        var height = layout.BodyHeight;
        context.FillRectangle(d.Brush(theme.Background), new Rect(0, 0, width, height));

        foreach (var column in layout.Columns)
        {
            TimelineView.FillDay(context, d, column.IsHighlighted, column.IsToday, column.IsDisabled, CalendarDrawing.ToRect(column.Bounds));
        }
        foreach (var x in layout.GridLines)
        {
            var lx = Math.Round(x) - 0.5;
            context.DrawLine(d.BorderPen, new Point(lx, 0), new Point(lx, height));
        }
        foreach (var row in layout.Rows)
        {
            if (row.IsLastRow) continue;
            var y = Math.Round(row.Bounds.Bottom) - 0.5;
            context.DrawLine(d.BorderPen, new Point(0, y), new Point(width, y));
        }

        foreach (var box in layout.BackgroundEvents)
        {
            using (context.PushOpacityScope(theme.BackgroundEventOpacity))
            {
                context.FillRectangle(d.TryBrush(box.BackgroundColor) ?? d.Brush(theme.BackgroundEvent), CalendarDrawing.ToRect(box.Bounds));
            }
        }
        DayGridBody.DrawSelection(context, d, layout.Selection, layout.SelectionColor);
        // The text of events starting left of the view stays in sight (events.css sticky .ec-event-title)
        var textLeft = _view.Scroll.HorizontalOffset + Math.Round(d.FontSize * 0.18);
        foreach (var box in layout.Events)
        {
            var opacity = box.IsGhost ? DayGridBody.GhostOpacity : box.IsPreview ? DayGridBody.PreviewOpacity : box.IsPointer ? 0.35 : 1;
            using (context.PushOpacityScope(opacity))
            {
                DayGridBody.DrawEvent(context, d, CalendarDrawing.ToRect(box.Bounds), box.Event, box.Title, box.TimeText,
                    box.StartClipped, box.EndClipped, box.BackgroundColor, box.TextColor, textLeft);
            }
        }

        if (layout.NowIndicatorX is { } now)
        {
            context.FillRectangle(d.Brush(theme.NowIndicator), new Rect(now - 1, 0, 2, height));
        }
    }
}
