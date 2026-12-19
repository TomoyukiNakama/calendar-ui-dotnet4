# Filter and order events

This example hides some of the events without removing them from the calendar, and changes the order in which events are placed. Use the filter for things like a team picker or a search box, and the order to bring important events to the front.

## Code

Create events that carry your own data in `ExtendedProps`. This part is the same for all three UIs and needs `using System.Collections.Generic;`.

```csharp
var events = new[]
{
    new EventInput
    {
        Id = "1", Title = "Sales meeting",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
        ExtendedProps = new Dictionary<string, object> { ["team"] = "sales" },
    },
    new EventInput
    {
        Id = "2", Title = "Sprint planning",
        Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0),
        ExtendedProps = new Dictionary<string, object> { ["team"] = "dev" },
    },
    new EventInput
    {
        Id = "3", Title = "Release",
        Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
        ExtendedProps = new Dictionary<string, object> { ["team"] = "dev", ["important"] = true },
    },
};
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

Set the filter and the order. Both options are set through the engine, so this part is also the same for all three UIs.

```csharp
// Show only the events of one team; null shows every team
void ShowTeam(string team)
{
    calendar.Engine.SetOptions(o => o.EventFilter = info =>
    {
        object value;
        return team == null
            || (info.Event.ExtendedProps.TryGetValue("team", out value) && Equals(value, team));
    });
}

bool IsImportant(CalendarEvent ev) => ev.ExtendedProps.ContainsKey("important");

// Important events first, then by start time
calendar.Engine.SetOptions(o => o.EventOrder = (a, b) =>
{
    int byImportance = IsImportant(b).CompareTo(IsImportant(a));
    return byImportance != 0 ? byImportance : a.Start.CompareTo(b.Start);
});

ShowTeam("dev");
```

Only "Sprint planning" and "Release" are shown, and "Release" comes first in the day cell. Call `ShowTeam("sales")` or `ShowTeam(null)` later, for example when the user picks another team.

## How it works

- [`EventFilter`](../options/events.md#eventfilter) is a function that is called for each event. An event for which it returns `false` is not shown. The argument (`EventFilterInfo`) has `Event` (the event), `View` (the current view), `Events` (all events of the calendar) and `Index` (the position of the event in that list).
- [`EventOrder`](../options/events.md#eventorder) is a `Comparison<CalendarEvent>`. Events are placed in this order, so an event that comes earlier gets the upper row of a day cell. Without it, events are ordered by start time, and among events with the same start the all-day events come first.
- Neither option has a control property. Set them with `Engine.SetOptions` or `Engine.SetOption`.
- `ExtendedProps` of [`EventInput`](../reference/event-object.md) holds your own data. The calendar copies it to the event and does not look inside.

## Notes

- The filter only affects what is shown. `GetEvents()` still returns all events; `calendar.Engine.FilteredEvents` returns the events that passed the filter, in their order.
- The calendar cannot know that something outside the function has changed. When the condition changes (a new search text, another team), set the option again, as `ShowTeam` does.
- A custom order replaces the default order completely. Keep the start time as the last criterion, as in the example, unless you really want events to be placed regardless of their time.
- To remove the filter or the order, set the option to `null`.
- Hiding the events that belong to no resource is a separate option, [`FilterEventsWithResources`](../options/resources.md#filtereventswithresources); see [Filter resources](./filter-resources.md).

## See also

- [Event sources](./event-sources.md)
- [Custom event content](./custom-event-content.md)
- [Events options](../options/events.md)
- [Event](../reference/event-object.md)
