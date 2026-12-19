# Drag between resources

Since v1.4. In a resource view the user can drag an event to the column or row of another resource, for example to move a meeting to another room. This example reports the move and keeps events out of one of the resources.

## Code

Create the resources and the events. This part is the same for all three UIs.

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "Room A" },
    new ResourceInput { Id = "b", Title = "Room B" },
    new ResourceInput { Id = "lobby", Title = "Lobby" },
};

var events = new[]
{
    new EventInput
    {
        Id = "review", Title = "Design review",
        Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 14, 0, 0),
        ResourceIds = new object[] { "a" },
    },
    new EventInput
    {
        Id = "all-hands", Title = "All hands",
        Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
        ResourceIds = new object[] { "a", "b" },
    },
};

calendar.View = BuiltInViews.ResourceTimeGridDay;
calendar.GotoDate(new DateTime(2026, 12, 10));
```

::: code-group

```csharp [Avalonia]
calendar.Events = events;
```

```csharp [WinForms]
calendar.CalendarEvents = events;
```

```csharp [WPF]
calendar.Events = events;
```

:::

Turn editing on, listen for the drop and refuse one resource. This part is also the same for all three UIs. It needs `using System.Diagnostics;` and `using System.Linq;`.

```csharp
calendar.Editable = true;

calendar.EventDrop += (sender, e) =>
{
    if (e.NewResource != null)
    {
        Debug.WriteLine(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        Debug.WriteLine("ResourceIds are now: " + string.Join(", ", e.Event.ResourceIds));
    }
};

// Events cannot be moved to the lobby
calendar.Engine.SetOptions(o => o.DragConstraint = info => !info.Event.ResourceIds.Contains("lobby"));
```

## How it works

- [`Editable`](../options/interaction.md#editable) is all that is needed. In a resource view a drag can change the resource and the time in one go.
- When an event is dropped on another resource, the resource it was dragged from is removed from its `ResourceIds` and the target is added. The other resources of the event stay: an event of the resources `a` and `b` that is dragged from the column of `a` to a resource `c` ends up with `b` and `c`.
- [`EventDrop`](../reference/notifications.md) has `OldResource` and `NewResource` for this case. Both are `null` when only the time changed within the same resource, and in views without resources.
- `e.Revert()` puts back the dates and the resources.
- [`DragConstraint`](../options/interaction.md#dragconstraint) receives the event as it would be after the move, so `info.Event.ResourceIds` already contains the target resource.

## Notes

- Resizing and selecting stay inside the resource they started in, even when the pointer moves over another one.
- `DateClick` and `Select` (`DatesSelected` in WinForms) have a `Resource` property with the resource of the clicked or selected column or row. Use it to create an event in the right resource; see [Select to create](./select-to-create.md).
- Save `e.Event.ResourceIds` together with `Start` and `End` when you store the change; see [Confirm and revert](./confirm-and-revert.md).
- The same works in the resource timeline views, where the event is dragged to another row.

## See also

- [Drag and resize](./drag-and-resize.md)
- [Drag constraints](./drag-constraints.md)
- [Resource columns](./resource-columns.md)
- [Resource timeline](./resource-timeline.md)
