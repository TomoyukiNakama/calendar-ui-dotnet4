using System;

namespace CalendarUI;

/// <summary>What is under the pointer: a day (day grids, the all-day row) or a snapped time (time grids).</summary>
/// <param name="Date">The day, or the start of the snapped time step.</param>
/// <param name="AllDay">Whether the hit is in a grid of days.</param>
/// <param name="IsDisabled">The day is outside validRange.</param>
/// <param name="Resource">In resource views, the resource of the column or row under the pointer.</param>
public readonly record struct DateHit(DateTime Date, bool AllDay, bool IsDisabled = false, CalendarResource? Resource = null);

/// <summary>A point in UI coordinates (DIP or pixels, only the distance between points matters).</summary>
public readonly record struct PointerPoint(double X, double Y);

/// <summary>dateClick: a click on a day or a time slot.</summary>
public sealed class DateClickEventArgs : EventArgs
{
    public DateClickEventArgs(DateTime date, bool allDay, CalendarView view)
    {
        Date = date;
        AllDay = allDay;
        View = view;
    }

    public DateTime Date { get; }
    public string DateStr => DateMath.ToIsoString(Date);
    public bool AllDay { get; }
    public CalendarView View { get; }

    /// <summary>In resource views, the resource of the clicked column or row.</summary>
    public CalendarResource? Resource { get; init; }
}

/// <summary>eventClick, eventDragStart/Stop, eventResizeStart/Stop.</summary>
public sealed class CalendarEventEventArgs : EventArgs
{
    public CalendarEventEventArgs(CalendarEvent @event, CalendarView view)
    {
        Event = @event;
        View = view;
    }

    public CalendarEvent Event { get; }
    public CalendarView View { get; }
}

/// <summary>
/// eventDrop and eventResize (and the info of dragConstraint / resizeConstraint, where <see cref="Event"/> is the
/// candidate and <see cref="Revert"/> does nothing).
/// </summary>
public sealed class EventChangeEventArgs : EventArgs
{
    private readonly Action? _revert;

    public EventChangeEventArgs(CalendarEvent @event, CalendarEvent oldEvent, CalendarDuration delta,
        CalendarDuration startDelta, CalendarDuration endDelta, CalendarView view, Action? revert)
    {
        Event = @event;
        OldEvent = oldEvent;
        Delta = delta;
        StartDelta = startDelta;
        EndDelta = endDelta;
        View = view;
        _revert = revert;
    }

    /// <summary>The event with its new dates.</summary>
    public CalendarEvent Event { get; }

    public CalendarEvent OldEvent { get; }

    /// <summary>How far the event was moved (drag).</summary>
    public CalendarDuration Delta { get; }

    /// <summary>How far the start / the end was moved (resize).</summary>
    public CalendarDuration StartDelta { get; }

    public CalendarDuration EndDelta { get; }
    public CalendarView View { get; }

    /// <summary>In resource views, the resource the event was dragged from, when it was dragged to another one.</summary>
    public CalendarResource? OldResource { get; init; }

    /// <summary>In resource views, the resource the event was dragged to, when it is not the one it was dragged from.</summary>
    public CalendarResource? NewResource { get; init; }

    /// <summary>Put the event back to its old dates.</summary>
    public void Revert() => _revert?.Invoke();
}

/// <summary>select (and the info of selectConstraint).</summary>
public sealed class SelectEventArgs : EventArgs
{
    public SelectEventArgs(DateTime start, DateTime end, bool allDay, CalendarView view)
    {
        Start = start;
        End = end;
        AllDay = allDay;
        View = view;
    }

    public DateTime Start { get; }
    public DateTime End { get; }
    public string StartStr => DateMath.ToIsoString(Start);
    public string EndStr => DateMath.ToIsoString(End);
    public bool AllDay { get; }
    public CalendarView View { get; }

    /// <summary>In resource views, the resource the selection was made in.</summary>
    public CalendarResource? Resource { get; init; }
}
