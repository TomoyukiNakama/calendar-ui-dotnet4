# Resource timeline

Since v1.4. This example shows one row per resource with time running from left to right. Use it when you have many resources, or when you want to compare their bookings over a day, a week, a month or a year.

![A resource timeline of a week](/images/en/resource-timeline-week.png)

## Code

Create the resources and the events. This part is the same for all three UIs (`Dictionary` needs `using System.Collections.Generic;`).

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "Room B", EventBackgroundColor = "#00B894" },
    new ResourceInput
    {
        Id = "c", Title = "Room C",
        ExtendedProps = new Dictionary<string, object> { ["capacity"] = 12 },
    },
};

var events = new[]
{
    new EventInput
    {
        Id = "review", Title = "Design review",
        Start = new DateTime(2026, 12, 10, 13, 0, 0), End = new DateTime(2026, 12, 10, 15, 0, 0),
        ResourceIds = new object[] { "a" },
    },
    new EventInput
    {
        Id = "training", Title = "Training",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 12, 0, 0),
        ResourceIds = new object[] { "c" },
    },
};

calendar.View = BuiltInViews.ResourceTimelineWeek;
calendar.SlotDuration = TimeSpan.FromHours(1);    // one column per hour
calendar.SlotWidth = 40;                          // width of one column (default 32)
calendar.SlotMinTime = TimeSpan.FromHours(8);     // show 8:00 to 20:00 of each day
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.GotoDate(new DateTime(2026, 12, 10));

// Add the capacity to the name of a room
calendar.Engine.SetOptions(o => o.ResourceLabelContent = info =>
    info.Resource.ExtendedProps.ContainsKey("capacity")
        ? $"{info.Resource.Title} ({info.Resource.ExtendedProps["capacity"]} seats)"
        : null);   // null: the Title is shown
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

- The resource timeline views ([`View`](../options/view-toolbar.md#view)) are:

  | View | `BuiltInViews` constant | Shows |
  |---|---|---|
  | `resourceTimelineDay` | `ResourceTimelineDay` | one day, time slots as columns |
  | `resourceTimelineWeek` | `ResourceTimelineWeek` | one week, time slots as columns |
  | `resourceTimelineMonth` | `ResourceTimelineMonth` | one month, one column per day |
  | `resourceTimelineYear` | `ResourceTimelineYear` | one year, one column per day |

- [`SlotWidth`](../options/timeline.md#slotwidth) is the width of one time slot in the day and week views. What does not fit scrolls horizontally. In the month and year views a day is one column that stretches with the width of the control.
- [`SlotDuration`](../options/time-grid.md#slotduration), [`SlotMinTime`](../options/time-grid.md#slotmintime) and [`SlotMaxTime`](../options/time-grid.md#slotmaxtime) work as in the time grid: the length of a slot and the part of the day that is shown.
- [`ResourceLabelContent`](../options/resources.md#resourcelabelcontent) builds the text of a resource in the column on the left. Its argument (`ResourceLabelInfo`) has `Resource`, `View` and `Date` (only set in the time grid week view with dates above resources).
- Events that overlap in time are stacked, and the row grows.

## Notes

- By default, the event time shows only the start in timelines ([`DisplayEventEnd`](../options/events.md#displayeventend) is `false` there).
- The view first scrolls horizontally to [`ScrollTime`](../options/time-grid.md#scrolltime) (6:00 by default). In WinForms, hold Shift while turning the wheel to scroll horizontally.
- [`NowIndicator`](../options/time-grid.md#nowindicator) draws the line of the current time in the day and week views; the month and year views have none.
- Resources with `Children` are shown as a tree whose branches can be collapsed; see [Nested resources](./nested-resources.md).
- The same views without resources are `timelineDay`, `timelineWeek`, `timelineMonth` and `timelineYear`; see [Timeline](./timeline.md).

## See also

- [Resource columns](./resource-columns.md)
- [Nested resources](./nested-resources.md)
- [Filter resources](./filter-resources.md)
- [Timeline options](../options/timeline.md)
