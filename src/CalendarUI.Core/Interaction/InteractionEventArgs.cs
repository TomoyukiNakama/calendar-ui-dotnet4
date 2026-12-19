using System;

namespace CalendarUI;

/// <summary>What is under the pointer: a day (day grids, the all-day row) or a snapped time (time grids).</summary>
/// <param name="Date">The day, or the start of the snapped time step.</param>
/// <param name="AllDay">Whether the hit is in a grid of days.</param>
/// <param name="IsDisabled">The day is outside validRange.</param>
/// <param name="Resource">In resource views, the resource of the column or row under the pointer.</param>
public readonly record struct DateHit(DateTime Date, bool AllDay, bool IsDisabled = false, CalendarResource? Resource = null);

/// <summary>A point in UI coordinates (DIP or pixels, only the distance between points matters).</summary>
/// <param name="X">The horizontal position.</param>
/// <param name="Y">The vertical position.</param>
public readonly record struct PointerPoint(double X, double Y);

/// <summary>dateClick: a click on a day or a time slot.</summary>
public sealed class DateClickEventArgs : EventArgs
{
    /// <summary>Create the args of a date click.</summary>
    /// <param name="date">The clicked day, or the start of the clicked time step.</param>
    /// <param name="allDay">Whether the click was on a day (a day grid, the all-day row, a timeline of days) and not on a time.</param>
    /// <param name="view">The current view.</param>
    public DateClickEventArgs(DateTime date, bool allDay, CalendarView view)
    {
        Date = date;
        AllDay = allDay;
        View = view;
    }

    /// <summary>The clicked day at midnight, or in time slots the start of the clicked time step (snapDuration).</summary>
    public DateTime Date { get; }
    /// <summary><see cref="Date"/> as an ISO 8601 text, "yyyy-MM-ddTHH:mm:ss".</summary>
    public string DateStr => DateMath.ToIsoString(Date);
    /// <summary>Whether the click was on a day (a day grid cell, the all-day row, a timeline of days) and not on a time slot.</summary>
    public bool AllDay { get; }
    /// <summary>The view the click was made in.</summary>
    public CalendarView View { get; }

    /// <summary>In resource views, the resource of the clicked column or row.</summary>
    public CalendarResource? Resource { get; init; }
}

/// <summary>eventClick, eventDragStart/Stop, eventResizeStart/Stop.</summary>
public sealed class CalendarEventEventArgs : EventArgs
{
    /// <summary>Create the args of a notification about an event.</summary>
    /// <param name="event">The event the notification is about.</param>
    /// <param name="view">The current view.</param>
    public CalendarEventEventArgs(CalendarEvent @event, CalendarView view)
    {
        Event = @event;
        View = view;
    }

    /// <summary>The event that was clicked, entered or left by the pointer, or whose drag or resize starts or stops (with its dates before the change).</summary>
    public CalendarEvent Event { get; }
    /// <summary>The view the notification comes from.</summary>
    public CalendarView View { get; }
}

/// <summary>
/// eventDrop and eventResize (and the info of dragConstraint / resizeConstraint, where <see cref="Event"/> is the
/// candidate and <see cref="Revert"/> does nothing).
/// </summary>
public sealed class EventChangeEventArgs : EventArgs
{
    private readonly Action? _revert;

    /// <summary>Create the args of a drop or a resize.</summary>
    /// <param name="event">The event with its new dates.</param>
    /// <param name="oldEvent">The event as it was before the change.</param>
    /// <param name="delta">How far the event was moved; zero for a resize.</param>
    /// <param name="startDelta">How far the start was moved; zero unless resized from the start.</param>
    /// <param name="endDelta">How far the end was moved; zero unless resized from the end.</param>
    /// <param name="view">The current view.</param>
    /// <param name="revert">What <see cref="Revert"/> runs; null when there is nothing to revert.</param>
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

    /// <summary>The event as it was before the drag or resize.</summary>
    public CalendarEvent OldEvent { get; }

    /// <summary>How far the event was moved by a drag; zero for a resize.</summary>
    public CalendarDuration Delta { get; }

    /// <summary>How far the start was moved by a resize from the start; zero otherwise.</summary>
    public CalendarDuration StartDelta { get; }

    /// <summary>How far the end was moved by a resize from the end; zero otherwise.</summary>
    public CalendarDuration EndDelta { get; }
    /// <summary>The view the event was dropped or resized in.</summary>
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
    /// <summary>Create the args of a selection.</summary>
    /// <param name="start">The start of the selection.</param>
    /// <param name="end">The end of the selection (exclusive).</param>
    /// <param name="allDay">Whether days were selected and not times.</param>
    /// <param name="view">The current view.</param>
    public SelectEventArgs(DateTime start, DateTime end, bool allDay, CalendarView view)
    {
        Start = start;
        End = end;
        AllDay = allDay;
        View = view;
    }

    /// <summary>The start of the selection: the first selected day, or the start of the first selected time step.</summary>
    public DateTime Start { get; }
    /// <summary>The end of the selection, exclusive: the day after the last selected day, or the end of the last selected time step.</summary>
    public DateTime End { get; }
    /// <summary><see cref="Start"/> as an ISO 8601 text, "yyyy-MM-ddTHH:mm:ss".</summary>
    public string StartStr => DateMath.ToIsoString(Start);
    /// <summary><see cref="End"/> as an ISO 8601 text, "yyyy-MM-ddTHH:mm:ss".</summary>
    public string EndStr => DateMath.ToIsoString(End);
    /// <summary>Whether whole days were selected (in a day grid, the all-day row or a timeline of days) and not times.</summary>
    public bool AllDay { get; }
    /// <summary>The view the selection was made in.</summary>
    public CalendarView View { get; }

    /// <summary>In resource views, the resource the selection was made in.</summary>
    public CalendarResource? Resource { get; init; }
}
