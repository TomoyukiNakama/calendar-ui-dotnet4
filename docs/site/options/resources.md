# Resources

Resources are the things or people events belong to: meeting rooms, staff, vehicles. These options give the calendar its resources and control the resource views (`resourceTimeGrid...`, where each resource is a column, and `resourceTimeline...`, where each resource is a row). All of them exist since v1.4.

What a resource is made of is described in [Resource](../reference/resource-object.md); the tutorial step [Resources](../tutorial/07-resources.md) builds a resource view from the beginning.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`Resources`](#resources) | empty | The resources |
| [`DatesAboveResources`](#datesaboveresources) | `false` | Dates above the resources in resource time grids |
| [`FilterEventsWithResources`](#filtereventswithresources) | `false` | Hide the events that belong to no resource |
| [`FilterResourcesWithEvents`](#filterresourceswithevents) | `false` | Hide the resources without events |
| [`ResourceLabelContent`](#resourcelabelcontent) | `null` (the title) | A function that returns the label of a resource |
| [`ResourcesInitiallyExpanded`](#resourcesinitiallyexpanded) | `true` | Resources with children start expanded |

The four switches, set together:

```csharp
engine.SetOptions(o =>
{
    o.DatesAboveResources = true;           // week time grid: dates above, resources below
    o.FilterResourcesWithEvents = true;     // hide the resources without events in the shown range
    o.FilterEventsWithResources = true;     // hide the events that belong to no resource
    o.ResourcesInitiallyExpanded = false;   // resource timelines start with the children hidden
});
```

## Resources

The resources of the calendar.

- **Type**: `IReadOnlyList<ResourceInput>`
- **Default**: empty
- **Control property**: Avalonia `CalendarResources`, WinForms `CalendarResources`, WPF `CalendarResources` (type `IEnumerable<ResourceInput>`)
- **Since**: v1.4
- **EventCalendar (JavaScript) name**: `resources`

The control property is called `CalendarResources` because Avalonia and WPF controls already have a `Resources` property (the resource dictionary for styles and brushes). WinForms uses the same name to match.

```csharp
calendar.CalendarResources = resources;
```

```csharp
engine.SetOption(CalendarOptionKeys.Resources, new[]
{
    new ResourceInput { Id = "a", Title = "Room A" },
    new ResourceInput { Id = "b", Title = "Room B" },
});
```

- Resources are shown in the order of the list. A resource can have `Children`; children follow their parent.
- An event belongs to the resources whose `Id` is in its `ResourceIds`.
- With an `ObservableCollection<ResourceInput>`, the control follows the collection when items are added, removed or replaced. Changing a property of a `ResourceInput` that was already passed does not update the display; replace the item or assign a new list.
- Assigning a new list (or a change of the collection) puts the expanded state of resource timelines back to its initial state.
- With no resources at all, or when filtering leaves none, a resource view shows a single column or row without a name.
- `null` is the same as an empty list.

The resources the calendar holds (as `CalendarResource` objects) are `engine.Resources`.

## DatesAboveResources

In resource time grids that show more than one day, whether the dates are in the upper header row and the resources below them.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `DatesAboveResources`, WinForms `DatesAboveResources`, WPF `DatesAboveResources`
- **Since**: v1.4
- **EventCalendar (JavaScript) name**: `datesAboveResources`

| Value | Upper row | Lower row | Order of the columns in `resourceTimeGridWeek` |
|---|---|---|---|
| `false` | Resources | Dates | Room A Sunday to Saturday, then Room B Sunday to Saturday ... |
| `true` | Dates | Resources | Sunday for rooms A, B ..., then Monday for rooms A, B ... |

`resourceTimeGridDay` shows one day, so its header has a single row with the resource names. Resource timelines are not affected.

```csharp
calendar.DatesAboveResources = true;
```

See also the [Resource columns](../examples/resource-columns.md) example.

## FilterEventsWithResources

Whether events that belong to none of the resources are hidden.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `FilterEventsWithResources`, WinForms `FilterEventsWithResources`, WPF `FilterEventsWithResources`
- **Since**: v1.4
- **EventCalendar (JavaScript) name**: `filterEventsWithResources`

An event belongs to no resource when its `ResourceIds` is empty or contains only ids that are not in [`Resources`](#resources).

The option applies to **every view**, the month and list views included. (Resource views never show such events, with or without this option, because they have no column or row for them.)

```csharp
calendar.FilterEventsWithResources = true;
```

## FilterResourcesWithEvents

In resource views, whether resources without events in the displayed period are hidden.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `FilterResourcesWithEvents`, WinForms `FilterResourcesWithEvents`, WPF `FilterResourcesWithEvents`
- **Since**: v1.4
- **EventCalendar (JavaScript) name**: `filterResourcesWithEvents`

- The columns or rows change as the user moves to another period.
- Background events (`Display = EventDisplay.Background`) do not count as events here.
- In resource timelines, **every resource that has events is shown, even a child of a collapsed parent**: this filter wins over the expanded state. A parent without events is hidden, so children can appear without their parent.

```csharp
calendar.FilterResourcesWithEvents = true;
```

See also the [Filter resources](../examples/filter-resources.md) example.

## ResourceLabelContent

A function that returns the text of a resource's label.

- **Type**: `Func<ResourceLabelInfo, string>`
- **Default**: `null` (the `Title` of the resource)
- **Control property**: none; set it with `Engine.SetOption`
- **Since**: v1.4
- **EventCalendar (JavaScript) name**: `resourceLabelContent`

| Property of `ResourceLabelInfo` | Content |
|---|---|
| `Resource` | The resource the label is for (a `CalendarResource`) |
| `Date` | The day of the column, where resources are listed under dates ([`DatesAboveResources`](#datesaboveresources) in the week view); otherwise `null` |
| `View` | The current view |

Return `null` for a resource to keep its `Title`.

```csharp
engine.SetOption(CalendarOptionKeys.ResourceLabelContent, info =>
    info.Resource.ExtendedProps.ContainsKey("capacity")
        ? $"{info.Resource.Title} ({info.Resource.ExtendedProps["capacity"]} seats)"
        : null);   // null: the Title of the resource
```

## ResourcesInitiallyExpanded

In resource timelines, whether resources that have children start with their children visible.

- **Type**: `bool`
- **Default**: `true`
- **Control property**: Avalonia `ResourcesInitiallyExpanded`, WinForms `ResourcesInitiallyExpanded`, WPF `ResourcesInitiallyExpanded`
- **Since**: v1.4
- **EventCalendar (JavaScript) name**: `resourcesInitiallyExpanded`

- A resource whose own `Expanded` is set (`true` or `false`) follows that value; the option applies to the resources where `Expanded` is `null`.
- The user expands and collapses a resource with the button in its row; from code, use `engine.SetResourceExpanded` (see [Methods](../reference/methods.md)). Each change raises the `ResourceExpandChanged` notification.
- Resource time grids have no expanding: every resource, parent or child, is a column.

```csharp
calendar.ResourcesInitiallyExpanded = false;
```

See also the [Nested resources](../examples/nested-resources.md) example.
