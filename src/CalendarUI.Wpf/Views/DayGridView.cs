using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CalendarUI.Wpf.Views;

/// <summary>
/// The day grid views (dayGridMonth/Week/Day). Lays out with <see cref="DayGridLayout"/> and draws it:
/// a fixed weekday header, a scrollable body and the "+N more" popup (plugins/day-grid).
/// </summary>
public sealed class DayGridView : CompositeElement
{
    private readonly CalendarEngine _engine;
    private readonly DayGridHeader _header;
    private readonly ScrollViewer _scroll;
    private readonly DayGridBody _body;
    private readonly DayGridPopup _popup;
    private CalendarTheme _theme;
    private CalendarDrawing? _drawing;
    private Size _laidOutSize;

    internal DayGridView(CalendarEngine engine, CalendarTheme theme)
    {
        _engine = engine;
        _theme = theme;
        _header = new DayGridHeader(this);
        _body = new DayGridBody(this);
        _scroll = new ScrollViewer
        {
            Content = _body,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Focusable = false,
        };
        _scroll.ScrollChanged += (_, _) => InvalidateArrange();   // the popup follows its day
        _popup = new DayGridPopup(this) { Visibility = Visibility.Collapsed };
        AddChild(_header);
        AddChild(_scroll);
        AddChild(_popup);
        ClipToBounds = true;
        Focusable = true;
    }

    /// <summary>The current layout; null before the first measure.</summary>
    public DayGridLayout? Layout { get; private set; }

    internal ScrollViewer Scroll => _scroll;

    internal DayGridBody Body => _body;

    internal CalendarDrawing Drawing => _drawing ??= new CalendarDrawing(this, _theme) { CustomDraw = CustomDraw };

    /// <summary>Set by the EventCalendar: its CustomDrawEvent handlers.</summary>
    internal Func<EventDrawingEventArgs, bool>? CustomDraw { get; set; }

    internal CalendarEngine Engine => _engine;

    /// <summary>The cell whose "+N more" popup is open.</summary>
    public DateTime? PopupDate { get; private set; }

    internal void SetTheme(CalendarTheme theme)
    {
        _theme = theme;
        _drawing = null;
        Refresh();
    }

    /// <summary>Lay out again after a change of the engine state.</summary>
    internal void Refresh()
    {
        _laidOutSize = default;
        InvalidateMeasure();
        InvalidateArrange();
        _header.InvalidateVisual();
        _body.InvalidateMeasure();
        _body.InvalidateVisual();
        _popup.InvalidateVisual();
    }

    internal void OpenPopup(DayGridCell cell)
    {
        PopupDate = cell.Date;
        _popup.Visibility = Visibility.Visible;
        InvalidateMeasure();
        InvalidateArrange();
        _popup.InvalidateVisual();
    }

    internal void ClosePopup()
    {
        if (PopupDate == null) return;
        PopupDate = null;
        _popup.Visibility = Visibility.Collapsed;
    }

