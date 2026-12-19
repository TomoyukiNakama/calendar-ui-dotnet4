using System;
using System.Windows;
using System.Windows.Media;

namespace CalendarUI.Wpf;

/// <summary>
/// Custom drawing of an event (the counterpart of the reference eventContent for drawn views): draw into
/// <see cref="Context"/> within <see cref="Bounds"/> and set <see cref="Handled"/> to replace the built-in drawing.
/// </summary>
public sealed class EventDrawingEventArgs : EventArgs
{
    internal EventDrawingEventArgs(DrawingContext context, Rect bounds, CalendarEvent @event, string title, string timeText,
        Brush background, Brush foreground, bool timed)
    {
        Context = context;
        Bounds = bounds;
        Event = @event;
        Title = title;
        TimeText = timeText;
        Background = background;
        Foreground = foreground;
        IsTimed = timed;
    }

    /// <summary>The drawing context of the view, to draw the event into.</summary>
    public DrawingContext Context { get; }

    /// <summary>The box of the event part in the coordinates of <see cref="Context"/>.</summary>
    public Rect Bounds { get; }

    /// <summary>The event being drawn.</summary>
    public CalendarEvent Event { get; }

    /// <summary>The title, or the eventContent text.</summary>
    public string Title { get; }

    /// <summary>The formatted time (empty for all-day events or when eventContent is set).</summary>
    public string TimeText { get; }

    /// <summary>The resolved event colors.</summary>
    public Brush Background { get; }

    /// <summary>The resolved text color of the event.</summary>
    public Brush Foreground { get; }

    /// <summary>A box in the time grid (drawn top to bottom) rather than a bar in a grid of days or the all-day row.</summary>
    public bool IsTimed { get; }

    /// <summary>Set to skip the built-in drawing.</summary>
    public bool Handled { get; set; }
}
