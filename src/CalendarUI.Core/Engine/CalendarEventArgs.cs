using System;

namespace CalendarUI;

/// <summary>Raised when the active range changes (reference datesSet).</summary>
public sealed class DatesSetEventArgs : EventArgs
{
    internal DatesSetEventArgs(CalendarView view)
    {
        View = view;
    }

    public DateTime Start => View.ActiveStart;
    public DateTime End => View.ActiveEnd;
    public string StartStr => DateMath.ToIsoString(Start);
    public string EndStr => DateMath.ToIsoString(End);
    public CalendarView View { get; }
}

/// <summary>Raised when event fetching starts and when all fetches have finished (reference loading).</summary>
public sealed class LoadingEventArgs : EventArgs
{
    internal LoadingEventArgs(bool isLoading)
    {
        IsLoading = isLoading;
    }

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

    public IEventSource Source { get; }
    public Exception Exception { get; }
}

/// <summary>What the eventContent option gets: the event, its formatted time and the view.</summary>
public sealed record EventContentInfo(CalendarEvent Event, string TimeText, CalendarView View);
