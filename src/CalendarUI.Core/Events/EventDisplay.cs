namespace CalendarUI;

/// <summary>How an event is rendered (reference event.display).</summary>
public enum EventDisplay
{
    /// <summary>A normal event.</summary>
    Auto,

    /// <summary>A background event: fills the cells it covers and does not take part in stacking.</summary>
    Background,

    /// <summary>Internal: the dragged event left at its original place.</summary>
    Ghost,

    /// <summary>Internal: the preview of a drag, resize or selection.</summary>
    Preview,

    /// <summary>Internal: the pointer in time grids (pointer option).</summary>
    Pointer,
}
