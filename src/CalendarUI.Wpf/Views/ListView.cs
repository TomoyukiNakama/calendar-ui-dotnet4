using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CalendarUI.Wpf.Views;

/// <summary>
/// The list views (listDay/Week/Month/Year). Lays out with <see cref="ListLayout"/> and draws day headings
/// (sticky at the top while scrolling) and event rows, or the "no events" text (plugins/list).
/// </summary>
public sealed class ListView : CompositeElement
{
    private readonly CalendarEngine _engine;
    private readonly ScrollViewer _scroll;
    private readonly ListBody _body;
    private CalendarTheme _theme;
    private CalendarDrawing? _drawing;
    private Size _laidOutSize = Size.Empty;
    private string? _scrolledFor;

    internal ListView(CalendarEngine engine, CalendarTheme theme)
    {
        _engine = engine;
        _theme = theme;
        _body = new ListBody(this);
        _scroll = new ScrollViewer
        {
            Content = _body,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Focusable = false,
        };
        _scroll.ScrollChanged += (_, _) => _body.InvalidateVisual();
        AddChild(_scroll);
        ClipToBounds = true;
        Focusable = true;
    }

    /// <summary>The current layout; null before the first measure.</summary>
    public ListLayout? Layout { get; private set; }

    /// <summary>The vertical scroll offset of the list, in device-independent pixels.</summary>
    public double ScrollOffset
    {
        get => _scroll.VerticalOffset;
        set
        {
            _scroll.ScrollToVerticalOffset(value);
            _scroll.UpdateLayout();
        }
    }

    internal ListBody Body => _body;

    internal CalendarDrawing Drawing => _drawing ??= new CalendarDrawing(this, _theme) { CustomDraw = CustomDraw };

    /// <summary>Set by the EventCalendar: its CustomDrawEvent handlers.</summary>
    internal Func<EventDrawingEventArgs, bool>? CustomDraw { get; set; }

    internal CalendarEngine Engine => _engine;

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
        _scroll.Measure(new Size(width, height));
        return new Size(width, height);
    }

    /// <inheritdoc/>
    protected override Size ArrangeOverride(Size finalSize)
    {
        EnsureLayout(finalSize);
        _scroll.Arrange(new Rect(finalSize));
        // A new range starts at the top
        var key = $"{_engine.View.Type}|{_engine.ActiveRange.Start:O}";
        if (key != _scrolledFor)
        {
            _scrolledFor = key;
            _scroll.ScrollToVerticalOffset(0);
        }
        return finalSize;
    }

    private void EnsureLayout(Size size)
    {
        if (Layout != null && _laidOutSize == size) return;
        _laidOutSize = size;
        Layout = ListLayout.Build(_engine, size.Width, Drawing.ListMetrics);
        // The WPF scroll bar takes room (Avalonia overlays it): lay out narrower when the list scrolls
        if (Layout.BodyHeight > size.Height + 0.5)
        {
            Layout = ListLayout.Build(_engine, Math.Max(0, size.Width - ViewFonts.ScrollBarWidth), Drawing.ListMetrics);
        }
        _body.InvalidateMeasure();
        _body.InvalidateVisual();
    }
}

/// <summary>Headings and rows inside the scroll viewer.</summary>
internal sealed class ListBody : FrameworkElement
{
    private readonly ListView _view;

    public ListBody(ListView view)
    {
        _view = view;
        ClipToBounds = true;
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var layout = _view.Layout;
        return layout == null ? default : new Size(layout.Width, layout.BodyHeight);
    }

