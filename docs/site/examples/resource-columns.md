# Resource columns

Since v1.4. This example splits the time grid into one column per resource: a meeting room, a person, a machine. Use it when the question is "who or what is busy at this time of the day".

![One column per resource](/images/en/resource-columns.png)

## Code

Create the resources and the events. An event names its resources in `ResourceIds`. This part is the same for all three UIs.

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "Room B", EventBackgroundColor = "#00B894" },
    new ResourceInput { Id = "c", Title = "Room C" },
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
        Id = "all-hands", Title = "All hands",       // shown in two rooms
        Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
        ResourceIds = new object[] { "a", "b" },
    },
};

calendar.View = BuiltInViews.ResourceTimeGridWeek;
calendar.DatesAboveResources = true;     // dates on top, resources below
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

## How it works

- [`CalendarResources`](../options/resources.md#resources) is the list of resources (the option is called `Resources`; the control property has a different name because Avalonia and WPF controls already have a `Resources` property). Each [`ResourceInput`](../reference/resource-object.md) needs an `Id`; `Title` is shown in the header.
- `ResourceIds` of [`EventInput`](../reference/event-object.md) lists the resources of an event. An event with several ids appears in each of those columns.
- The views `resourceTimeGridDay` and `resourceTimeGridWeek` ([`View`](../options/view-toolbar.md#view)) show one column per resource. The day view has one header row with the resource names.
- [`DatesAboveResources`](../options/resources.md#datesaboveresources) decides the order of the columns in the week view:

  | Value | Upper header row | Lower header row | Columns |
  |---|---|---|---|
  | `false` (default) | resources | dates | Room A Sunday to Saturday, Room B Sunday to Saturday, ... |
  | `true` | dates | resources | Sunday A, B, C; Monday A, B, C; ... |

## Notes

- An event without `ResourceIds`, or with ids that match no resource, is not shown in resource views. It is shown in the other views.
- Nested resources (`Children`) all become columns in these views, parents and children alike.
- The time options of the time grid ([`SlotDuration`](../options/time-grid.md#slotduration), [`SlotMinTime`](../options/time-grid.md#slotmintime), ...) apply here as well.
- On the toolbar, the built-in text of a view button is the name of its period ("Day", "Week"), so a resource view cannot be told apart from a normal one. Name the buttons with [`ButtonText`](../options/view-toolbar.md#buttontext) (needs `using System.Collections.Generic;`):

  ```csharp
  calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title",
      "timeGridWeek resourceTimeGridDay,resourceTimeGridWeek");
  calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
  {
      [BuiltInViews.ResourceTimeGridDay] = "Rooms",
      [BuiltInViews.ResourceTimeGridWeek] = "Rooms (week)",
  });
  ```

## See also

- [Tutorial 7: Resources](../tutorial/07-resources.md)
- [Resource timeline](./resource-timeline.md)
- [Drag between resources](./drag-between-resources.md)
- [Resources options](../options/resources.md)
