using System;

namespace CalendarUI;

/// <summary>Source of the current wall time, replaceable for tests.</summary>
public interface ICalendarClock
{
    /// <summary>The current local wall time.</summary>
    DateTime Now { get; }
}

public sealed class SystemCalendarClock : ICalendarClock
{
    public static SystemCalendarClock Instance { get; } = new();

    private SystemCalendarClock()
    {
    }

    public DateTime Now => DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
}