    protected override void OnRender(DrawingContext context)
    {
        var layout = _view.Layout;
        if (layout == null) return;
        var d = _view.Drawing;
        var theme = d.Theme;
        var m = layout.Metrics;
        context.FillRectangle(d.Brush(theme.Background), new Rect(0, 0, layout.Width, Math.Max(layout.BodyHeight, RenderSize.Height)));

        if (layout.IsEmpty)
        {
            var r = CalendarDrawing.ToRect(layout.NoEventsBounds);
            var text = d.Text(layout.NoEventsText, d.FontSize, r.Width - 2 * m.Padding);
            context.DrawText(text, new Point(r.X + (r.Width - text.Width) / 2, r.Y + (r.Height - text.Height) / 2));
            return;
        }

        foreach (var row in layout.Events)
        {
            var r = CalendarDrawing.ToRect(row.Bounds);
            context.DrawLine(d.BorderPen, new Point(r.X, r.Bottom - 0.5), new Point(r.Right, r.Bottom - 0.5));
            var x = r.X + m.Padding;
            var tag = d.TryBrush(row.BackgroundColor) ?? d.Brush(theme.EventBackground);
            var lineTop = r.Y + (r.Height - d.LineHeight) / 2;
            context.DrawRoundedRectangle(tag, null, new Rect(x, lineTop, m.TagWidth, d.LineHeight), 2, 2);
            x += m.TagWidth + m.TagGap;
            var available = r.Right - m.Padding - x;
            if (row.TimeText.Length > 0)
            {
                var time = d.Text(row.TimeText, d.FontSize, available);
                context.DrawText(time, new Point(x, lineTop));
                var shift = Math.Max(time.WidthIncludingTrailingWhitespace + m.Padding / 2, d.FontSize * 8);
                x += shift;
                available -= shift;
            }
            if (available > 4)
            {
                context.DrawText(d.Text(row.Title, d.FontSize, available), new Point(x, lineTop));
            }
        }

        foreach (var day in layout.Days) DrawDayHead(context, d, day, day.Bounds.Y);

        // The heading of the day at the top stays visible (days.css: position sticky)
        var scroll = _view.ScrollOffset;
        if (scroll > 0 && layout.StickyDayAt(scroll) is { } sticky)
        {
            // Pushed up by the next heading
            var next = NextDay(layout.Days, sticky);
            var y = scroll;
            if (next != null && next.Bounds.Y - m.DayHeadHeight < y) y = next.Bounds.Y - m.DayHeadHeight;
            DrawDayHead(context, d, sticky, y);
        }
    }

    private static ListDayHead? NextDay(IReadOnlyList<ListDayHead> days, ListDayHead day)
    {
        for (var i = 0; i < days.Count - 1; i++)
        {
            if (ReferenceEquals(days[i], day)) return days[i + 1];
        }
        return null;
    }

    private static void DrawDayHead(DrawingContext context, CalendarDrawing d, ListDayHead day, double y)
    {
        var theme = d.Theme;
        var r = new Rect(day.Bounds.X, y, day.Bounds.Width, day.Bounds.Height);
        var background = day.IsHighlighted ? theme.HighlightBackground : day.IsToday ? theme.TodayBackground : theme.Background;
        context.FillRectangle(d.Brush(theme.Background), r);
        context.FillRectangle(d.Brush(background), r);
        context.DrawLine(d.BorderPen, new Point(r.X, r.Bottom - 0.5), new Point(r.Right, r.Bottom - 0.5));
        if (y > 0) context.DrawLine(d.BorderPen, new Point(r.X, r.Y + 0.5), new Point(r.Right, r.Y + 0.5));
        var padding = Math.Round(d.FontSize * 1.5);
        var side = d.Text(day.SideText, d.FontSize, r.Width / 2 - padding, null, FontWeights.SemiBold);
        var text = d.Text(day.Text, d.FontSize, r.Width / 2 - padding, null, FontWeights.SemiBold);
        var top = r.Y + (r.Height - text.Height) / 2;
        context.DrawText(text, new Point(r.X + padding, top));
        context.DrawText(side, new Point(r.Right - padding - side.Width, top));
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        if (Click(e.GetPosition(this))) e.Handled = true;
    }

    /// <summary>A click on a row (eventClick) or on the "no events" text (noEventsClick); true when handled.</summary>
    internal bool Click(Point p)
    {
        var layout = _view.Layout;
        if (layout == null) return false;
        if (layout.EventAt(p.X, p.Y) is { } row)
        {
            _view.Engine.Interaction.ClickEvent(row.Event);
            return true;
        }
        return layout.ClickNoEvents(p.X, p.Y);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var p = e.GetPosition(this);
        var row = _view.Layout?.EventAt(p.X, p.Y);
        _view.Engine.Interaction.HoverEvent(row?.Event);
        Cursor = row != null ? Cursors.Hand : null;
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        _view.Engine.Interaction.HoverEvent(null);
    }
}
