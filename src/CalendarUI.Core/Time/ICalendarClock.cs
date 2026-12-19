using System;

namespace CalendarUI;

/// <summary>Source of the current wall time, replaceable for tests.</summary>
public interface ICalendarClock
{
    /// <summary>The current local wall time.</summary>
    DateTime Now { get; }
}

/// <summary>The clock of the machine: the local time of <see cref="DateTime.Now"/> as a wall time.</summary>
public sealed class SystemCalendarClock : ICalendarClock
{
    /// <summary>The only instance.</summary>
    public static SystemCalendarClock Instance { get; } = new();

    private SystemCalendarClock()
    {
    }

    /// <inheritdoc/>
    public DateTime Now => DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
}
