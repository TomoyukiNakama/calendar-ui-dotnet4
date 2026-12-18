using System;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>
/// A normalized event (reference Calendar.Event). Dates are wall times, the end is exclusive.
/// Immutable: create a modified copy with a <c>with</c> expression and pass it to UpdateEvent.
/// </summary>
public sealed record CalendarEvent
{
    public string Id { get; init; } = "";
    public DateTime Start { get; init; }
    public DateTime End { get; init; }
    public bool AllDay { get; init; }
    public string Title { get; init; } = "";
    /// <summary>The ids of the resources the event belongs to; resource views show it in their columns or rows.</summary>
    public IReadOnlyList<string> ResourceIds { get; init; } = Array.Empty<string>();
    public bool? Editable { get; init; }
    public bool? StartEditable { get; init; }
    public bool? DurationEditable { get; init; }
    public EventDisplay Display { get; init; } = EventDisplay.Auto;
    public string? LayoutGroup { get; init; }
    public string? BackgroundColor { get; init; }
    public string? TextColor { get; init; }
    public IReadOnlyList<string> ClassNames { get; init; } = Array.Empty<string>();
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
