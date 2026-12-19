# Event colors

This example gives events a color in three ways: on the event itself, through the resource the event belongs to, and as a default for every event. Use it when colors carry meaning in your app, such as a category, a room or a person.

![Events in different colors](/images/en/week-view.png)

## Code

Create the events and one resource. This part is the same for all three UIs.

```csharp
// A resource that gives its events a color (since v1.4)
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#0984E3" },
};

var events = new[]
{
    // 1. The event has its own color
    new EventInput
    {
        Id = "1", Title = "Design review",
        Start = new DateTime(2026, 12, 8, 10, 0, 0), End = new DateTime(2026, 12, 8, 11, 30, 0),
        Color = "#6C5CE7", TextColor = "#FFFFFF",
    },
    // 2. No color of its own: it takes the color of its resource
    new EventInput
    {
        Id = "2", Title = "Interview",
        Start = new DateTime(2026, 12, 9, 13, 0, 0), End = new DateTime(2026, 12, 9, 14, 0, 0),
        ResourceIds = new object[] { "a" },
    },
    // 3. No color and no resource: it takes the default color
    new EventInput
    {
        Id = "3", Title = "Lunch",
        Start = new DateTime(2026, 12, 10, 12, 0, 0), End = new DateTime(2026, 12, 10, 13, 0, 0),
    },
};

calendar.View = BuiltInViews.TimeGridWeek;
calendar.GotoDate(new DateTime(2026, 12, 10));
```

Pass the events and set the default colors. The name of the events property and the type of the color properties differ between the UIs.

::: code-group

```csharp [Avalonia]
calendar.Events = events;
calendar.EventColor = "#00897B";       // default background, a color string
calendar.EventTextColor = "white";     // default text color
```

```csharp [WinForms]
calendar.CalendarEvents = events;
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);   // System.Drawing.Color
calendar.EventTextColor = Color.White;
```

```csharp [WPF]
calendar.Events = events;
calendar.EventColor = "#00897B";       // default background, a color string
calendar.EventTextColor = "white";     // default text color
```

:::

"Design review" is purple, "Interview" is blue and "Lunch" is teal.

## How it works

- `Color` and `TextColor` of [`EventInput`](../reference/event-object.md) set the colors of one event. `BackgroundColor` means the same as `Color`; when both are set, `BackgroundColor` is used.
- `EventBackgroundColor` and `EventTextColor` of [`ResourceInput`](../reference/resource-object.md) set the colors of the events of that resource that have no color of their own.
- [`EventColor`](../options/events.md#eventcolor) and [`EventTextColor`](../options/events.md#eventtextcolor) set the colors of all remaining events.
- Colors are written as `"#RRGGBB"` or as a color name such as `"red"`. A string that cannot be read is ignored, and the event gets the color of the theme.

### Order of precedence

The background color of an event is the first of these that is set. The text color follows the same order (there is no text counterpart of `EventColor`).

1. `BackgroundColor` (or `Color`) of the event
2. `EventBackgroundColor` of the resource of the event
3. The option [`EventBackgroundColor`](../options/events.md#eventbackgroundcolor)
4. The option `EventColor`
5. `EventBackground` of the theme

## Notes

- To remove a default color, set `EventColor` to `null` or an empty string in Avalonia and WPF, and to `Color.Empty` in WinForms. The alpha value of a WinForms `Color` is not used.
- The option `EventBackgroundColor` has no control property. Set it through the engine, with a string in every UI: `calendar.Engine.SetOptions(o => o.EventBackgroundColor = "#00897B");`
- In a resource view, an event that belongs to several resources takes the color of the resource of the column or row it is drawn in. In the other views it takes the color of the first of its resources in the list of resources. A child resource does not inherit the color of its parent.
- To change the color that is used when nothing else is set, change the theme: `calendar.CalendarTheme = CalendarTheme.Light.WithEventBackground("#2E7D32").WithEventText("#FFFFFF");` (the `With...` methods exist in versions after 1.4.0).

## See also

- [Background events](./background-events.md)
- [Dark and custom themes](./dark-theme.md)
- [Resource columns](./resource-columns.md)
- [Theming](../more/theming.md)
