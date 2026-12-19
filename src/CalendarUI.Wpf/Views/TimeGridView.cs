using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace CalendarUI.Wpf.Views;

/// <summary>
/// The time grid views (timeGridWeek/Day). Lays out with <see cref="TimeGridLayout"/> and draws it: a fixed header
/// with the all-day row, and a scrolling body with the time labels, slot lines, events and the now indicator.
/// </summary>
public sealed class TimeGridView : CompositeElement
{
    private readonly CalendarEngine _engine;
    private readonly TimeGridHeader _header;
    private readonly ScrollViewer _scroll;
    private readonly TimeGridBody _body;
    private readonly DispatcherTimer _nowTimer;
    private CalendarTheme _theme;
    private CalendarDrawing? _drawing;
    private Size _laidOutSize = Size.Empty;
    private string? _scrolledFor;

    internal TimeGridView(CalendarEngine engine, CalendarTheme theme)
    {
        _engine = engine;
        _theme = theme;
        _header = new TimeGridHeader(this);
        _body = new TimeGridBody(this);
        _scroll = new ScrollViewer
        {
            Content = _body,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Focusable = false,
        };
        AddChild(_header);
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
    public TimeGridLayout? Layout { get; private set; }

    internal ScrollViewer Scroll => _scroll;

    internal TimeGridHeader Header => _header;

    internal TimeGridBody Body => _body;

    internal CalendarEngine Engine => _engine;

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

    /// <summary>The vertical scroll offset of the body.</summary>
    public double ScrollOffset
    {
        get => _scroll.VerticalOffset;
        set
        {
            _scroll.ScrollToVerticalOffset(value);
            _scroll.UpdateLayout();
        }
    }

    internal CalendarDrawing Drawing => _drawing ??= new CalendarDrawing(this, _theme) { CustomDraw = CustomDraw };

    /// <summary>Set by the EventCalendar: its CustomDrawEvent handlers.</summary>
    internal Func<EventDrawingEventArgs, bool>? CustomDraw { get; set; }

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
        _header.InvalidateMeasure();
        _header.InvalidateVisual();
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
        var width = double.IsInfinity(availableSize.Width) ? 800 : availableSize.Width;
        var height = double.IsInfinity(availableSize.Height) ? 600 : availableSize.Height;
        EnsureLayout(new Size(width, height));
        var fixedHeight = Layout!.FixedHeight;
        _header.Measure(new Size(width, fixedHeight));
        _scroll.Measure(new Size(width, Math.Max(0, height - fixedHeight)));
        return new Size(width, height);
    }

    /// <inheritdoc/>
    protected override Size ArrangeOverride(Size finalSize)
    {
        EnsureLayout(finalSize);
        var fixedHeight = Layout!.FixedHeight;
        _header.Arrange(new Rect(0, 0, finalSize.Width, fixedHeight));
        _scroll.Arrange(new Rect(0, fixedHeight, finalSize.Width, Math.Max(0, finalSize.Height - fixedHeight)));
        ApplyScrollTime();
        return finalSize;
    }

    private void EnsureLayout(Size size)
    {
        if (Layout != null && _laidOutSize == size) return;
        _laidOutSize = size;
        var d = Drawing;
        Func<string, double> measure = t => d.Measure(t, d.FontSize).WidthIncludingTrailingWhitespace;
        Layout = TimeGridLayout.Build(_engine, size.Width, d.TimeMetrics, measure);
        // The WPF scroll bar takes room (Avalonia overlays it): lay out narrower when the body scrolls
        if (Layout.BodyHeight > size.Height - Layout.FixedHeight + 0.5)
        {
            Layout = TimeGridLayout.Build(_engine, Math.Max(0, size.Width - ViewFonts.ScrollBarWidth), d.TimeMetrics, measure);
        }
        _header.InvalidateMeasure();
        _header.InvalidateVisual();
        _body.InvalidateMeasure();
        _body.InvalidateVisual();
    }

    /// <summary>Scroll to scrollTime when the view or its dates change (View.svelte $effect on scrollTime and viewDates).</summary>
    private void ApplyScrollTime()
    {
        var key = $"{_engine.View.Type}|{_engine.ActiveRange.Start:O}|{_engine.GetOption(CalendarOptionKeys.ScrollTime)}";
        if (key == _scrolledFor || Layout == null) return;
        _scrolledFor = key;
        var target = Layout.InitialScrollY;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => _scroll.ScrollToVerticalOffset(target)));
    }
}

/// <summary>The weekday header and the all-day row.</summary>
internal sealed class TimeGridHeader : InteractiveSurface
{
    private readonly TimeGridView _view;

    protected override CalendarEngine Engine => _view.Engine;

    protected override bool VerticalResize => false;

    protected override EventTarget? EventAt(Point p) =>
        _view.Layout?.AllDayEventAt(p.X, p.Y) is { } box ? new EventTarget(box.Event, box.Bounds, box.Start == box.End) : null;