    internal DayGridCell? PopupCell =>
        PopupDate is { } date ? Layout?.Cells.FirstOrDefault(c => c.Date == date) : null;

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
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key != Key.Escape) return;
        if (_engine.Interaction.Kind != InteractionKind.None)
        {
            _engine.Interaction.Cancel();
            e.Handled = true;
        }
        else if (PopupDate != null)
        {
            ClosePopup();
            e.Handled = true;
        }
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize)
    {
        var width = double.IsInfinity(availableSize.Width) ? 800 : availableSize.Width;
        var height = double.IsInfinity(availableSize.Height) ? 600 : availableSize.Height;
        EnsureLayout(new Size(width, height));
        var headerHeight = Drawing.Metrics.HeaderHeight;
        _header.Measure(new Size(width, headerHeight));
        _body.InvalidateMeasure();
        _scroll.Measure(new Size(width, Math.Max(0, height - headerHeight)));
        _popup.Measure(new Size(width, height));
        return new Size(width, height);
    }

    /// <inheritdoc/>
    protected override Size ArrangeOverride(Size finalSize)
    {
        EnsureLayout(finalSize);
        var headerHeight = Drawing.Metrics.HeaderHeight;
        _header.Arrange(new Rect(0, 0, finalSize.Width, headerHeight));
        _scroll.Arrange(new Rect(0, headerHeight, finalSize.Width, Math.Max(0, finalSize.Height - headerHeight)));
        _popup.Arrange(PopupBounds(finalSize, headerHeight));
        return finalSize;
    }

    private void EnsureLayout(Size size)
    {
        if (Layout != null && _laidOutSize == size) return;
        _laidOutSize = size;
        var metrics = Drawing.Metrics;
        var bodyHeight = Math.Max(0, size.Height - metrics.HeaderHeight);
        Layout = DayGridLayout.Build(_engine, size.Width, bodyHeight, metrics);
        // The WPF scroll bar takes room (Avalonia overlays it): lay out narrower when the rows scroll
        if (Layout.BodyHeight > bodyHeight + 0.5)
        {
            Layout = DayGridLayout.Build(_engine, Math.Max(0, size.Width - ViewFonts.ScrollBarWidth), bodyHeight, metrics);
        }
        if (PopupDate != null && PopupCell == null) ClosePopup();
        _header.InvalidateVisual();
        _body.InvalidateMeasure();
        _body.InvalidateVisual();
        _popup.InvalidateVisual();
    }

    /// <summary>Centered over the day, kept inside the grid (Popup.svelte position()).</summary>
    private Rect PopupBounds(Size size, double headerHeight)
    {
        if (PopupCell is not { } cell || Layout == null) return default;
        var desired = _popup.DesiredHeight(Layout, cell);
        var gridTop = headerHeight;
        var gridHeight = Math.Max(0, size.Height - headerHeight);
        var width = Math.Min(size.Width, Math.Max(cell.Bounds.Width * 1.1, 220));
        var height = Math.Min(gridHeight, desired);
        var cellTop = gridTop + cell.Bounds.Y - _scroll.VerticalOffset;
        var x = cell.Bounds.X + (cell.Bounds.Width - width) / 2;
        var y = cellTop + (cell.Bounds.Height - height) / 2;
        x = Math.Max(0, Math.Min(x, size.Width - width));
        y = Math.Max(gridTop, Math.Min(y, gridTop + gridHeight - height));
        return new Rect(x, y, width, height);
    }
}

/// <summary>The weekday header row.</summary>
internal sealed class DayGridHeader : FrameworkElement
{
    private readonly DayGridView _view;

    public DayGridHeader(DayGridView view) => _view = view;

    protected override void OnRender(DrawingContext context)
    {
        var layout = _view.Layout;
        if (layout == null) return;
        var d = _view.Drawing;
        var theme = d.Theme;
        context.FillRectangle(d.Brush(theme.Background), new Rect(RenderSize));
        foreach (var cell in layout.HeaderCells)
        {
            var r = CalendarDrawing.ToRect(cell.Bounds);
            if (cell.IsToday) context.FillRectangle(d.Brush(theme.TodayBackground), r);
            var text = d.Text(cell.Text, d.FontSize, r.Width - 6);
            context.DrawText(text, new Point(r.X + (r.Width - text.Width) / 2, r.Y + (r.Height - 1 - text.Height) / 2));
            context.DrawLine(d.BorderPen, new Point(r.X, r.Bottom - 0.5), new Point(r.Right, r.Bottom - 0.5));
            if (cell != layout.HeaderCells[layout.HeaderCells.Count - 1])
            {
                context.DrawLine(d.BorderPen, new Point(r.Right - 0.5, r.Y), new Point(r.Right - 0.5, r.Bottom));
            }
        }
    }
}

/// <summary>The cells and events; as tall as all rows, inside the scroll viewer.</summary>
internal sealed class DayGridBody : InteractiveSurface
{
    private readonly DayGridView _view;

    public DayGridBody(DayGridView view)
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
        var pad = m.EventColumnGap;

        // Cells (BaseDay, Day.svelte, days.css)
        foreach (var cell in layout.Cells)
        {
            var r = CalendarDrawing.ToRect(cell.Bounds);
            var background = cell.IsHighlighted ? theme.HighlightBackground : cell.IsToday ? theme.TodayBackground : theme.Background;
            context.FillRectangle(d.Brush(background), r);
            if (!cell.IsLastColumn) context.DrawLine(d.BorderPen, new Point(r.Right - 0.5, r.Y), new Point(r.Right - 0.5, r.Bottom));
            if (!cell.IsLastRow) context.DrawLine(d.BorderPen, new Point(r.X, r.Bottom - 0.5), new Point(r.Right, r.Bottom - 0.5));

            // Day head: the number on the end side, the week number on the start side
            var dayText = d.Text(cell.DayText, d.FontSize, r.Width - 2 * pad);
            using (context.PushOpacityScope(cell.IsOtherMonth ? theme.OtherMonthOpacity : 1))
            {
                context.DrawText(dayText, new Point(r.Right - pad - dayText.Width, r.Y + (m.DayHeadHeight - dayText.Height) / 2));
            }
            if (cell.WeekNumberText != null)
            {
                var week = d.Text(cell.WeekNumberText, d.SmallFontSize, r.Width / 2, d.Brush(theme.ButtonActiveBorder));
                context.DrawText(week, new Point(r.X + pad, r.Y + (m.DayHeadHeight - week.Height) / 2));
            }
            if (cell.IsDisabled)
            {
                using (context.PushOpacityScope(theme.BackgroundEventOpacity))
                {
                    context.FillRectangle(d.Brush(theme.BackgroundEvent), r);
                }
            }
        }

