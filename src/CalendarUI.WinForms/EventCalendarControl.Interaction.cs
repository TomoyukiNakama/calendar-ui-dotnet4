using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CalendarUI.WinForms;

/// <summary>Mouse input forwarded to the <see cref="InteractionController"/> (docs/spec/04 §1).</summary>
public partial class EventCalendarControl
{
    /// <summary>The part of the control an interaction started in; moves are given in its coordinates.</summary>
    private enum Surface
    {
        None,
        DayGridBody,
        TimeGridBody,
        AllDayRow,
        ListBody,
        TimelineBody,
    }

    private readonly Timer _dragScrollTimer = new() { Interval = 16 };
    private Surface _pressedSurface;
    private Point _lastMouse;
    private int _popupRowsTop;

    private InteractionController Interaction => Engine.Interaction;

    private Surface SurfaceAt(Point p)
    {
        if (!_popupBounds.IsEmpty && _popupBounds.Contains(p)) return Surface.None;
        if (_bodyViewport.Contains(p))
        {
            if (DayGridLayout != null && _viewIsDayGrid) return Surface.DayGridBody;
            if (TimeGridLayout != null && _viewIsTimeGrid) return Surface.TimeGridBody;
            if (ListLayout != null) return Surface.ListBody;
            if (TimelineLayout != null && Engine.ViewDefinition.Family == ViewFamily.Timeline) return Surface.TimelineBody;
        }
        if (TimeGridLayout is { HasAllDay: true } t && _viewIsTimeGrid && _timeFixedBounds.Contains(p) &&
            p.Y - _timeFixedBounds.Y >= t.AllDayBounds.Y)
        {
            return Surface.AllDayRow;
        }
        return Surface.None;
    }

    private bool _viewIsDayGrid => Engine.ViewDefinition.Family == ViewFamily.DayGrid;

    private bool _viewIsTimeGrid => Engine.ViewDefinition.Family == ViewFamily.TimeGrid;

    /// <summary>A control point in the coordinates of a surface's layout.</summary>
    private PointF ToLayout(Surface surface, Point p) => surface switch
    {
        Surface.AllDayRow => new PointF(p.X - _timeFixedBounds.X, p.Y - _timeFixedBounds.Y),
        Surface.TimelineBody => new PointF(p.X - _bodyViewport.X + ScrollX, p.Y - _bodyViewport.Y + ScrollY),
        _ => new PointF(p.X - _bodyViewport.X, p.Y - _bodyViewport.Y + ScrollY),
    };

    private (CalendarEvent Event, LayoutRect Bounds, bool ZeroDuration)? EventAtSurface(Surface surface, PointF p)
    {
        switch (surface)
        {
            case Surface.DayGridBody when DayGridLayout?.EventAt(p.X, p.Y) is { } b:
                return (b.Event, b.Bounds, b.Start == b.End);
            case Surface.TimeGridBody when TimeGridLayout?.EventAt(p.X, p.Y) is { } b:
                return (b.Event, b.Bounds, b.Start == b.End);
            case Surface.AllDayRow when TimeGridLayout?.AllDayEventAt(p.X, p.Y) is { } b:
                return (b.Event, b.Bounds, b.Start == b.End);
            case Surface.TimelineBody when TimelineLayout?.EventAt(p.X, p.Y) is { } b:
                return (b.Event, b.Bounds, b.Start == b.End);
            case Surface.ListBody when ListLayout?.EventAt(p.X, p.Y) is { } row:
                return (row.Event, row.Bounds, false);
            default:
                return null;
        }
    }

    private DateHit? HitAtSurface(Surface surface, PointF p, bool clamp) => surface switch
    {
        Surface.DayGridBody => DayGridLayout?.HitAt(p.X, p.Y, clamp),
        Surface.TimeGridBody => TimeGridLayout?.HitAt(p.X, p.Y, clamp),
        Surface.AllDayRow => TimeGridLayout?.AllDayHitAt(p.X, clamp),
        Surface.TimelineBody => TimelineLayout?.HitAt(p.X, p.Y, clamp),
        _ => null,
    };

    /// <summary>Start an interaction at a mouse press; false when there is nothing to interact with.</summary>
    private bool InteractionMouseDown(Point location)
    {
        var surface = SurfaceAt(location);
        if (surface == Surface.None) return false;
        var p = ToLayout(surface, location);
        var target = EventAtSurface(surface, p);
        if (surface == Surface.ListBody)
        {
            if (target is not { } row) return false;
            Interaction.ClickEvent(row.Event);
            return true;
        }
        if (HitAtSurface(surface, p, true) is not { } hit) return false;
        var point = new PointerPoint(p.X, p.Y);
        var ia = Interaction;
        if (target is { } t)
        {
            if (ResizerAt(surface, t, p) is { } fromStart) ia.PointerDownOnResizer(t.Event, fromStart, t.ZeroDuration, hit, point);
            else ia.PointerDownOnEvent(t.Event, hit, point);
        }
        else
        {
            ia.PointerDownOnDate(hit, point);
        }
        if (ia.Kind == InteractionKind.None) return false;
        _pressedSurface = surface;
        _lastMouse = location;
        if (surface != Surface.AllDayRow) _dragScrollTimer.Start();
        return true;
    }

    private bool? ResizerAt(Surface surface, (CalendarEvent Event, LayoutRect Bounds, bool ZeroDuration) target, PointF p) =>
        Interaction.CanResize(target.Event)
            ? InteractionActions.ResizerAt(target.Bounds, p.X, p.Y, surface == Surface.TimeGridBody,
                Engine.GetOption(CalendarOptionKeys.EventResizableFromStart))
            : null;

