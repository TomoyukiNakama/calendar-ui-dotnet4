using System;

namespace CalendarUI;

/// <summary>
/// The pure calculations of the interactions (plugins/interaction/lib/actions.js, events.js): which events can be
/// dragged or resized, the anchor and limit of a resize, and the candidate dates of a drag, a resize or a selection.
/// </summary>
public static class InteractionActions
{
    /// <summary>lib/events.js eventDraggable.</summary>
    public static bool IsDraggable(CalendarEvent ev, bool? eventStartEditable, bool editable) =>
        IsHelper(ev) ? false : ev.StartEditable ?? eventStartEditable ?? ev.Editable ?? editable;

    /// <summary>lib/events.js eventResizable.</summary>
    public static bool IsResizable(CalendarEvent ev, bool? eventDurationEditable, bool editable) =>
        IsHelper(ev) ? false : ev.DurationEditable ?? eventDurationEditable ?? ev.Editable ?? editable;

    private static bool IsHelper(CalendarEvent ev) => ev.Display is EventDisplay.Background or EventDisplay.Ghost or
        EventDisplay.Preview or EventDisplay.Pointer;

    /// <summary>
    /// Prepare the resize of an event (actions.js prepareResize): the anchor date the pointer is compared with,
    /// the limit the resized side cannot pass and the duration added to the end of a zero duration event.
    /// </summary>
    /// <param name="ev">The event.</param>
    /// <param name="fromStart">The start is resized.</param>
    /// <param name="allDay">The event is resized in a grid of days.</param>
    /// <param name="zeroDuration">The event is shown as a zero duration one.</param>
    /// <param name="snap">The step in time grids; ignored in grids of days.</param>
    public static (DateTime Date, DateTime MinResize, CalendarDuration? ExtraDuration) PrepareResize(
        CalendarEvent ev, bool fromStart, bool allDay, bool zeroDuration, CalendarDuration? snap)
    {
        DateTime date, minResize;
        CalendarDuration? extra = null;
        if (fromStart)
        {
            if (allDay)
            {
                minResize = ev.End.Date + ev.Start.TimeOfDay;
                if (minResize >= ev.End) minResize = minResize.AddDays(-1);
            }
            else
            {
                minResize = DateMath.SubtractDuration(ev.End, snap!.Value);
                if (minResize < ev.Start) minResize = ev.Start;
            }
            date = allDay ? ev.Start.Date : ev.Start;
        }
        else
        {
            if (allDay)
            {
                minResize = ev.Start.Date + ev.End.TimeOfDay;
                if (minResize <= ev.Start && !zeroDuration) minResize = minResize.AddDays(1);
            }
            else
            {
                minResize = DateMath.AddDuration(ev.Start, snap!.Value);
                if (minResize > ev.End) minResize = ev.End;
            }
            if (allDay)
            {
                date = ev.End.Date;
                if (!zeroDuration && date == ev.End) date = date.AddDays(-1);
            }
            else
            {
                date = zeroDuration ? ev.End : DateMath.SubtractDuration(ev.End, snap!.Value);
            }
            if (zeroDuration && !allDay) extra = snap;
        }
        return (date, minResize, extra);
    }

    /// <summary>actions.js dragCandidate: both dates moved by the delta.</summary>
    public static (DateTime Start, DateTime End) DragCandidate(CalendarEvent ev, CalendarDuration delta) =>
        (DateMath.AddDuration(ev.Start, delta), DateMath.AddDuration(ev.End, delta));

    /// <summary>actions.js resizeCandidate: the resized side moved by the delta, stopped at the limit (which cuts the delta).</summary>
    public static (DateTime Start, DateTime End, CalendarDuration Delta) ResizeCandidate(
        DateTime baseStart, DateTime baseEnd, CalendarEvent ev, CalendarDuration delta, bool fromStart, DateTime minResize,
        CalendarDuration? extraDuration = null)
    {
        var start = baseStart;
        var end = baseEnd;
        if (fromStart)
        {
            start = DateMath.AddDuration(ev.Start, delta);
            if (start > minResize)
            {
                start = minResize;
                delta = CalendarDuration.FromSeconds((long)(minResize - ev.Start).TotalSeconds);
            }
        }
        else
        {
            end = DateMath.AddDuration(ev.End, delta);
            if (extraDuration is { } extra) end = DateMath.AddDuration(end, extra);
            if (end < minResize)
            {
                end = minResize;
                delta = CalendarDuration.FromSeconds((long)(minResize - ev.End).TotalSeconds);
            }
        }
        return (start, end, delta);
    }

    /// <summary>actions.js selectCandidate: from the start slot forwards, or backwards keeping the start slot.</summary>
    public static (DateTime Start, DateTime End) SelectCandidate(DateTime slotStart, DateTime slotEnd, CalendarDuration delta,
        CalendarDuration step)
    {
        var end = DateMath.AddDuration(slotEnd, delta);
        return end < slotEnd ? (DateMath.SubtractDuration(end, step), slotEnd) : (slotStart, end);
    }

    /// <summary>
    /// Auto scrolling near the edges (lib/utils.js scrollNearEdges): within 24 of an edge the view scrolls,
    /// faster closer to it, up to 8 per step. Returns the change of the scroll offset.
    /// </summary>
    public static double ScrollNearEdges(double position, double viewportStart, double viewportEnd)
    {
        const double threshold = 24;
        if (position < viewportStart + threshold) return Math.Max(-8, (position - viewportStart - threshold) / 3);
        if (position > viewportEnd - threshold) return Math.Min(8, (position - viewportEnd + threshold) / 3);
        return 0;
    }

    /// <summary>
    /// Whether a point is on a resizer of an event box (events.css .ec-resizer: half the size, at most 8):
    /// true for the start one, false for the end one, null for none.
    /// </summary>
    /// <param name="bounds">The event box.</param>
    /// <param name="x">The point, in the coordinates of the box.</param>
    /// <param name="y">The point, in the coordinates of the box.</param>
    /// <param name="vertical">Time grids resize vertically, grids of days horizontally.</param>
    /// <param name="fromStart">The start resizer exists (eventResizableFromStart).</param>
    public static bool? ResizerAt(LayoutRect bounds, double x, double y, bool vertical, bool fromStart)
    {
        if (!bounds.Contains(x, y)) return null;
        var size = vertical ? bounds.Height : bounds.Width;
        var handle = Math.Min(8, size / 2);
        var offset = vertical ? y - bounds.Y : x - bounds.X;
        if (offset >= size - handle) return false;
        if (fromStart && offset < handle) return true;
        return null;
    }
}