    protected override DateHit? HitAt(Point p, bool clamp)
    {
        var layout = _view.Layout;
        if (layout == null || !clamp && p.Y < layout.AllDayBounds.Y) return null;
        return layout.AllDayHitAt(p.X, clamp);
    }

    public TimeGridHeader(TimeGridView view)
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
        var m = layout.Metrics;
        var size = RenderSize;
        context.FillRectangle(d.Brush(theme.Background), new Rect(size));

        // Sidebar
        context.DrawLine(d.BorderPen, new Point(layout.SidebarWidth - 0.5, 0), new Point(layout.SidebarWidth - 0.5, size.Height));
        context.DrawLine(d.BorderPen, new Point(0, layout.HeaderHeight - 0.5), new Point(size.Width, layout.HeaderHeight - 0.5));

        foreach (var cell in layout.HeaderCells)
        {
            var r = CalendarDrawing.ToRect(cell.Bounds);
            var text = d.Text(cell.Text, d.FontSize, r.Width - 6);
            context.DrawText(text, new Point(r.X + (r.Width - text.Width) / 2, r.Y + (r.Height - 1 - text.Height) / 2));
            if (r.Right < layout.Width - 0.5)
            {
                context.DrawLine(d.BorderPen, new Point(r.Right - 0.5, r.Y), new Point(r.Right - 0.5, r.Bottom));
            }
            if (r.Bottom < layout.HeaderHeight - 0.5)
            {
                context.DrawLine(d.BorderPen, new Point(r.X, r.Bottom - 0.5), new Point(r.Right, r.Bottom - 0.5));
            }
        }

        if (!layout.HasAllDay) return;
        var allDay = CalendarDrawing.ToRect(layout.AllDayBounds);
        foreach (var column in layout.DayColumns)
        {
            var r = new Rect(column.Bounds.X, allDay.Y, column.Bounds.Width, Math.Max(0, allDay.Height - 1));
            TimeGridBody.FillDay(context, d, column, r);
            if (!column.IsLastColumn) context.DrawLine(d.BorderPen, new Point(r.Right - 0.5, r.Y), new Point(r.Right - 0.5, r.Bottom));
        }
        var label = d.Text(layout.AllDayText, d.FontSize, layout.SidebarWidth - 2 * m.SidebarPadding);
        context.DrawText(label, new Point(layout.SidebarWidth - m.SidebarPadding - 1 - label.Width, allDay.Y + m.EventColumnGap));
        context.DrawLine(d.BorderPen, new Point(0, allDay.Bottom - 0.5), new Point(size.Width, allDay.Bottom - 0.5));

        foreach (var box in layout.AllDayBackgroundEvents)
        {
            using (context.PushOpacityScope(theme.BackgroundEventOpacity))
            {
                context.FillRectangle(d.TryBrush(box.BackgroundColor) ?? d.Brush(theme.BackgroundEvent), CalendarDrawing.ToRect(box.Bounds));
            }
        }
        DayGridBody.DrawSelection(context, d, layout.AllDaySelection, layout.SelectionColor);
        foreach (var box in layout.AllDayEvents)
        {
            using (context.PushOpacityScope(box.IsGhost ? DayGridBody.GhostOpacity : box.IsPreview ? DayGridBody.PreviewOpacity : 1))
            {
                DayGridBody.DrawEvent(context, d, CalendarDrawing.ToRect(box.Bounds), box.Event, box.Title, box.TimeText,
                    box.StartClipped, box.EndClipped, box.BackgroundColor, box.TextColor);
            }
        }
    }
}

/// <summary>Sidebar labels, slot lines, day columns, events and the now indicator; inside the scroll viewer.</summary>
internal sealed class TimeGridBody : InteractiveSurface
{
    private static readonly DashStyle Dotted = CalendarDrawing.Freeze(new DashStyle(new double[] { 1, 2 }, 0));
    private readonly TimeGridView _view;

    public TimeGridBody(TimeGridView view)
    {
        _view = view;
        ClipToBounds = true;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var layout = _view.Layout;
        return layout == null ? default : new Size(layout.Width, layout.BodyHeight);
    }

    protected override CalendarEngine Engine => _view.Engine;

    protected override bool VerticalResize => true;

    protected override ScrollViewer? ScrollViewer => _view.Scroll;

    protected override EventTarget? EventAt(Point p) =>
        _view.Layout?.EventAt(p.X, p.Y) is { } box ? new EventTarget(box.Event, box.Bounds, box.Start == box.End) : null;

    protected override DateHit? HitAt(Point p, bool clamp) => _view.Layout?.HitAt(p.X, p.Y, clamp);

    /// <summary>The background of a day: highlight, today, disabled (days.css).</summary>
    internal static void FillDay(DrawingContext context, CalendarDrawing d, TimeGridColumn column, Rect r)
    {
        var theme = d.Theme;
        var background = column.IsHighlighted ? theme.HighlightBackground : column.IsToday ? theme.TodayBackground : theme.Background;
        context.FillRectangle(d.Brush(background), r);
        if (column.IsDisabled)
        {
            using (context.PushOpacityScope(theme.BackgroundEventOpacity))
            {
                context.FillRectangle(d.Brush(theme.BackgroundEvent), r);
            }
        }
    }

