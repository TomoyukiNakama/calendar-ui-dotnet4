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

    public bool? AllDay { get; set; }
    public string? Title { get; set; }
    public bool? Editable { get; set; }
    public bool? StartEditable { get; set; }
    public bool? DurationEditable { get; set; }
    /// <summary>The ids of the resources the event belongs to (strings or numbers; turned into strings).</summary>
    public IEnumerable<object>? ResourceIds { get; set; }
    public EventDisplay? Display { get; set; }
    public object? LayoutGroup { get; set; }

    /// <summary>Shorthand for <see cref="BackgroundColor"/>.</summary>
    public string? Color { get; set; }

    public string? BackgroundColor { get; set; }
    public string? TextColor { get; set; }
    public IEnumerable<string>? ClassNames { get; set; }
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
