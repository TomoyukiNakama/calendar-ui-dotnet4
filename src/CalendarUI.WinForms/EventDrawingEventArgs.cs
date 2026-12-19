using System;
using System.Drawing;

namespace CalendarUI.WinForms;

/// <summary>
/// Custom drawing of an event (the counterpart of the reference eventContent for drawn views): draw with
/// <see cref="Graphics"/> within <see cref="Bounds"/> and set <see cref="Handled"/> to replace the built-in drawing.
/// </summary>
public sealed class EventDrawingEventArgs : EventArgs
{
    internal EventDrawingEventArgs(Graphics graphics, Rectangle bounds, CalendarEvent @event, string title, string timeText,
        Color background, Color foreground, bool timed)
    {
        Graphics = graphics;
        Bounds = bounds;
        Event = @event;
        Title = title;
        TimeText = timeText;
        Background = background;
        Foreground = foreground;
        IsTimed = timed;
    }

    /// <summary>The graphics, translated so that <see cref="Bounds"/> is where the event goes.</summary>
    public Graphics Graphics { get; }

    /// <summary>The rectangle of the event in the coordinates of <see cref="Graphics"/>, in pixels.</summary>
    public Rectangle Bounds { get; }

    /// <summary>The event being drawn.</summary>
    public CalendarEvent Event { get; }

    /// <summary>The title, or the eventContent text.</summary>
    public string Title { get; }

    /// <summary>The formatted time (empty for all-day events or when eventContent is set).</summary>
    public string TimeText { get; }

    /// <summary>The resolved event colors (already faded for a dragged event and its preview).</summary>
    public Color Background { get; }

    /// <summary>The resolved text color of the event (already faded for a dragged event and its preview).</summary>
    public Color Foreground { get; }

    /// <summary>A box in the time grid rather than a bar in a grid of days or the all-day row.</summary>
    public bool IsTimed { get; }

    /// <summary>Set to skip the built-in drawing.</summary>
    public bool Handled { get; set; }
}
