# Drag and resize

This example lets the user move events by dragging them and change their length by dragging an edge. It also shows how to allow only one of the two, and how to decide it per event.

## Code

Create the events. This part is the same for all three UIs.

```csharp
var events = new[]
{
    // Follows the options: can be moved and resized
    new EventInput
    {
        Id = "review", Title = "Design review",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
    },
    // Can be neither moved nor resized
    new EventInput
    {
        Id = "fixed", Title = "Weekly meeting", Editable = false,
        Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0),
    },
    // Can be moved, but its length cannot be changed
    new EventInput
    {
        Id = "lunch", Title = "Lunch", DurationEditable = false,
        Start = new DateTime(2026, 12, 10, 12, 0, 0), End = new DateTime(2026, 12, 10, 13, 0, 0),
    },
};

calendar.View = BuiltInViews.TimeGridWeek;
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

Turn editing on and listen for the results. This part is also the same for all three UIs (`Debug` needs `using System.Diagnostics;`).

```csharp
calendar.Editable = true;                  // drag to move, drag the end to resize
calendar.EventResizableFromStart = true;   // the start can be dragged too
calendar.Engine.SetOptions(o => o.SnapDuration = TimeSpan.FromMinutes(15));   // move in steps of 15 minutes

calendar.EventDrop += (sender, e) =>
    Debug.WriteLine("Moved: " + e.Event.Title + " " + e.OldEvent.Start + " -> " + e.Event.Start);
calendar.EventResize += (sender, e) =>
    Debug.WriteLine("Resized: " + e.Event.Title + " " + e.Event.Start + " - " + e.Event.End);
```

## How it works

- [`Editable`](../options/interaction.md#editable) allows both moving and resizing. While dragging, the original event is faded and a preview shows the new position.
- [`EventResizableFromStart`](../options/interaction.md#eventresizablefromstart) adds a second handle at the start of the event: the top edge in time slots, the left edge in day cells, the all-day row and timelines. Without it only the end can be dragged.
- [`SnapDuration`](../options/interaction.md#snapduration) is the step for moving, resizing and selecting in time slots. Without it the step is the slot length ([`SlotDuration`](../options/time-grid.md#slotduration), 30 minutes by default). In day cells the step is always one day.
- `Editable`, `StartEditable` and `DurationEditable` of [`EventInput`](../reference/event-object.md) decide it for one event.
- [`EventDrop` and `EventResize`](../reference/notifications.md) are raised after the event has changed. `e.Event` is the event after the change, `e.OldEvent` the event before it.

### Move only, or resize only

[`EventStartEditable`](../options/interaction.md#eventstarteditable) controls moving and [`EventDurationEditable`](../options/interaction.md#eventdurationeditable) controls resizing, independently of `Editable`. They have no control property:

```csharp
calendar.Engine.SetOptions(o =>
{
    o.Editable = true;
    o.EventDurationEditable = false;   // events can be moved, but not resized
});
```

Whether an event can be moved is decided by the first of these that has a value (for resizing, read `Duration` instead of `Start`):

1. `StartEditable` of the event
2. The option `EventStartEditable`
3. `Editable` of the event
4. The option `Editable`

## Notes

- The option `EventStartEditable` wins over `Editable` of an event. If you decide per event, use only the option `Editable`, or set `StartEditable` / `DurationEditable` on the events.
- An event cannot be dragged between the all-day row and the time slots. Events in list views and in the "+N more" popup, and background events, cannot be dragged.
- Pressing Esc while dragging cancels the operation; no `EventDrop` / `EventResize` is raised.
- A drag starts after the pointer has moved [`EventDragMinDistance`](../options/interaction.md#eventdragmindistance) (5 by default); a shorter movement is a click. Near the edge of the view the calendar scrolls automatically ([`DragScroll`](../options/interaction.md#dragscroll)).
- Dragging changes the event inside the calendar, not the `EventInput` objects you passed. See [Confirm and revert](./confirm-and-revert.md) for saving the change.

## See also

- [Tutorial 4: Drag, resize and select](../tutorial/04-editing.md)
- [Drag constraints](./drag-constraints.md)
- [Confirm and revert](./confirm-and-revert.md)
- [Drag between resources](./drag-between-resources.md)
