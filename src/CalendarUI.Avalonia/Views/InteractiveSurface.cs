using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace CalendarUI.Avalonia.Views;

/// <summary>An event box under the pointer: the event, its box and whether the part has no duration.</summary>
internal readonly record struct EventTarget(CalendarEvent Event, LayoutRect Bounds, bool ZeroDuration);

/// <summary>
/// A drawn surface that forwards the pointer to the <see cref="InteractionController"/> (docs/spec/04 §1):
/// presses on events, resizers and days, moves clamped to the surface, releases, lost capture, hover and
/// auto scrolling near the edges of its scroll viewer. Coordinates are those of the layout.
/// </summary>
internal abstract class InteractiveSurface : Control
{
    private static readonly Cursor HandCursor = new(StandardCursorType.Hand);
    private static readonly Cursor MoveCursor = new(StandardCursorType.SizeAll);
    private static readonly Cursor NoCursor = new(StandardCursorType.No);
    private static readonly Cursor ResizeXCursor = new(StandardCursorType.SizeWestEast);
    private static readonly Cursor ResizeYCursor = new(StandardCursorType.SizeNorthSouth);

    private readonly DispatcherTimer _scrollTimer;
    private Point _lastPoint;
    private bool _pressed;

    protected InteractiveSurface()
    {
        _scrollTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _scrollTimer.Tick += (_, _) => AutoScrollStep();
    }

    protected abstract CalendarEngine Engine { get; }

    /// <summary>Resizers are at the top and bottom (time grids) instead of the start and end (grids of days).</summary>
    protected abstract bool VerticalResize { get; }

    /// <summary>The event box at a point, null over empty space.</summary>
    protected abstract EventTarget? EventAt(Point p);

    /// <summary>The day or time at a point; clamped into the surface when asked.</summary>
    protected abstract DateHit? HitAt(Point p, bool clamp);

    /// <summary>The scroll viewer to scroll near its edges while interacting.</summary>
    protected virtual ScrollViewer? ScrollViewer => null;

    /// <summary>Handle a press before the interactions (e.g. a "+N more" link); true when handled.</summary>
    protected virtual bool HandlePress(Point p) => false;

    /// <summary>Whether the pointer is over something clickable that is not an event (e.g. a link).</summary>
    protected virtual bool IsLinkAt(Point p) => false;

    private InteractionController Interaction => Engine.Interaction;

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        var p = e.GetPosition(this);
        FocusView();
        if (HandlePress(p))
        {
            e.Handled = true;
            return;
        }
        var ia = Interaction;
        var target = EventAt(p);
        var hit = HitAt(p, true);
        if (hit == null) return;
        var point = new PointerPoint(p.X, p.Y);
        if (target is { } t)
        {
            var resizer = ia.CanResize(t.Event)
                ? InteractionActions.ResizerAt(t.Bounds, p.X, p.Y, VerticalResize,
                    Engine.GetOption(CalendarOptionKeys.EventResizableFromStart))
                : null;
            if (resizer is { } fromStart) ia.PointerDownOnResizer(t.Event, fromStart, t.ZeroDuration, hit.Value, point);
            else ia.PointerDownOnEvent(t.Event, hit.Value, point);
        }
        else
        {
            ia.PointerDownOnDate(hit.Value, point);
        }
        if (ia.Kind == InteractionKind.None) return;
        _pressed = true;
        _lastPoint = p;
        e.Pointer.Capture(this);
        _scrollTimer.Start();
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        var p = e.GetPosition(this);
        _lastPoint = p;
        var ia = Interaction;
        if (_pressed && ia.Kind != InteractionKind.None)
        {
            ia.PointerMove(new PointerPoint(p.X, p.Y), HitAt(p, true));
            Cursor = !ia.IsInteracting ? Cursor
                : ia.IsRefused ? NoCursor
                : ia.Kind == InteractionKind.Drag ? MoveCursor
                : ia.Kind is InteractionKind.ResizeStart or InteractionKind.ResizeEnd ? (VerticalResize ? ResizeYCursor : ResizeXCursor)
                : Cursor.Default;
            return;
        }

        // Hover: cursor, eventMouseEnter/Leave and the pointer event
        var target = EventAt(p);
        ia.HoverEvent(target?.Event);
        ia.Hover(target == null ? HitAt(p, false) : null);
        if (target is { } t)
        {
            var resizer = ia.CanResize(t.Event)
                ? InteractionActions.ResizerAt(t.Bounds, p.X, p.Y, VerticalResize, Engine.GetOption(CalendarOptionKeys.EventResizableFromStart))
                : null;
            Cursor = resizer != null ? (VerticalResize ? ResizeYCursor : ResizeXCursor) : HandCursor;
        }
        else
        {
            Cursor = IsLinkAt(p) ? HandCursor : Cursor.Default;
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (!_pressed) return;
        _pressed = false;
        _scrollTimer.Stop();
        var p = e.GetPosition(this);
        Interaction.PointerUp(new PointerPoint(p.X, p.Y), HitAt(p, false));
        e.Pointer.Capture(null);
        Cursor = Cursor.Default;
        e.Handled = true;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        if (!_pressed) return;
        _pressed = false;
        _scrollTimer.Stop();
        Interaction.Cancel();
        Cursor = Cursor.Default;
    }

    protected override void OnPointerExited(PointerEventArgs e)
    {
        base.OnPointerExited(e);
        if (_pressed) return;
        Interaction.HoverEvent(null);
        Interaction.Hover(null);
    }

    /// <summary>Scroll near the edges and move the interaction with the content (lib/utils.js scrollNearEdges).</summary>
    private void AutoScrollStep()
    {
        var ia = Interaction;
        if (!_pressed || !ia.IsInteracting || ScrollViewer is not { } scroll || !Engine.GetOption(CalendarOptionKeys.DragScroll))
        {
            return;
        }
        // Both directions: timelines also scroll horizontally
        var dy = InteractionActions.ScrollNearEdges(_lastPoint.Y - scroll.Offset.Y, 0, scroll.Viewport.Height);
        var dx = InteractionActions.ScrollNearEdges(_lastPoint.X - scroll.Offset.X, 0, scroll.Viewport.Width);
        if (dx == 0 && dy == 0) return;
        var maxY = Math.Max(0, scroll.Extent.Height - scroll.Viewport.Height);
        var maxX = Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width);
        var targetY = Math.Max(0, Math.Min(maxY, scroll.Offset.Y + dy));
        var targetX = Math.Max(0, Math.Min(maxX, scroll.Offset.X + dx));
        var movedY = targetY - scroll.Offset.Y;
        var movedX = targetX - scroll.Offset.X;
        if (movedX == 0 && movedY == 0) return;
        scroll.Offset = new Vector(targetX, targetY);
        // The pointer stays where it is on the screen, so it moved on the content
        _lastPoint = new Point(_lastPoint.X + movedX, _lastPoint.Y + movedY);
        ia.PointerMove(new PointerPoint(_lastPoint.X, _lastPoint.Y), HitAt(_lastPoint, true));
    }

    private void FocusView()
    {
        for (Visual? v = this; v != null; v = v.GetVisualParent())
        {
            if (v is InputElement { Focusable: true } input)
            {
                input.Focus();
                return;
            }
        }
    }
}