        // Background events
        foreach (var box in layout.BackgroundEvents)
        {
            using (context.PushOpacityScope(theme.BackgroundEventOpacity))
            {
                context.FillRectangle(d.TryBrush(box.BackgroundColor) ?? d.Brush(theme.BackgroundEvent), CalendarDrawing.ToRect(box.Bounds));
            }
        }

        // Selection (a translucent preview event over the days)
        DrawSelection(context, d, layout.Selection, layout.SelectionColor);

        // Event bars (BaseEvent.svelte, events.css): the ghost faded, the preview on top
        foreach (var box in layout.Events)
        {
            if (box.IsHidden) continue;
            using (context.PushOpacityScope(box.IsGhost ? GhostOpacity : box.IsPreview ? PreviewOpacity : 1))
            {
                DrawEvent(context, d, CalendarDrawing.ToRect(box.Bounds), box.Event, box.Title, box.TimeText,
                    box.StartClipped, box.EndClipped, box.BackgroundColor, box.TextColor);
            }
        }

        // "+N more" links
        foreach (var cell in layout.Cells)
        {
            if (cell.MoreLinkBounds is not { } bounds || cell.MoreLinkText == null) continue;
            var r = CalendarDrawing.ToRect(bounds);
            var text = d.Text(cell.MoreLinkText, d.SmallFontSize, r.Width);
            context.DrawText(text, new Point(r.X, r.Y + (r.Height - text.Height) / 2));
        }
    }

    /// <summary>Opacity of the event being dragged at its old place and of the preview (events.css .ec-ghost, .ec-preview).</summary>
    internal const double GhostOpacity = 0.5;
    internal const double PreviewOpacity = 0.8;

    /// <summary>The selection: the selection color (else the event color) at a low opacity.</summary>
    internal static void DrawSelection(DrawingContext context, CalendarDrawing d, IEnumerable<LayoutRect> rects, string? color)
    {
        var brush = d.TryBrush(color) ?? d.Brush(d.Theme.EventBackground);
        using (context.PushOpacityScope(0.3))
        {
            foreach (var r in rects) context.FillRectangle(brush, CalendarDrawing.ToRect(r));
        }
    }

    /// <summary>
    /// An event bar: rounded background, then the time and the title on one line; the text starts at
    /// <paramref name="textLeft"/> at the earliest (timelines keep it in sight, events.css sticky .ec-event-title).
    /// </summary>
    internal static void DrawEvent(DrawingContext context, CalendarDrawing d, Rect r, CalendarEvent ev, string title, string timeText,
        bool startClipped, bool endClipped, string? backgroundColor, string? textColor, double textLeft = double.NegativeInfinity)
    {
        if (r.Width <= 0) return;
        var background = d.TryBrush(backgroundColor) ?? d.Brush(d.Theme.EventBackground);
        var foreground = d.TryBrush(textColor) ?? d.Brush(d.Theme.EventText);
        if (d.CustomDraw?.Invoke(new EventDrawingEventArgs(context, r, ev, title, timeText, background, foreground, false)) == true) return;
        context.DrawRoundedRectangle(background, null, r, CalendarDrawing.EventCorners(startClipped, endClipped));
        using (context.PushClipScope(r))
        {
            var x = Math.Max(r.X, textLeft) + 2;
            var available = r.Right - 2 - x;
            if (timeText.Length > 0)
            {
                var time = d.Text(timeText, d.SmallFontSize, available, foreground);
                context.DrawText(time, new Point(x, r.Y + (r.Height - time.Height) / 2));
                x += time.WidthIncludingTrailingWhitespace + 3;
                available -= time.WidthIncludingTrailingWhitespace + 3;
            }
            if (available > 4 && title.Length > 0)
            {
                var text = d.Text(title, d.SmallFontSize, available, foreground);
                context.DrawText(text, new Point(x, r.Y + (r.Height - text.Height) / 2));
            }
        }
    }

    protected override CalendarEngine Engine => _view.Engine;

    protected override bool VerticalResize => false;

    protected override ScrollViewer? ScrollViewer => _view.Scroll;

    protected override EventTarget? EventAt(Point p) =>
        _view.Layout?.EventAt(p.X, p.Y) is { } box ? new EventTarget(box.Event, box.Bounds, box.Start == box.End) : null;

    protected override DateHit? HitAt(Point p, bool clamp) => _view.Layout?.HitAt(p.X, p.Y, clamp);

    protected override bool IsLinkAt(Point p) => MoreLinkAt(p) != null;

    protected override bool HandlePress(Point p)
    {
        var cell = MoreLinkAt(p);
        if (cell == null)
        {
            _view.ClosePopup();
            return false;
        }
        _view.OpenPopup(cell);
        _view.Focus();
        return true;
    }

    private DayGridCell? MoreLinkAt(Point p) =>
        _view.Layout?.Cells.FirstOrDefault(c => c.MoreLinkBounds is { } b && b.Contains(p.X, p.Y));
}