    protected override void OnRender(DrawingContext context)
    {
        var layout = _view.Layout;
        if (layout == null) return;
        var d = _view.Drawing;
        var theme = d.Theme;
        var m = layout.Metrics;
        var width = layout.Width;
        context.FillRectangle(d.Brush(theme.Background), new Rect(0, 0, width, layout.BodyHeight));

        foreach (var column in layout.DayColumns)
        {
            var r = CalendarDrawing.ToRect(column.Bounds);
            FillDay(context, d, column, r);
            if (!column.IsLastColumn) context.DrawLine(d.BorderPen, new Point(r.Right - 0.5, 0), new Point(r.Right - 0.5, r.Bottom));
        }

        // Lines: solid at the labels, dotted between (SlotLines.svelte); across the columns only
        var dottedPen = CalendarDrawing.Freeze(new Pen(d.BorderPen.Brush, 1) { DashStyle = Dotted });
        foreach (var line in layout.SlotLines)
        {
            var y = Math.Round(line.Y) - 0.5;
            context.DrawLine(line.IsMajor ? d.BorderPen : dottedPen, new Point(layout.SidebarWidth, y), new Point(width, y));
        }

        // Sidebar
        context.DrawLine(d.BorderPen, new Point(layout.SidebarWidth - 0.5, 0), new Point(layout.SidebarWidth - 0.5, layout.BodyHeight));
        foreach (var label in layout.SlotLabels)
        {
            var text = d.Text(label.Text, d.FontSize, layout.SidebarWidth - 2 * m.SidebarPadding);
            context.DrawText(text, new Point(layout.SidebarWidth - m.SidebarPadding - 1 - text.Width, label.Y - text.Height / 2));
        }

        foreach (var box in layout.BackgroundEvents)
        {
            using (context.PushOpacityScope(theme.BackgroundEventOpacity))
            {
                context.FillRectangle(d.TryBrush(box.BackgroundColor) ?? d.Brush(theme.BackgroundEvent), CalendarDrawing.ToRect(box.Bounds));
            }
        }

        DayGridBody.DrawSelection(context, d, layout.Selection, layout.SelectionColor);
        foreach (var box in layout.Events)
        {
            var opacity = box.IsGhost ? DayGridBody.GhostOpacity : box.IsPreview ? DayGridBody.PreviewOpacity : box.IsPointer ? 0.35 : 1;
            using (context.PushOpacityScope(opacity))
            {
                DrawTimedEvent(context, d, CalendarDrawing.ToRect(box.Bounds), box);
            }
        }

        foreach (var now in layout.NowIndicators)
        {
            var brush = d.Brush(theme.NowIndicator);
            context.FillRectangle(brush, new Rect(now.X, now.Y - 1, now.Width, 2));
            context.DrawEllipse(brush, null, new Point(now.X, now.Y), 6, 6);
        }
    }

    /// <summary>A timed event: the time on the first line, the title below (events.css .ec-time-grid).</summary>
    private static void DrawTimedEvent(DrawingContext context, CalendarDrawing d, Rect r, TimeGridEventBox box)
    {
        if (r.Width <= 0 || r.Height <= 0) return;
        var theme = d.Theme;
        var background = d.TryBrush(box.BackgroundColor) ?? d.Brush(theme.EventBackground);
        var foreground = d.TryBrush(box.TextColor) ?? d.Brush(theme.EventText);
        if (d.CustomDraw?.Invoke(new EventDrawingEventArgs(context, r, box.Event, box.Title, box.TimeText, background, foreground, true)) == true)
        {
            return;
        }
        // Overlapping events are separated by a thin line of the background (box-shadow in events.css)
        var pen = box.GroupColumns > 1 ? new Pen(d.Brush(theme.Background), 1) : null;
        context.DrawRoundedRectangle(background, pen, r, CalendarDrawing.EventCorners(false, false));
        using (context.PushClipScope(r))
        {
            var x = r.X + 2;
            var y = r.Y + 1;
            var available = r.Width - 4;
            var lineHeight = d.SmallLineHeight;
            if (box.TimeText.Length > 0)
            {
                var time = d.Text(box.TimeText, d.SmallFontSize, available, foreground);
                context.DrawText(time, new Point(x, y));
                if (r.Height < 2 * lineHeight + 2)
                {
                    // One line only: the title follows the time
                    var after = time.WidthIncludingTrailingWhitespace + 4;
                    if (available - after > 4)
                    {
                        context.DrawText(d.Text(box.Title, d.SmallFontSize, available - after, foreground), new Point(x + after, y));
                    }
                    return;
                }
                y += lineHeight;
            }
            if (box.Title.Length > 0)
            {
                var title = d.WrappedText(box.Title, d.SmallFontSize, available, r.Bottom - y, foreground);
                context.DrawText(title, new Point(x, y));
            }
        }
    }
}