    /// <summary>Follow the mouse while pressed; true when the move belongs to an interaction.</summary>
    private bool InteractionMouseMove(Point location)
    {
        var ia = Interaction;
        if (_pressedSurface == Surface.None || ia.Kind == InteractionKind.None) return false;
        _lastMouse = location;
        var p = ToLayout(_pressedSurface, location);
        ia.PointerMove(new PointerPoint(p.X, p.Y), HitAtSurface(_pressedSurface, p, true));
        if (ia.IsInteracting)
        {
            Cursor = ia.IsRefused ? Cursors.No
                : ia.Kind == InteractionKind.Drag ? Cursors.SizeAll
                : ia.Kind is InteractionKind.ResizeStart or InteractionKind.ResizeEnd
                    ? (_pressedSurface == Surface.TimeGridBody ? Cursors.SizeNS : Cursors.SizeWE)
                    : Cursors.Default;
        }
        return true;
    }

    /// <summary>Hover feedback when nothing is pressed: enter/leave, pointer event; returns the cursor to show or null.</summary>
    private Cursor? InteractionHover(Point location)
    {
        var surface = SurfaceAt(location);
        var ia = Interaction;
        if (surface == Surface.None)
        {
            ia.HoverEvent(null);
            ia.Hover(null);
            return null;
        }
        var p = ToLayout(surface, location);
        var target = EventAtSurface(surface, p);
        ia.HoverEvent(target?.Event);
        ia.Hover(target == null ? HitAtSurface(surface, p, false) : null);
        if (target is not { } t) return null;
        return ResizerAt(surface, t, p) != null && surface != Surface.ListBody
            ? (surface == Surface.TimeGridBody ? Cursors.SizeNS : Cursors.SizeWE)
            : Cursors.Hand;
    }

    private bool InteractionMouseUp(Point location)
    {
        if (_pressedSurface == Surface.None) return false;
        var surface = _pressedSurface;
        _pressedSurface = Surface.None;
        _dragScrollTimer.Stop();
        var p = ToLayout(surface, location);
        Interaction.PointerUp(new PointerPoint(p.X, p.Y), HitAtSurface(surface, p, false));
        Cursor = Cursors.Default;
        return true;
    }

    private void CancelInteraction()
    {
        _pressedSurface = Surface.None;
        _dragScrollTimer.Stop();
        Interaction.Cancel();
        Cursor = Cursors.Default;
    }

    /// <inheritdoc/>
    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture && _pressedSurface != Surface.None && Interaction.IsInteracting) CancelInteraction();
    }

    /// <summary>Scroll near the edges of the body while interacting (lib/utils.js scrollNearEdges).</summary>
    private void DragScrollTick(object? sender, EventArgs e)
    {
        var ia = Interaction;
        if (_pressedSurface == Surface.None || !ia.IsInteracting || !(_scrollBar.Visible || _hScrollBar.Visible) ||
            !Engine.GetOption(CalendarOptionKeys.DragScroll))
        {
            return;
        }
        var moved = false;
        if (_scrollBar.Visible)
        {
            var delta = (int)InteractionActions.ScrollNearEdges(_lastMouse.Y, _bodyViewport.Top, _bodyViewport.Bottom);
            var max = Math.Max(0, _scrollBar.Maximum - _scrollBar.LargeChange + 1);
            var value = Math.Max(0, Math.Min(max, _scrollBar.Value + delta));
            moved |= value != _scrollBar.Value;
            _scrollBar.Value = value;
        }
        if (_hScrollBar.Visible && _pressedSurface == Surface.TimelineBody)
        {
            // Timelines also scroll along the time
            var delta = (int)InteractionActions.ScrollNearEdges(_lastMouse.X, _bodyViewport.Left, _bodyViewport.Right);
            var value = Math.Max(0, Math.Min(MaxScrollX, _hScrollBar.Value + delta));
            moved |= value != _hScrollBar.Value;
            _hScrollBar.Value = value;
        }
        if (!moved) return;
        var p = ToLayout(_pressedSurface, _lastMouse);
        ia.PointerMove(new PointerPoint(p.X, p.Y), HitAtSurface(_pressedSurface, p, true));
        Invalidate();
    }

    /// <summary>An event row of the "+N more" popup under a point (a click there is an eventClick).</summary>
    private CalendarEvent? PopupEventAt(Point p)
    {
        if (_popupBounds.IsEmpty || !_popupBounds.Contains(p) || DayGridLayout is not { } layout || PopupCell is not { } cell ||
            p.Y < _popupRowsTop)
        {
            return null;
        }
        var index = (p.Y - _popupRowsTop) / ((int)layout.Metrics.EventHeight + 1);
        var events = layout.GetPopupEvents(cell);
        return index >= 0 && index < events.Count ? events[index].Event : null;
    }

    /// <summary>The fill and text colors of an event drawn with an opacity over the background (ghost, preview).</summary>
    private static Color Faded(GdiDrawing d, Color color, double opacity) =>
        opacity >= 1 ? color : GdiDrawing.Blend(color, d.ColorOf(d.Theme.Background), opacity);

    private static double OpacityOf(bool ghost, bool preview, bool pointer = false) =>
        ghost ? 0.5 : preview ? 0.8 : pointer ? 0.35 : 1;

    /// <summary>The selection rectangles, translucent.</summary>
    private static void PaintSelection(Graphics g, GdiDrawing d, System.Collections.Generic.IEnumerable<LayoutRect> rects, string? color)
    {
        var fill = d.TryColor(color) ?? d.ColorOf(d.Theme.EventBackground);
        using var brush = new SolidBrush(Color.FromArgb((int)(0.3 * 255), fill));
        foreach (var r in rects) g.FillRectangle(brush, GdiDrawing.ToRectangle(r));
    }
}
