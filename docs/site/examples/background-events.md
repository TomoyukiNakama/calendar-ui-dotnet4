# Background events

A background event colors a period of time instead of appearing as a box with a title. Use it to mark closed days, lunch breaks, a busy week or any other period that normal events are placed on top of.

![Background events in the week view](/images/en/background-events.png)

## Code

Create the events. This part is the same for all three UIs.

```csharp
var events = new[]
{
    // All-day background event: December 14 to 18 (End is the day after the last day)
    new EventInput
    {
        Id = "focus", AllDay = true,
        Start = new DateTime(2026, 12, 14), End = new DateTime(2026, 12, 19),
        Display = EventDisplay.Background,
        Color = "#00B894",
    },
    // Timed background event: lunch break on December 16
    new EventInput
    {
        Id = "lunch",
        Start = new DateTime(2026, 12, 16, 12, 0, 0), End = new DateTime(2026, 12, 16, 13, 0, 0),
        Display = EventDisplay.Background,
        Color = "#FDCB6E",
    },
    // A normal event, drawn on top of the background
    new EventInput
    {
        Id = "1", Title = "Meeting",
        Start = new DateTime(2026, 12, 15, 10, 0, 0), End = new DateTime(2026, 12, 15, 11, 0, 0),
    },
};

calendar.View = BuiltInViews.TimeGridWeek;
calendar.GotoDate(new DateTime(2026, 12, 16));
```

Pass the events to the control.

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

- `Display = EventDisplay.Background` of [`EventInput`](../reference/event-object.md) turns an event into a background event. The calendar fills the cells or the time range of the event with a translucent color and draws no title and no time.
- Background events do not take part in the stacking of events. Normal events keep their place and are drawn on top.
- The color is found like the color of any event: `Color` of the event, then the color of its resource, then the options [`EventBackgroundColor`](../options/events.md#eventbackgroundcolor) and [`EventColor`](../options/events.md#eventcolor). When none of them is set, the theme's `BackgroundEvent` color is used. The fill is drawn with the theme's `BackgroundEventOpacity`.

## Notes

- Where a background event appears depends on the view:

  | View | All-day background event | Timed background event |
  |---|---|---|
  | Day grid (`dayGridMonth` ...) | fills the day cells | not shown |
  | Time grid (`timeGridWeek` ...) | fills the all-day row and the whole day columns | fills its time range |
  | Timeline, day and week | fills its days | fills its time range |
  | Timeline, month and year | fills its days | not shown |
  | List | not shown | not shown |

- A background event cannot be dragged or resized, and it is not clickable: a click on it is a click on the date below it ([`DateClick`](../reference/notifications.md)).
- Because a default color set with `EventColor` also applies to background events, give background events their own `Color` when you use that option.
- The other values of `EventDisplay` (`Ghost`, `Preview`, `Pointer`) are used by the calendar itself while dragging. Do not set them on an `EventInput`.
- To change the color and the opacity for all background events, change the theme (the `With...` methods exist since v1.4): `calendar.CalendarTheme = CalendarTheme.Light.WithBackgroundEvent("#B2DFDB").WithBackgroundEventOpacity(0.5);`

## See also

- [Event colors](./event-colors.md)
- [Highlighted dates](./highlighted-dates.md)
- [Filter resources](./filter-resources.md): background events do not count as events of a resource
- [Event](../reference/event-object.md)
