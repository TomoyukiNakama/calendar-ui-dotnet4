using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CalendarUI;

/// <summary>
/// A resource as given by the user (reference ResourceInput): a room, a person, … that events are assigned to
/// with <see cref="EventInput.ResourceIds"/>. It is normalized into a <see cref="CalendarResource"/>.
/// </summary>
public sealed class ResourceInput
{
    /// <summary>String or number; turned into a string (an empty string when null).</summary>
    public object? Id { get; set; }

    /// <summary>The text shown for the resource in headers and the timeline sidebar; an empty text when null.</summary>
    public string? Title { get; set; }

    /// <summary>The background color of the resource's events that have none of their own, as CSS text.</summary>
    public string? EventBackgroundColor { get; set; }

    /// <summary>The text color of the resource's events that have none of their own, as CSS text.</summary>
    public string? EventTextColor { get; set; }

    /// <summary>Whether the children are shown in resource timeline views; null means resourcesInitiallyExpanded.</summary>
    public bool? Expanded { get; set; }

    /// <summary>Nested resources (shown as a tree in resource timeline views).</summary>
    public IEnumerable<ResourceInput>? Children { get; set; }

    /// <summary>Custom data of the resource; copied into <see cref="CalendarResource.ExtendedProps"/>.</summary>
    public IDictionary<string, object?>? ExtendedProps { get; set; }
}

/// <summary>
/// A normalized resource (reference Calendar.Resource, lib/resources.js createResource), with its place in the tree.
/// </summary>
public sealed class CalendarResource
{
    internal CalendarResource(ResourceInput input, int level, CalendarResource? parent)
    {
        Id = input.Id != null ? Convert.ToString(input.Id, CultureInfo.InvariantCulture) ?? "" : "";
        Title = input.Title ?? "";
        EventBackgroundColor = input.EventBackgroundColor;
        EventTextColor = input.EventTextColor;
        Expanded = input.Expanded;
        ExtendedProps = input.ExtendedProps != null
            ? new Dictionary<string, object?>(input.ExtendedProps)
            : CalendarEvent.EmptyProps;
        Level = level;
        Parent = parent;
    }

    /// <summary>The id that events name in their <see cref="CalendarEvent.ResourceIds"/> (empty when the input had none).</summary>
    public string Id { get; }

    /// <summary>The text shown for the resource, unless resourceLabelContent gives another one.</summary>
    public string Title { get; }

    /// <summary>The background color of the resource's events that have none of their own, as CSS text.</summary>
    public string? EventBackgroundColor { get; }

    /// <summary>The text color of the resource's events that have none of their own, as CSS text.</summary>
    public string? EventTextColor { get; }

    /// <summary>The expanded state given in the input; see <see cref="CalendarEngine.IsResourceExpanded"/> for the current one.</summary>
    public bool? Expanded { get; }

    /// <summary>Custom data of the resource, copied from the input.</summary>
    public IReadOnlyDictionary<string, object?> ExtendedProps { get; }

    /// <summary>The depth in the tree: 0 for top-level resources.</summary>
    public int Level { get; }

    /// <summary>The resource this one is a child of; null for top-level resources.</summary>
    public CalendarResource? Parent { get; }

    /// <summary>The direct children of the resource.</summary>
    public IReadOnlyList<CalendarResource> Children { get; private set; } = Array.Empty<CalendarResource>();

    /// <summary>The title, or the id when the title is empty.</summary>
    public override string ToString() => Title.Length > 0 ? Title : Id;

    /// <summary>
    /// Normalize the inputs into a flat list in tree order (lib/resources.js createResources): every resource
    /// is followed by its children.
    /// </summary>
    public static IReadOnlyList<CalendarResource> CreateResources(IEnumerable<ResourceInput>? inputs)
    {
        var flat = new List<CalendarResource>();
        Create(inputs ?? Enumerable.Empty<ResourceInput>(), 0, null, flat);
        return flat;
    }

    private static List<CalendarResource> Create(IEnumerable<ResourceInput> inputs, int level, CalendarResource? parent,
        List<CalendarResource> flat)
    {
        var result = new List<CalendarResource>();
        foreach (var input in inputs)
        {
            if (input == null) continue;
            var resource = new CalendarResource(input, level, parent);
            result.Add(resource);
            flat.Add(resource);
            if (input.Children != null) resource.Children = Create(input.Children, level + 1, resource, flat);
        }
        return result;
    }
}

/// <summary>What the resourceLabelContent option gets: the resource, and the date in views showing it under a date.</summary>
/// <param name="Resource">The resource to give a label for.</param>
/// <param name="Date">The day of the column the label is shown for, in views that show resources under dates; null otherwise.</param>
/// <param name="View">The current view.</param>
public sealed record ResourceLabelInfo(CalendarResource Resource, DateTime? Date, CalendarView View);
