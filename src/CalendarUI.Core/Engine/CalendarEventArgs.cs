using System;

namespace CalendarUI;

/// <summary>Raised when the active range changes (reference datesSet).</summary>
public sealed class DatesSetEventArgs : EventArgs
{
    internal DatesSetEventArgs(CalendarView view)
    {
        View = view;
    }

    /// <summary>The first day of the displayed range (the active range of the view).</summary>
    public DateTime Start => View.ActiveStart;
    /// <summary>The end of the displayed range, exclusive: the day after the last displayed day.</summary>
    public DateTime End => View.ActiveEnd;
    /// <summary><see cref="Start"/> as an ISO 8601 text.</summary>
    public string StartStr => DateMath.ToIsoString(Start);
    /// <summary><see cref="End"/> as an ISO 8601 text.</summary>
    public string EndStr => DateMath.ToIsoString(End);
    /// <summary>The view after the change, with its title and ranges.</summary>
    public CalendarView View { get; }
}

/// <summary>Raised when event fetching starts and when all fetches have finished (reference loading).</summary>
public sealed class LoadingEventArgs : EventArgs
{
    internal LoadingEventArgs(bool isLoading)
    {
        IsLoading = isLoading;
    }

    /// <summary>True when fetching started, false when all fetches have finished.</summary>
    public bool IsLoading { get; }
}

/// <summary>Raised when an event source throws. The reference ignores failures silently.</summary>
public sealed class EventSourceFailedEventArgs : EventArgs
{
    internal EventSourceFailedEventArgs(IEventSource source, Exception exception)
    {
        Source = source;
        Exception = exception;
    }

    /// <summary>The event source whose fetch failed.</summary>
    public IEventSource Source { get; }
    /// <summary>The exception the event source threw.</summary>
    public Exception Exception { get; }
}

/// <summary>What the eventContent option gets: the event, its formatted time and the view.</summary>
/// <param name="Event">The event to give a text for.</param>
/// <param name="TimeText">The time of the shown part of the event, formatted with eventTimeFormat; empty for all-day events.</param>
/// <param name="View">The current view.</param>
public sealed record EventContentInfo(CalendarEvent Event, string TimeText, CalendarView View);
