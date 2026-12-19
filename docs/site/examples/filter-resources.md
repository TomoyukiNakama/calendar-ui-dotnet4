# Filter resources

Since v1.4. Two options tidy up a calendar with resources: one hides the resources that have no events in the shown period, the other hides the events that belong to no resource. Use the first when you have many resources and only some are booked, and the second when unassigned events should not appear at all.

## Code

Create three resources, events for two of them and one event without a resource. This part is the same for all three UIs.

```csharp
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "Room A" },
    new ResourceInput { Id = "b", Title = "Room B" },   // no events on December 10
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
        Id = "training", Title = "Training",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 12, 0, 0),
        ResourceIds = new object[] { "c" },
    },
    // Belongs to no resource
    new EventInput
    {
        Id = "note", Title = "Call the supplier",
        Start = new DateTime(2026, 12, 10, 16, 0, 0), End = new DateTime(2026, 12, 10, 16, 30, 0),
    },
};

calendar.View = BuiltInViews.ResourceTimeGridDay;
calendar.GotoDate(new DateTime(2026, 12, 10));

calendar.FilterResourcesWithEvents = true;   // hide Room B: it has no events in the shown period
calendar.FilterEventsWithResources = true;   // hide "Call the supplier" in every view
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

In Avalonia (`.axaml`) and WPF (`.xaml`) the two options can also be written as XAML attributes, in the same way in both:

```xml
<cal:EventCalendar View="resourceTimeGridDay"
                   FilterResourcesWithEvents="True" FilterEventsWithResources="True" />
```

## How it works

- [`FilterResourcesWithEvents`](../options/resources.md#filterresourceswithevents) applies to the resource views. A resource gets a column or row only when it has at least one event in the shown period. When the user moves to another period, the columns or rows change with the events of that period.
- [`FilterEventsWithResources`](../options/resources.md#filtereventswithresources) hides every event that belongs to none of the registered resources: events without `ResourceIds`, and events whose ids match no resource. It applies to **all** views, including the month and list views.
- Both options are `false` by default and have a control property with the same name in all three UIs.

## Notes

- Background events (`Display = EventDisplay.Background`) do not count as events of a resource.
- Events hidden by [`EventFilter`](../options/events.md#eventfilter) do not count either: a resource whose events are all filtered out is hidden.
- In a resource timeline, `FilterResourcesWithEvents` takes precedence over the collapsed state: a child with events is shown even when its parent is collapsed, and a parent without events of its own is not shown, so children can appear without their parent.
- When no resource is left (or none is registered), a resource view shows a single column or row without a name.
- Even without `FilterEventsWithResources`, a resource view never shows events that belong to no resource; the option matters for the other views.

## See also

- [Resource columns](./resource-columns.md)
- [Nested resources](./nested-resources.md)
- [Filter and order events](./event-filter.md)
- [Resources options](../options/resources.md)
