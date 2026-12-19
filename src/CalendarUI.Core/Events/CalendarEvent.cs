using System;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>
/// A normalized event (reference Calendar.Event). Dates are wall times, the end is exclusive.
/// Immutable: create a modified copy with a <c>with</c> expression and pass it to UpdateEvent.
/// </summary>
public sealed record CalendarEvent
{
    /// <summary>The identifier of the event; generated when the input had none.</summary>
    public string Id { get; init; } = "";
    /// <summary>The start of the event, a wall time; midnight for an all-day event.</summary>
    public DateTime Start { get; init; }
    /// <summary>The end of the event, exclusive; for an all-day event the midnight after its last day.</summary>
    public DateTime End { get; init; }
    /// <summary>Whether the event is an all-day event rather than a timed one.</summary>
    public bool AllDay { get; init; }
    /// <summary>The text of the event; empty when the input had none.</summary>
    public string Title { get; init; } = "";
    /// <summary>The ids of the resources the event belongs to; resource views show it in their columns or rows.</summary>
    public IReadOnlyList<string> ResourceIds { get; init; } = Array.Empty<string>();
    /// <summary>Whether the event can be dragged and resized; null leaves it to the options (option editable).</summary>
    public bool? Editable { get; init; }
    /// <summary>Whether the event can be dragged; null leaves it to option eventStartEditable, then to <see cref="Editable"/>.</summary>
    public bool? StartEditable { get; init; }
    /// <summary>Whether the event can be resized; null leaves it to option eventDurationEditable, then to <see cref="Editable"/>.</summary>
    public bool? DurationEditable { get; init; }
    /// <summary>How the event is rendered: as a normal event or as a background event.</summary>
    public EventDisplay Display { get; init; } = EventDisplay.Auto;
    /// <summary>In timeline views, the events of a row with the same group are laid out together as one unit (reference layoutGroup); null means no group.</summary>
    public string? LayoutGroup { get; init; }
    /// <summary>The background color as CSS text ("#RRGGBB", "red"); null means the color of the resource, then of the color options, then of the theme.</summary>
    public string? BackgroundColor { get; init; }
    /// <summary>The text color as CSS text; null means the color of the resource, then of option eventTextColor, then of the theme.</summary>
    public string? TextColor { get; init; }
    /// <summary>The class names of the event (reference classNames). They are carried as data: the built-in drawing does not use them.</summary>
    public IReadOnlyList<string> ClassNames { get; init; } = Array.Empty<string>();
    /// <summary>Application data carried with the event (reference extendedProps); the calendar does not read it.</summary>
    public IReadOnlyDictionary<string, object?> ExtendedProps { get; init; } = EmptyProps;

    internal static readonly IReadOnlyDictionary<string, object?> EmptyProps = new Dictionary<string, object?>();

    /// <summary>
    /// Whether the event intersects [start, end) and, if a resource is given, belongs to it
    /// (reference lib/events.js eventIntersects).
    /// </summary>
    public bool Intersects(DateTime start, DateTime end, string? resourceId = null) =>
        (resourceId == null || Contains(ResourceIds, resourceId)) && Start < end && End > start;

    /// <summary>Back to an input, so that it can be passed to UpdateEvent / AddEvent.</summary>
    public EventInput ToInput() => new()
    {
        Id = Id,
        Start = Start,
        End = End,
        AllDay = AllDay,
        Title = Title,
        Editable = Editable,
        StartEditable = StartEditable,
        DurationEditable = DurationEditable,
        ResourceIds = ResourceIds,
        Display = Display,
        LayoutGroup = LayoutGroup,
        BackgroundColor = BackgroundColor,
        TextColor = TextColor,
        ClassNames = ClassNames,
        ExtendedProps = new Dictionary<string, object?>(ToDictionary(ExtendedProps)),
    };

    private static bool Contains(IReadOnlyList<string> list, string value)
    {
        foreach (var item in list)
        {
            if (item == value) return true;
        }
        return false;
    }

    private static IDictionary<string, object?> ToDictionary(IReadOnlyDictionary<string, object?> source)
    {
        var result = new Dictionary<string, object?>();
        foreach (var pair in source) result[pair.Key] = pair.Value;
        return result;
    }
}
