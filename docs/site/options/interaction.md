# Interaction

These options turn on dragging, resizing and selecting with the mouse, and tune how they behave: the time step, the distance before a drag starts, automatic scrolling, and functions that refuse a position.

Clicks need no option. The results of all interactions arrive as notifications (the .NET events of the control, such as `EventClick`, `EventDrop`, `EventResize` and `Select` — `DatesSelected` in WinForms); they are described in [Notifications](../reference/notifications.md). The tutorial step [Drag, resize and select](../tutorial/04-editing.md) introduces these options one by one.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`Editable`](#editable) | `false` | Events can be dragged and resized |
| [`EventStartEditable`](#eventstarteditable) | `null` (follows `Editable`) | Events can be dragged |
| [`EventDurationEditable`](#eventdurationeditable) | `null` (follows `Editable`) | Events can be resized |
| [`EventResizableFromStart`](#eventresizablefromstart) | `false` | Events can be resized from their start too |
| [`EventDragMinDistance`](#eventdragmindistance) | `5` | How far the pointer moves before a drag starts |
| [`Selectable`](#selectable) | `false` | Days and times can be selected by dragging |
| [`SelectMinDistance`](#selectmindistance) | `5` | How far the pointer moves before a selection starts |
| [`SelectBackgroundColor`](#selectbackgroundcolor) | `null` (theme color) | The color of the selection |
| [`SnapDuration`](#snapduration) | `null` (same as `SlotDuration`) | The time step of drags, resizes and selections |
| [`DragConstraint`](#dragconstraint) | `null` | A function that refuses positions while dragging |
| [`ResizeConstraint`](#resizeconstraint) | `null` | A function that refuses sizes while resizing |
| [`SelectConstraint`](#selectconstraint) | `null` | A function that refuses ranges while selecting |
| [`UnselectAuto`](#unselectauto) | `true` | A click elsewhere clears the selection |
| [`DragScroll`](#dragscroll) | `true` | Scroll while dragging near an edge |
| [`Pointer`](#pointer) | `false` | A marker at the time under the pointer |

## Editable

Whether the user can drag events to another day or time and resize them by their edge.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `Editable`, WinForms `Editable`, WPF `Editable`; since v1.1
- **EventCalendar (JavaScript) name**: `editable`

- In time grids, an event moves in steps of [`SnapDuration`](#snapduration) and can change its day. In day grids and in the all-day row it moves by whole days and keeps its time of day. In timelines it moves horizontally. In resource views it can also move to another resource.
- An event cannot be dragged between the all-day row and the time slots.
- Events in list views and in the "+N more" popup cannot be dragged. Background events cannot be moved.
- When the user drops an event, the event in the calendar changes and `EventDrop` is raised; after a resize, `EventResize`. Both can be undone with `Revert()`. The `EventInput` objects you passed in are not changed.
- Pressing Esc during a drag cancels it.

Dragging and resizing can be allowed separately with [`EventStartEditable`](#eventstarteditable) and [`EventDurationEditable`](#eventdurationeditable), and per event with the `Editable`, `StartEditable` and `DurationEditable` properties of `EventInput` (see [Event](../reference/event-object.md)).

```csharp
calendar.Editable = true;
```

```csharp
engine.SetOptions(o =>
{
    o.Editable = true;
    o.EventDurationEditable = false;   // events can be moved, but not resized
});
```

See also the [Drag and resize](../examples/drag-and-resize.md) example.

## EventStartEditable

Whether events can be dragged (moved), decided separately from resizing.

- **Type**: `bool?`
- **Default**: `null` ([`Editable`](#editable) decides)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventStartEditable`

Whether one event can be dragged is the first of these that has a value:

1. The `StartEditable` of the event.
2. This option.
3. The `Editable` of the event.
4. The option [`Editable`](#editable).

::: warning
Once this option has a value, it wins over the `Editable` of single events. To decide per event, leave this option at `null` and use the option `Editable`, or set `StartEditable` on the events.
:::

## EventDurationEditable

Whether events can be resized, decided separately from dragging.

- **Type**: `bool?`
- **Default**: `null` ([`Editable`](#editable) decides)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventDurationEditable`

The order is the same as for [`EventStartEditable`](#eventstarteditable), with `DurationEditable` in place of `StartEditable`: the `DurationEditable` of the event, this option, the `Editable` of the event, the option `Editable`.

The example under [`Editable`](#editable) uses this option to allow moving but not resizing.

## EventResizableFromStart

Whether an event can also be resized by dragging its start.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `EventResizableFromStart`, WinForms `EventResizableFromStart`, WPF `EventResizableFromStart`; since v1.1
- **EventCalendar (JavaScript) name**: `eventResizableFromStart`

| Where | Edge that resizes | With this option also |
|---|---|---|
| Time slots of a time grid | Bottom | Top |
| Day grid, all-day row, timeline | Right | Left |

The option only matters for events that can be resized (see [`Editable`](#editable)).

```csharp
calendar.EventResizableFromStart = true;
```

## EventDragMinDistance

How far the pointer has to move, with the button held down on an event, before a drag or a resize starts.

- **Type**: `double`
- **Default**: `5`
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventDragMinDistance`

A press that is released before this distance is a click and raises `EventClick`.

The unit is the device-independent pixel (1/96 inch) in Avalonia and WPF, and the real pixel in WinForms.

```csharp
engine.SetOptions(o =>
{
    o.SnapDuration = TimeSpan.FromMinutes(15);   // move in steps of 15 minutes
    o.EventDragMinDistance = 10;                 // a drag starts after 10 pixels
    o.SelectMinDistance = 10;                    // and so does a selection
});
```

## Selectable

Whether the user can select days or a time range by dragging over empty space.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `Selectable`, WinForms `Selectable`, WPF `Selectable`; since v1.1
- **EventCalendar (JavaScript) name**: `selectable`

- When the user releases the button, the control raises `Select` (Avalonia, WPF) or `DatesSelected` (WinForms). The name differs because WinForms controls already have a `Select()` method.
- Day cells and the all-day row select whole days; time slots select in steps of [`SnapDuration`](#snapduration).
- List views cannot be selected in. In resource views a selection stays inside the resource it started in.
- A press without movement is still a click (`DateClick`); see [`SelectMinDistance`](#selectmindistance).
- The selection stays highlighted after it is made. It is cleared as described under [`UnselectAuto`](#unselectauto).

```csharp
calendar.Selectable = true;
```

See also the [Select to create](../examples/select-to-create.md) example.

## SelectMinDistance

How far the pointer has to move, with the button held down, before a selection starts.

- **Type**: `double`
- **Default**: `5`
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `selectMinDistance`

A press that is released before this distance is a click and raises `DateClick`.

The unit is the same as for [`EventDragMinDistance`](#eventdragmindistance), and the example there sets this option too.

## SelectBackgroundColor

The color of the selected range.

- **Type**: `string` (a color as text: `"#RRGGBB"` or a name such as `"red"`)
- **Default**: `null` (the `EventBackground` color of the theme)
- **Control property**: Avalonia `SelectBackgroundColor` (`string`), WinForms `SelectBackgroundColor` (`System.Drawing.Color`), WPF `SelectBackgroundColor` (`string`); since v1.1
- **EventCalendar (JavaScript) name**: `selectBackgroundColor`

The selection is filled with a faint version of this color.

::: code-group

```csharp [Avalonia]
calendar.SelectBackgroundColor = "#FFB300";
```

```csharp [WinForms]
calendar.SelectBackgroundColor = Color.Orange;
```

```csharp [WPF]
calendar.SelectBackgroundColor = "#FFB300";
```

:::

```csharp
engine.SetOption(CalendarOptionKeys.SelectBackgroundColor, "#FFB300");
```

In Avalonia and WPF, `null` or an empty string goes back to the theme color; in WinForms, `Color.Empty` does.

## SnapDuration

The time step by which drags, resizes and selections move in views with time slots (time grids and day and week timelines).

- **Type**: `CalendarDuration?`
- **Default**: `null` (the same as [`SlotDuration`](time-grid.md#slotduration), 30 minutes by default)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `snapDuration`

- The time reported by `DateClick` in a time slot is rounded to this step too, and so is the marker of [`Pointer`](#pointer).
- An event cannot be resized to less than one step.
- Day cells always work in whole days.

```csharp
engine.SetOption(CalendarOptionKeys.SnapDuration, CalendarDuration.Parse("00:15"));
```

## DragConstraint

A function that is called for each position while an event is dragged. Returning `false` refuses the position.

- **Type**: `Func<EventChangeEventArgs, bool>`
- **Default**: `null` (every position is allowed)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `dragConstraint`

In the argument, `Event` is the event as it would be at the new position and `OldEvent` is the event before the drag. In resource views, `Event.ResourceIds` already holds the resource under the pointer.

- At a refused position the preview stays at the last allowed position and the cursor shows the "not allowed" sign. Releasing the button there cancels the drag.
- The function runs every time the pointer moves. Keep it fast: no database queries.
- `Revert()` of the argument does nothing here. To ask the user after the drop and undo it, handle `EventDrop` and call its `Revert()`.

```csharp
engine.SetOptions(o =>
{
    // No events on Saturday or Sunday
    o.DragConstraint = info =>
        info.Event.Start.DayOfWeek != DayOfWeek.Saturday && info.Event.Start.DayOfWeek != DayOfWeek.Sunday;

    // Not longer than four hours
    o.ResizeConstraint = info => info.Event.End - info.Event.Start <= TimeSpan.FromHours(4);

    // Nothing before today
    o.SelectConstraint = info => info.Start >= DateTime.Today;
});
```

See also the [Drag constraints](../examples/drag-constraints.md) and [Confirm and revert](../examples/confirm-and-revert.md) examples.

## ResizeConstraint

A function that is called for each size while an event is resized. Returning `false` refuses the size.

- **Type**: `Func<EventChangeEventArgs, bool>`
- **Default**: `null` (every size is allowed)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `resizeConstraint`

In the argument, `Event` is the event with the new start or end and `OldEvent` is the event before the resize. Everything else works as for [`DragConstraint`](#dragconstraint), whose example sets this option too: the preview stays at the last allowed size, and releasing at a refused size cancels the resize.

## SelectConstraint

A function that is called for each range while the user selects. Returning `false` refuses the range.

- **Type**: `Func<SelectEventArgs, bool>`
- **Default**: `null` (every range is allowed)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `selectConstraint`

In the argument, `Start` and `End` are the range as it would be selected (`End` is exclusive), and `Resource` is the resource the selection started in (in resource views). Releasing the button at a refused range discards the selection. The example under [`DragConstraint`](#dragconstraint) sets this option too.

## UnselectAuto

Whether a click elsewhere in the calendar clears the selection.

- **Type**: `bool`
- **Default**: `true`
- **Control property**: Avalonia `UnselectAuto`, WinForms `UnselectAuto`, WPF `UnselectAuto`; since v1.1
- **EventCalendar (JavaScript) name**: `unselectAuto`

With `false`, a click does not clear the selection. It is still cleared when a new drag, resize or selection starts and when your code calls `engine.Unselect()`. Each time the selection is cleared, `Engine.Unselected` is raised.

```csharp
calendar.UnselectAuto = false;
```

## DragScroll

Whether the view scrolls by itself when the pointer comes near its edge during a drag, a resize or a selection.

- **Type**: `bool`
- **Default**: `true`
- **Control property**: Avalonia `DragScroll`, WinForms `DragScroll`, WPF `DragScroll`; since v1.1
- **EventCalendar (JavaScript) name**: `dragScroll`

The nearer the pointer is to the edge, the faster the view scrolls. Timelines scroll in both directions.

```csharp
calendar.DragScroll = false;
```

## Pointer

Whether time grid views show a marker at the time under the pointer.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `Pointer`, WinForms `Pointer`, WPF `Pointer`; since v1.1
- **EventCalendar (JavaScript) name**: `pointer`

The marker is a faint box at the time slot under the pointer, rounded to [`SnapDuration`](#snapduration). It shows the user which time a click would give.

```csharp
calendar.Pointer = true;
```
