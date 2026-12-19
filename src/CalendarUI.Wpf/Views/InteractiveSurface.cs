using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace CalendarUI.Wpf.Views;

/// <summary>An event box under the pointer: the event, its box and whether the part has no duration.</summary>
internal readonly record struct EventTarget(CalendarEvent Event, LayoutRect Bounds, bool ZeroDuration);

/// <summary>The inherited text properties the drawing depends on.</summary>
internal static class ViewFonts
{
    /// <summary>The room a vertical scroll bar takes from the content.</summary>
    public static double ScrollBarWidth => SystemParameters.VerticalScrollBarWidth;

    public static bool IsFontProperty(DependencyProperty p) =>
        p == System.Windows.Documents.TextElement.FontSizeProperty || p == System.Windows.Documents.TextElement.FontFamilyProperty
        || p == System.Windows.Documents.TextElement.FontWeightProperty || p == System.Windows.Documents.TextElement.FontStyleProperty
        || p == System.Windows.Documents.TextElement.FontStretchProperty;
}

/// <summary>A framework element with a fixed set of child elements (WPF has no public visual children list).</summary>
public abstract class CompositeElement : FrameworkElement
{
    private readonly List<UIElement> _children = new();

    /// <summary>Add a child element as both a visual and a logical child.</summary>
    protected void AddChild(UIElement child)
    {
        _children.Add(child);
        AddVisualChild(child);
        AddLogicalChild(child);
    }

    /// <inheritdoc/>
    protected override int VisualChildrenCount => _children.Count;

    /// <inheritdoc/>
    protected override Visual GetVisualChild(int index) => _children[index];

    /// <inheritdoc/>
    protected override System.Collections.IEnumerator LogicalChildren => _children.GetEnumerator();
}

/// <summary>
/// A drawn surface that forwards the mouse to the <see cref="InteractionController"/> (docs/spec/04 §1):
/// presses on events, resizers and days, moves, releases, lost capture, hover and auto scrolling near the
/// edges of its scroll viewer. Coordinates are those of the layout. The pointer methods are also used by tests.
/// </summary>
internal abstract class InteractiveSurface : FrameworkElement
{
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

    /// <summary>
    /// Tests drive the pointer methods directly: the real mouse is ignored and not captured (capturing raises a
    /// MouseMove at the real cursor position, which would move the interaction).
    /// </summary>
    internal static bool SimulatedInput { get; set; }

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonDown(e);
        if (!SimulatedInput && PointerDown(e.GetPosition(this))) e.Handled = true;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!SimulatedInput) PointerMove(e.GetPosition(this));
    }

    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        if (!SimulatedInput && PointerUp(e.GetPosition(this))) e.Handled = true;
    }

    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);
        if (!_pressed || SimulatedInput) return;
        _pressed = false;
        _scrollTimer.Stop();
        Interaction.Cancel();
        Cursor = null;
    }

    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        if (_pressed || SimulatedInput) return;
        Interaction.HoverEvent(null);
        Interaction.Hover(null);
    }

    /// <summary>A left press at a point; true when it started something.</summary>
    internal bool PointerDown(Point p)
    {
        FocusView();
        if (HandlePress(p)) return true;
        var ia = Interaction;
        var target = EventAt(p);
        var hit = HitAt(p, true);
        if (hit == null) return false;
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
        if (ia.Kind == InteractionKind.None) return false;
        _pressed = true;
        _lastPoint = p;
        if (!SimulatedInput) CaptureMouse();
        _scrollTimer.Start();
        return true;
    }

    internal void PointerMove(Point p)
    {
        _lastPoint = p;
        var ia = Interaction;
        if (_pressed && ia.Kind != InteractionKind.None)
        {
            ia.PointerMove(new PointerPoint(p.X, p.Y), HitAt(p, true));
            Cursor = !ia.IsInteracting ? Cursor
                : ia.IsRefused ? Cursors.No
                : ia.Kind == InteractionKind.Drag ? Cursors.SizeAll
                : ia.Kind is InteractionKind.ResizeStart or InteractionKind.ResizeEnd ? (VerticalResize ? Cursors.SizeNS : Cursors.SizeWE)
                : null;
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
            Cursor = resizer != null ? (VerticalResize ? Cursors.SizeNS : Cursors.SizeWE) : Cursors.Hand;
        }
        else
        {
            Cursor = IsLinkAt(p) ? Cursors.Hand : null;
        }
    }

    /// <summary>The release; true when it ended an interaction.</summary>
    internal bool PointerUp(Point p)
    {
        if (!_pressed) return false;
        _pressed = false;
        _scrollTimer.Stop();
        Interaction.PointerUp(new PointerPoint(p.X, p.Y), HitAt(p, false));
        if (IsMouseCaptured) ReleaseMouseCapture();
        Cursor = null;
        return true;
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
        var dy = InteractionActions.ScrollNearEdges(_lastPoint.Y - scroll.VerticalOffset, 0, scroll.ViewportHeight);
        var dx = InteractionActions.ScrollNearEdges(_lastPoint.X - scroll.HorizontalOffset, 0, scroll.ViewportWidth);
        if (dx == 0 && dy == 0) return;
        var targetY = Math.Max(0, Math.Min(Math.Max(0, scroll.ExtentHeight - scroll.ViewportHeight), scroll.VerticalOffset + dy));
        var targetX = Math.Max(0, Math.Min(Math.Max(0, scroll.ExtentWidth - scroll.ViewportWidth), scroll.HorizontalOffset + dx));
        var movedY = targetY - scroll.VerticalOffset;
        var movedX = targetX - scroll.HorizontalOffset;
        if (movedX == 0 && movedY == 0) return;
        scroll.ScrollToVerticalOffset(targetY);
        scroll.ScrollToHorizontalOffset(targetX);
        // The pointer stays where it is on the screen, so it moved on the content
        _lastPoint = new Point(_lastPoint.X + movedX, _lastPoint.Y + movedY);
        ia.PointerMove(new PointerPoint(_lastPoint.X, _lastPoint.Y), HitAt(_lastPoint, true));
    }

    private void FocusView()
    {
        for (DependencyObject? v = this; v != null; v = VisualTreeHelper.GetParent(v))
        {
            if (v is UIElement { Focusable: true } input)
            {
                input.Focus();
                return;
            }
        }
    }
}
