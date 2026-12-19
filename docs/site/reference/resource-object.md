# Resource

A resource is something or someone that events belong to: a meeting room, a person, a machine, a vehicle. Resource
views show one column or one row per resource. Resources are available since v1.4.

As with events, there are two types, both in the namespace `CalendarUI`:

- **`ResourceInput`** is what you give to the calendar.
- **`CalendarResource`** is what you get back, in notifications and from `Engine`.

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "Room B" },
};
calendar.View = BuiltInViews.ResourceTimeGridDay;
```

The property is called `CalendarResources` in all three UIs (Avalonia and WPF controls already have a `Resources`
property for styles and brushes). On `Engine` the option is called `Resources`.

An event is put into a resource by naming the resource's id in `EventInput.ResourceIds`:

```csharp
var review = new EventInput
{
    Id = "review", Title = "Design review",
    Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 14, 0, 0),
    ResourceIds = new object[] { "a" },
};
```

## ResourceInput

| Property | Type | Meaning |
|---|---|---|
| `Id` | `object` | Identifies the resource. Give a string or a number; it is turned into a string (`2` and `"2"` are the same). Events name this value in `ResourceIds`. Always set it |
| `Title` | `string` | The name shown in headers and in the side column of timelines |
| `EventBackgroundColor` | `string` | The background color of this resource's events that have no color of their own (`"#RRGGBB"` or a color name) |
| `EventTextColor` | `string` | The text color of those events |
| `Children` | `IEnumerable<ResourceInput>` | Nested resources. Any depth |
| `Expanded` | `bool?` | Whether the children are shown at first in resource timeline views. `null` (the default) follows the option `ResourcesInitiallyExpanded` |
| `ExtendedProps` | `IDictionary<string, object>` | Your own data, such as the number of seats. The calendar does not look at it |

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput
    {
        Id = "main", Title = "Main building", EventBackgroundColor = "#636E72",
        Children = new[]
        {
            new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "b", Title = "Room B", EventBackgroundColor = "#00B894", EventTextColor = "#000000" },
        },
    },
    new ResourceInput
    {
        Id = "c", Title = "Room C",
        ExtendedProps = new Dictionary<string, object> { ["capacity"] = 12 },
    },
};
```

- Resources are shown in the order you give them. Children follow their parent.
- With an `ObservableCollection<ResourceInput>`, adding and removing items is reflected on screen. Changing a
  property of a `ResourceInput` you already passed is not: assign a new list or replace the item in the collection.
- Giving a new list puts every resource back to its initial expanded or collapsed state.
- A child does not inherit the colors of its parent. Set `EventBackgroundColor` on the child as well.

### Nesting in the views

- Resource time grids (`resourceTimeGridDay`, `resourceTimeGridWeek`) show every resource as a column, parents and
  children alike.
- Resource timelines (`resourceTimelineDay` and the others) show children indented under their parent, and the
  parent's row has a button to expand and collapse them.
- An event assigned to a parent is shown in the parent's column or row only, not in its children.

## CalendarResource

You receive `CalendarResource` objects in the arguments of notifications (`e.Resource` of `DateClick` and `Select`,
`e.OldResource` / `e.NewResource` of `EventDrop`, `e.Resource` of `ResourceExpandChanged`), in the argument of the
option `ResourceLabelContent`, and from `Engine.Resources` and `Engine.GetResourceById`. They are read-only.

| Property | Type | Meaning |
|---|---|---|
| `Id` | `string` | The id as a string. Empty when the input had none |
| `Title` | `string` | The name. Never `null` |
| `EventBackgroundColor` | `string` | As given in the input, or `null` |
| `EventTextColor` | `string` | As given in the input, or `null` |
| `Expanded` | `bool?` | The value given in the input. For the current state use `Engine.IsResourceExpanded` |
| `ExtendedProps` | `IReadOnlyDictionary<string, object>` | A copy of your data |
| `Level` | `int` | The depth in the tree: 0 for a top-level resource |
| `Parent` | `CalendarResource` | The parent, or `null` for a top-level resource |
| `Children` | `IReadOnlyList<CalendarResource>` | The direct children |

`ToString()` gives the title, or the id when the title is empty.

```csharp
CalendarEngine engine = calendar.Engine;

// All resources, each one followed by its children
foreach (CalendarResource resource in engine.Resources)
{
    Debug.WriteLine(new string(' ', resource.Level * 2) + resource.Title + " (" + resource.Id + ")");
}

// One resource and its custom data
CalendarResource roomC = engine.GetResourceById("c");
if (roomC != null && roomC.ExtendedProps.ContainsKey("capacity"))
{
    Debug.WriteLine(roomC.Title + ": " + roomC.ExtendedProps["capacity"] + " seats");
}
```

## Resources in notifications

In resource views, clicks and selections tell you the resource of the column or row. In other views `Resource` is
`null`.

```csharp
CalendarEngine engine = calendar.Engine;
engine.DateClick += (sender, e) =>
    Debug.WriteLine(e.Date + " " + (e.Resource != null ? e.Resource.Title : ""));
engine.EventDrop += (sender, e) =>
{
    if (e.NewResource != null)
    {
        Debug.WriteLine(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        Debug.WriteLine("New ResourceIds: " + string.Join(", ", e.Event.ResourceIds));
    }
};
```

When an event is dragged to another resource, the old resource is taken out of its `ResourceIds` and the new one is
added; other resources of the event stay. An event in `a` and `b` that is dragged from the column of `a` to `c`
ends up in `b` and `c`.

## Related pages

- [Tutorial: Resources](../tutorial/07-resources.md)
- [Options: Resources](../options/resources.md)
- Examples: [Resource columns](../examples/resource-columns.md), [Resource timeline](../examples/resource-timeline.md),
  [Nested resources](../examples/nested-resources.md), [Drag between resources](../examples/drag-between-resources.md)
- [Methods](methods.md): `GetResourceById`, `SetResourceExpanded`, `IsResourceExpanded`
- [Event](event-object.md): `ResourceIds`
