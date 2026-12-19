# Nested resources

Since v1.4. Resources can have child resources: buildings with rooms, teams with people. In the resource timeline the children are indented under their parent, and the user can collapse and expand each parent. This example also expands and collapses in code and reacts to the change.

![A resource timeline with nested resources](/images/en/resource-timeline.png)

## Code

Events are not needed to see the tree, so the code only sets up resources. It is the same for all three UIs (`Debug` needs `using System.Diagnostics;`).

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput
    {
        Id = "main", Title = "Main building",
        Children = new[]
        {
            new ResourceInput { Id = "a", Title = "Room A" },
            new ResourceInput { Id = "b", Title = "Room B" },
        },
    },
    new ResourceInput
    {
        Id = "annex", Title = "Annex",
        Expanded = false,                // this one starts collapsed
        Children = new[]
        {
            new ResourceInput { Id = "c", Title = "Room C" },
        },
    },
};

calendar.View = BuiltInViews.ResourceTimelineDay;
calendar.ResourcesInitiallyExpanded = true;   // the default: parents without Expanded start open

// Raised when the user presses the button of a parent, and when the state is changed in code
calendar.ResourceExpandChanged += (sender, e) =>
    Debug.WriteLine(e.Resource.Title + (e.Expanded ? " expanded" : " collapsed"));
```

To expand or collapse in code, for example from a "Collapse all" button, use the engine:

```csharp
CalendarEngine engine = calendar.Engine;
foreach (CalendarResource resource in engine.Resources)
{
    if (resource.Children.Count > 0) engine.SetResourceExpanded(resource, false);
}

CalendarResource main = engine.GetResourceById("main");
if (main != null)
{
    bool expanded = engine.IsResourceExpanded(main);   // false
    Debug.WriteLine(expanded);
}
```

## How it works

- `Children` of [`ResourceInput`](../reference/resource-object.md) holds the child resources. They can be nested to any depth. Children are listed right after their parent.
- In the resource timeline views, a parent row has a button that shows "−" when it is open and "+" when it is closed.
- Whether a parent starts open is decided by its `Expanded`. When that is `null`, [`ResourcesInitiallyExpanded`](../options/resources.md#resourcesinitiallyexpanded) decides (`true` by default).
- [`ResourceExpandChanged`](../reference/notifications.md) exists on the control in all three UIs, with the same name. Its argument has `Resource`, `Expanded` and `View`.
- `GetResourceById`, `SetResourceExpanded` and `IsResourceExpanded` are [methods](../reference/methods.md) of `calendar.Engine`. `Engine.Resources` returns all resources, children included, each parent followed by its children.
- The resources you receive are [`CalendarResource`](../reference/resource-object.md) objects. Besides the values you passed, they have `Level` (0 at the top), `Parent` and `Children`.

## Notes

- The resource time grid views (`resourceTimeGridDay`, `resourceTimeGridWeek`) do not show a tree: parents and children all become columns, and nothing can be collapsed.
- Assigning a new list of resources (or changing an `ObservableCollection<ResourceInput>`) resets every parent to its initial state.
- An event assigned to a parent is shown in the row of the parent only, not in the rows of its children. A child does not inherit the event color of its parent.
- The symbols of the button can be changed with the keys `expand` and `collapse` of [`Icons`](../options/view-toolbar.md#icons), and its tooltip with the same keys of [`ButtonText`](../options/view-toolbar.md#buttontext).
- With [`FilterResourcesWithEvents`](../options/resources.md#filterresourceswithevents) turned on, children that have events are shown even when their parent is collapsed; see [Filter resources](./filter-resources.md).

## See also

- [Resource timeline](./resource-timeline.md)
- [Filter resources](./filter-resources.md)
- [Resource](../reference/resource-object.md)
- [Resources options](../options/resources.md)
