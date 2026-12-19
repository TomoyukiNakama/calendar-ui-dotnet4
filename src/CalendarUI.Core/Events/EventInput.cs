using System;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>
/// An event as given by the user (reference EventInput). It is normalized into a <see cref="CalendarEvent"/>.
/// </summary>
/// <remarks>
/// <see cref="AllDay"/> left null means a timed event, as with a JS Date in the reference. Use
/// <see cref="FromIso"/> to have it inferred from date-only strings like the reference does.
/// </remarks>
public sealed class EventInput
{
    /// <summary>String or number; turned into a string. Generated when null.</summary>
    public object? Id { get; set; }

    /// <summary>Required: an input without a start is skipped.</summary>
    public DateTime? Start { get; set; }

    /// <summary>Null means no length (or one day for an all-day event).</summary>
    public DateTime? End { get; set; }

    /// <summary>Whether the event is all-day; null means a timed event.</summary>
    public bool? AllDay { get; set; }
    /// <summary>The text of the event; null means empty.</summary>
    public string? Title { get; set; }
    /// <summary>Whether the event can be dragged and resized; null leaves it to the options (option editable).</summary>
    public bool? Editable { get; set; }
    /// <summary>Whether the event can be dragged; null leaves it to option eventStartEditable, then to <see cref="Editable"/>.</summary>
    public bool? StartEditable { get; set; }
    /// <summary>Whether the event can be resized; null leaves it to option eventDurationEditable, then to <see cref="Editable"/>.</summary>
    public bool? DurationEditable { get; set; }
    /// <summary>The ids of the resources the event belongs to (strings or numbers; turned into strings).</summary>
    public IEnumerable<object>? ResourceIds { get; set; }
    /// <summary>How the event is rendered; null means a normal event. Use <see cref="EventDisplay.Background"/> for a background event.</summary>
    public EventDisplay? Display { get; set; }
    /// <summary>In timeline views, the events of a row with the same group are laid out together as one unit (string or number; turned into a string).</summary>
    public object? LayoutGroup { get; set; }

    /// <summary>Shorthand for <see cref="BackgroundColor"/>.</summary>
    public string? Color { get; set; }

    /// <summary>The background color as CSS text ("#RRGGBB", "red"); null means the color of the resource, then of the color options, then of the theme.</summary>
    public string? BackgroundColor { get; set; }
    /// <summary>The text color as CSS text; null means the color of the resource, then of option eventTextColor, then of the theme.</summary>
    public string? TextColor { get; set; }
    /// <summary>The class names of the event (reference classNames). They are carried as data: the built-in drawing does not use them.</summary>
    public IEnumerable<string>? ClassNames { get; set; }
    /// <summary>Application data carried with the event (reference extendedProps); it is copied into the event.</summary>
    public IDictionary<string, object?>? ExtendedProps { get; set; }

    /// <summary>
    /// Create an input from ISO 8601 strings. As in the reference, the event is all-day when the start
    /// and the end (if any) are date-only strings such as "2026-11-03".
    /// </summary>
    public static EventInput FromIso(string start, string? end = null, string? title = null)
    {
        var startDate = DateMath.ParseIso(start, out var startDateOnly);
        DateTime? endDate = null;
        var endDateOnly = true;
        if (end != null)
        {
            endDate = DateMath.ParseIso(end, out endDateOnly);
        }
        return new EventInput
        {
            Start = startDate,
            End = endDate,
            AllDay = startDateOnly && endDateOnly,
            Title = title,
        };
    }
}
