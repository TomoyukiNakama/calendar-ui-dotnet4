# Click events

This example reacts to clicks on a date and on an event, and to the pointer moving over an event. Use it to open a day, show the details of an event, or update a status bar while the user hovers.

## Code

Clicks need no option. The control reports them with notifications (.NET events), and the code is the same for all three UIs. It needs `using System.Diagnostics;`.

```csharp
// A click on a day of the month view opens that day
calendar.DateClick += (sender, e) =>
{
    Debug.WriteLine("Date: " + e.DateStr + ", allDay=" + e.AllDay + ", view=" + e.View.Type);
    if (e.View.Type == BuiltInViews.DayGridMonth)
    {
        calendar.View = BuiltInViews.TimeGridDay;
        calendar.GotoDate(e.Date);
    }
};

// A click on an event shows its details
calendar.EventClick += (sender, e) =>
{
    Debug.WriteLine("Event: " + e.Event.Id + " " + e.Event.Title + " " + e.Event.Start + " - " + e.Event.End);
};

// The pointer enters and leaves an event (these two are notifications of the engine)
calendar.Engine.EventPointerEnter += (sender, e) => Debug.WriteLine("Enter: " + e.Event.Title);
calendar.Engine.EventPointerLeave += (sender, e) => Debug.WriteLine("Leave: " + e.Event.Title);
```

## How it works

- [`DateClick`](../reference/notifications.md) is raised by a click on an empty place of a day cell, the all-day row or a time slot. Its argument (`DateClickEventArgs`) has:

  | Property | Content |
  |---|---|
  | `Date` | The clicked day at 00:00. In a time slot, the time at the pointer, rounded to the step of [`SnapDuration`](../options/interaction.md#snapduration) |
  | `DateStr` | `Date` as `yyyy-MM-ddTHH:mm:ss` |
  | `AllDay` | `true` where the unit is a day (day cells, the all-day row, timelines with one column per day) |
  | `View` | The current view; `Type` is its name |
  | `Resource` | In a resource view, the resource of the clicked column or row (since v1.4); otherwise `null` |

- [`EventClick`](../reference/notifications.md) is raised by a click on an event. `e.Event` is the clicked event, a [`CalendarEvent`](../reference/event-object.md); your own data is in `e.Event.ExtendedProps`.
- `EventPointerEnter` and `EventPointerLeave` exist only on `calendar.Engine`. When the pointer moves directly from one event to another, the leave of the first event comes before the enter of the second.
- [`View`](../options/view-toolbar.md#view) and [`GotoDate`](../reference/methods.md) switch the view and the date.

All dates are wall-clock times (`DateTime` with `Kind=Unspecified`).

## Notes

- With [`Editable`](../options/interaction.md#editable) or [`Selectable`](../options/interaction.md#selectable) turned on, a press that moves less than [`EventDragMinDistance`](../options/interaction.md#eventdragmindistance) / [`SelectMinDistance`](../options/interaction.md#selectmindistance) is still a click.
- List views have no date click. Their rows and the events in the "+N more" popup can be clicked.
- A click on a day outside [`ValidRange`](../options/date-navigation.md#validrange) is not reported.
- `DateClick` and `EventClick` also exist on `calendar.Engine`. The control passes them on unchanged, so it does not matter where you subscribe.

## See also

- [Tutorial 3: React to clicks](../tutorial/03-clicks.md)
- [Select to create](./select-to-create.md)
- [Drag and resize](./drag-and-resize.md)
- [Notifications](../reference/notifications.md)