/// <summary>The list of the events of a day, opened from "+N more" (Popup.svelte, popup.css).</summary>
internal sealed class DayGridPopup : FrameworkElement
{
    private const double Padding = 6;
    private static readonly Brush ShadowBrush = CalendarDrawing.Freeze(new SolidColorBrush(Color.FromArgb(20, 0, 0, 0)));
    private readonly DayGridView _view;
    private Rect _closeBounds;

    public DayGridPopup(DayGridView view)
    {
        _view = view;
        ClipToBounds = true;
    }

    private double TitleHeight => _view.Drawing.LineHeight + 2 * Padding;

    internal double DesiredHeight(DayGridLayout layout, DayGridCell cell)
    {
        var m = layout.Metrics;
        var count = layout.GetPopupEvents(cell).Count;
        return TitleHeight + count * (m.EventHeight + 1) + Padding * 2;
    }

    protected override void OnRender(DrawingContext context)
    {
        var layout = _view.Layout;
        var cell = _view.PopupCell;
        if (layout == null || cell == null) return;
        var d = _view.Drawing;
        var theme = d.Theme;
        var r = new Rect(RenderSize);
        // A soft edge instead of the CSS box shadow
        context.DrawRoundedRectangle(ShadowBrush, null, r, 4, 4);
        var inner = new Rect(r.X + 0.5, r.Y + 0.5, Math.Max(0, r.Width - 2), Math.Max(0, r.Height - 2));
        context.DrawRoundedRectangle(d.Brush(theme.PopupBackground), d.BorderPen, inner, 4, 4);

        // Title and close button
        var close = d.Text("×", d.FontSize * 1.2, 40);
        _closeBounds = new Rect(r.Right - Padding - close.Width - 4, 0, close.Width + 8, TitleHeight);
        context.DrawText(close, new Point(_closeBounds.X + 4, (TitleHeight - close.Height) / 2));
        var title = d.Text(layout.GetPopupTitle(cell), d.FontSize, _closeBounds.X - 2 * Padding);
        context.DrawText(title, new Point(Padding, (TitleHeight - title.Height) / 2));

        // Events
        var y = TitleHeight;
        using (context.PushClipScope(new Rect(0, TitleHeight, r.Width, Math.Max(0, r.Height - TitleHeight))))
        {
            foreach (var e in layout.GetPopupEvents(cell))
            {
                var bar = new Rect(Padding, y, Math.Max(0, r.Width - 2 * Padding), layout.Metrics.EventHeight);
                DayGridBody.DrawEvent(context, d, bar, e.Event, e.Title, e.TimeText, e.StartClipped, e.EndClipped,
                    e.BackgroundColor, e.TextColor);
                y += layout.Metrics.EventHeight + 1;
            }
        }
    }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        e.Handled = true;
        Click(e.GetPosition(this));
    }

    /// <summary>A click in the popup: the close button or an event of the list (popup events are not dragged here).</summary>
    internal void Click(Point p)
    {
        if (_closeBounds.Contains(p))
        {
            _view.ClosePopup();
            return;
        }
        var layout = _view.Layout;
        var cell = _view.PopupCell;
        if (layout == null || cell == null || p.Y < TitleHeight) return;
        var index = (int)((p.Y - TitleHeight) / (layout.Metrics.EventHeight + 1));
        var events = layout.GetPopupEvents(cell);
        if (index >= 0 && index < events.Count && p.X >= Padding && p.X < RenderSize.Width - Padding)
        {
            _view.Engine.Interaction.ClickEvent(events[index].Event);
        }
    }
}
