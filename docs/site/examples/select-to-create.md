# Select to create

This example lets the user drag over empty days or time slots to select a range, and creates an event for the selected range. Use it as the starting point of a "new appointment" flow.

![A selected time range in the week view](/images/en/select.png)

## Code

The notification for a finished selection is called `Select` in Avalonia and WPF and `DatesSelected` in WinForms (a WinForms control already has a `Select()` method).

::: code-group

```csharp [Avalonia]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;

calendar.Select += (sender, e) =>
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "New event",
        Start = e.Start,
        End = e.End,
        AllDay = e.AllDay,
        ResourceIds = e.Resource != null ? new object[] { e.Resource.Id } : null,
    });
    calendar.Engine.Unselect();   // remove the highlight of the selection
};
```

```csharp [WinForms]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;

calendar.DatesSelected += (sender, e) =>
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "New event",
        Start = e.Start,
        End = e.End,
        AllDay = e.AllDay,
        ResourceIds = e.Resource != null ? new object[] { e.Resource.Id } : null,
    });
    calendar.Engine.Unselect();   // remove the highlight of the selection
};
```

```csharp [WPF]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;

calendar.Select += (sender, e) =>
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "New event",
        Start = e.Start,
        End = e.End,
        AllDay = e.AllDay,
        ResourceIds = e.Resource != null ? new object[] { e.Resource.Id } : null,
    });
    calendar.Engine.Unselect();   // remove the highlight of the selection
};
```

:::

To be told when a selection goes away (same for all three UIs):

```csharp
calendar.Engine.Unselected += (sender, e) => System.Diagnostics.Debug.WriteLine("Selection cleared");
```

## How it works

- [`Selectable`](../options/interaction.md#selectable) turns range selection on. In day cells and the all-day row the selection grows by whole days; in time slots it grows by the step of [`SnapDuration`](../options/interaction.md#snapduration).
- [`Select` / `DatesSelected`](../reference/notifications.md) is raised when the user releases the button. Its argument (`SelectEventArgs`) has `Start`, `End` (exclusive: for a selection of days it is 00:00 of the day after the last day), `StartStr` / `EndStr`, `AllDay`, `View` and, in resource views, `Resource` (since v1.4).
- [`AddEvent`](../reference/methods.md) adds the event. Because `End` is exclusive in both places, `e.Start` and `e.End` can be passed on as they are.
- `Engine.Unselect()` clears the selection in code. The selection otherwise stays highlighted after the notification.

The dates are wall-clock times (`DateTime` with `Kind=Unspecified`).

## Notes

- The selection is cleared, and `Engine.Unselected` is raised, when the user clicks elsewhere in the calendar ([`UnselectAuto`](../options/interaction.md#unselectauto), `true` by default), when a new drag, resize or selection starts, and when you call `Unselect()`. Set `calendar.UnselectAuto = false;` to keep the selection on clicks.
- A press that moves less than [`SelectMinDistance`](../options/interaction.md#selectmindistance) is a click and raises `DateClick` instead.
- List views do not support selection. In a resource view the selection stays inside the resource it started in.
- If you pass an `ObservableCollection<EventInput>` to `Events` (Avalonia, WPF) / `CalendarEvents` (WinForms), add the new event to that collection instead of calling `AddEvent`; otherwise it is lost the next time the collection changes.
- The color of the selection is [`SelectBackgroundColor`](../options/interaction.md#selectbackgroundcolor). To refuse certain ranges, use `SelectConstraint` ([Drag constraints](./drag-constraints.md)).

## See also

- [Tutorial 4: Drag, resize and select](../tutorial/04-editing.md)
- [Click events](./click-events.md)
- [Drag constraints](./drag-constraints.md)
- [Interaction options](../options/interaction.md)
