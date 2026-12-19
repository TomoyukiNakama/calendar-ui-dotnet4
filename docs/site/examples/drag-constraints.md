# Drag constraints

A constraint is a function that says whether a position is allowed while the user drags, resizes or selects. Use it for rules that depend on where the pointer is: no events on weekends, a maximum length, no selection in the past, no overlapping events.

## Code

The three constraints are options without a control property. They are set through the engine, so the code is the same for all three UIs.

```csharp
calendar.Editable = true;
calendar.Selectable = true;

calendar.Engine.SetOptions(o =>
{
    // Do not move events to Saturday or Sunday
    o.DragConstraint = info =>
        info.Event.Start.DayOfWeek != DayOfWeek.Saturday && info.Event.Start.DayOfWeek != DayOfWeek.Sunday;

    // Do not make events longer than 4 hours
    o.ResizeConstraint = info => info.Event.End - info.Event.Start <= TimeSpan.FromHours(4);

    // Do not select anything before today
    o.SelectConstraint = info => info.Start >= DateTime.Today;
});
```

A constraint can look at the other events. This one refuses positions that overlap another event (needs `using System.Linq;`); use it instead of the `DragConstraint` above:

```csharp
CalendarEngine engine = calendar.Engine;
engine.SetOptions(o => o.DragConstraint = info =>
    !engine.GetEvents().Any(other =>
        other.Id != info.Event.Id &&
        other.Start < info.Event.End && other.End > info.Event.Start));
```

## How it works

Each function is called every time the pointer moves during the operation. When it returns `false`, the preview does not advance to that position: it stays at the last allowed one and the cursor changes to "not allowed". If the user releases the button on a refused position, a move or a resize is canceled and a selection is discarded.

| Option | Argument | What it contains |
|---|---|---|
| [`DragConstraint`](../options/interaction.md#dragconstraint) | `EventChangeEventArgs` | `Event` is the event as it would be after the move, `OldEvent` the original. In a resource view, `Event.ResourceIds` is also that of the target |
| [`ResizeConstraint`](../options/interaction.md#resizeconstraint) | `EventChangeEventArgs` | `Event` is the event as it would be after the resize, `OldEvent` the original |
| [`SelectConstraint`](../options/interaction.md#selectconstraint) | `SelectEventArgs` | `Start` and `End` are the candidate range, `Resource` the resource the selection started in |

All dates are wall-clock times (`DateTime` with `Kind=Unspecified`), and `End` is exclusive.

## Notes

- Keep the functions fast: they run on every pointer movement. Do not query a database in them.
- `Revert()` of the argument does nothing inside a constraint.
- A constraint judges positions during the drag. To ask the user after the drop, or to check on a server, use `EventDrop` / `EventResize` and `Revert()` instead ([Confirm and revert](./confirm-and-revert.md)).
- To keep the whole calendar inside a date range, [`ValidRange`](../options/date-navigation.md#validrange) is simpler than a constraint ([Valid range](./valid-range.md)). To forbid moving or resizing an event altogether, use its `Editable` flags ([Drag and resize](./drag-and-resize.md)).
- To remove a constraint, set the option to `null`.

## See also

- [Drag and resize](./drag-and-resize.md)
- [Select to create](./select-to-create.md)
- [Drag between resources](./drag-between-resources.md)
- [Interaction options](../options/interaction.md)
