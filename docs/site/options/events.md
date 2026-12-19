# Events

These options give the calendar its events — as a list, or through sources that load the shown period — and decide which of them are shown, in which order, in which colors and with which text.

"Event" always means an item on the calendar (an `EventInput` you pass in, a `CalendarEvent` you get back; see [Event](../reference/event-object.md)). The .NET events of the controls are called notifications in this documentation.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`Events`](#events) | empty | The events to show |
| [`EventSources`](#eventsources) | empty | Sources that load the events of the shown period |
| [`LazyFetching`](#lazyfetching) | `true` | Do not load again a range that is already loaded |
| [`EventFilter`](#eventfilter) | `null` (show all) | A function that hides events |
| [`EventOrder`](#eventorder) | `null` (by start) | The order of events |
| [`EventColor`](#eventcolor) | `null` (theme color) | The default color of events |
| [`EventBackgroundColor`](#eventbackgroundcolor) | `null` | The default background color of events |
| [`EventTextColor`](#eventtextcolor) | `null` (theme color) | The default text color of events |
| [`EventContent`](#eventcontent) | `null` | A function that returns the text of an event |
| [`DisplayEventEnd`](#displayeventend) | depends on the view | Whether the end time of an event is shown |

## Events

The events the calendar shows.

- **Type**: `IReadOnlyList<EventInput>`
- **Default**: empty
- **Control property**: Avalonia `Events`, WinForms `CalendarEvents`, WPF `Events` (type `IEnumerable<EventInput>`)
- **EventCalendar (JavaScript) name**: `events`

The property has another name in WinForms because every WinForms control already has an `Events` member.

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

- With an array or a `List<EventInput>`, the calendar shows what the list contains at the moment you assign it. Adding to the list afterwards changes nothing; assign a new list.
- With an `ObservableCollection<EventInput>`, the control follows the collection: adding, removing and replacing items updates the display. Changing a property of an `EventInput` that is already in the collection does not; replace the item.
- An `EventInput` without `Start` is ignored.
- The option is not used while [`EventSources`](#eventsources) is not empty.
- `null` is the same as an empty list.

Normally you use the control property. From code that only has the engine, the option is set like any other, with a complete list:

```csharp
engine.SetOption(CalendarOptionKeys.Events, new[]
{
    new EventInput
    {
        Id = "1", Title = "Meeting",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
    },
});
```

Single events are added, changed and removed with `AddEvent`, `UpdateEvent` and `RemoveEventById`; see [Methods](../reference/methods.md). The tutorial step [Keep your data in sync](../tutorial/05-data.md) explains how the list and these methods work together.

## EventSources

Sources that load the events of the period the calendar shows. The calendar calls them whenever that period changes.

- **Type**: `IReadOnlyList<IEventSource>`
- **Default**: empty
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventSources`

A source is a `DelegateEventSource` made from a function, or your own class that implements `IEventSource` (one method, `FetchAsync`). The function receives a `FetchInfo` with the range to load: `Start` (inclusive) and `End` (exclusive).

```csharp
engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[]
{
    new DelegateEventSource(info => new[]
    {
        // info.Start (inclusive) to info.End (exclusive) is the range to load
        new EventInput { Id = "first", Title = "First day shown", Start = info.Start, AllDay = true },
    }),
});
```

- While there is at least one source, [`Events`](#events) (and the `Events` / `CalendarEvents` property of the control) is not used.
- The first load starts when the control appears on the screen. The range is what is really shown; in the month view that includes the days of the neighbouring months.
- The results of all sources are shown together. When one source throws, the others are still shown, and `Engine.EventSourceFailed` reports the exception.
- `Engine.Loading` tells you when loading starts and ends.
- The function is called on the UI thread. For anything slow, use the asynchronous form of `DelegateEventSource` (a function of `FetchInfo` and `CancellationToken` that returns a `Task`).
- A load replaces the events the calendar holds. Changes made with `AddEvent` or by dragging are gone after the next load, so save them to your own data in the notifications.
- Setting the option again loads again. `await engine.RefetchEventsAsync()` reloads the current range.
- `null` is the same as an empty list.

The tutorial step [Load events on demand](../tutorial/06-loading.md) and the [Event sources](../examples/event-sources.md) example show asynchronous loading from start to end.

## LazyFetching

Whether the event sources are skipped when the newly shown range is inside the range that is already loaded.

- **Type**: `bool`
- **Default**: `true`
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `lazyFetching`

With `true`, switching from the month view to a week inside that month does not load again. With `false`, the sources are called every time the shown range changes. (When the range stays the same, changing other options never loads again.)

The option only matters with [`EventSources`](#eventsources).

```csharp
engine.SetOption(CalendarOptionKeys.LazyFetching, false);
```

## EventFilter

A function that is called for each event and hides the events for which it returns `false`.

- **Type**: `Func<EventFilterInfo, bool>`
- **Default**: `null` (every event is shown)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventFilter`

| Property of `EventFilterInfo` | Content |
|---|---|
| `Event` | The event to keep (`true`) or hide (`false`) |
| `Index` | The position of the event in `Events` |
| `Events` | All events of the calendar, before filtering |
| `View` | The current view |

- Hidden events stay in the calendar: `GetEvents()` still returns them.
- When a condition outside the function changes (a search text, a check box), set the option again to refresh the display.

```csharp
// Hide the events without a title
engine.SetOption(CalendarOptionKeys.EventFilter, info => info.Event.Title.Length > 0);
```

See also the [Filter and order events](../examples/event-filter.md) example.

## EventOrder

A comparison that decides the order of events.

- **Type**: `Comparison<CalendarEvent>`
- **Default**: `null` — by start, earliest first; among events with the same start, all-day events first
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventOrder`

```csharp
// Order by title
engine.SetOption(CalendarOptionKeys.EventOrder,
    (a, b) => string.Compare(a.Title, b.Title, StringComparison.CurrentCulture));
```

## EventColor

The default color of events: the background of every event that has no color of its own.

- **Type**: `string` (a color as text: `"#RRGGBB"` or a name such as `"red"`)
- **Default**: `null` (the `EventBackground` color of the theme)
- **Control property**: Avalonia `EventColor` (`string`), WinForms `EventColor` (`System.Drawing.Color`), WPF `EventColor` (`string`); since v1.1
- **EventCalendar (JavaScript) name**: `eventColor`

::: code-group

```csharp [Avalonia]
calendar.EventColor = "#00897B";
calendar.EventTextColor = "white";
calendar.EventColor = null;              // back to the theme color
```

```csharp [WinForms]
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);
calendar.EventTextColor = Color.White;
calendar.EventColor = Color.Empty;       // back to the theme color
```

```csharp [WPF]
calendar.EventColor = "#00897B";
calendar.EventTextColor = "white";
calendar.EventColor = null;              // back to the theme color
```

:::

In every UI the option itself is text:

```csharp
engine.SetOption(CalendarOptionKeys.EventColor, "#00897B");
engine.SetOption(CalendarOptionKeys.EventTextColor, "white");
engine.SetOption(CalendarOptionKeys.EventColor, null);   // back to the theme color
```

- In Avalonia and WPF, `null` or an empty string removes the color. In WinForms, `Color.Empty` does; the transparency (alpha) of the `Color` is not used.
- Text that cannot be read as a color counts as "not set".

The background color of an event is the first of these that is set:

1. The `BackgroundColor` (or `Color`) of the event.
2. The `EventBackgroundColor` of the resource the event belongs to (since v1.4).
3. The option [`EventBackgroundColor`](#eventbackgroundcolor).
4. The option `EventColor`.
5. The `EventBackground` color of the theme.

See also the [Event colors](../examples/event-colors.md) example and [Theming](../more/theming.md).

## EventBackgroundColor

The default background color of events. It means the same as [`EventColor`](#eventcolor) and wins when both are set.

- **Type**: `string` (a color as text)
- **Default**: `null`
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventBackgroundColor`

```csharp
engine.SetOption(CalendarOptionKeys.EventBackgroundColor, "#00897B");
```

## EventTextColor

The default text color of events: the text of every event that has no text color of its own.

- **Type**: `string` (a color as text)
- **Default**: `null` (the `EventText` color of the theme)
- **Control property**: Avalonia `EventTextColor` (`string`), WinForms `EventTextColor` (`System.Drawing.Color`), WPF `EventTextColor` (`string`); since v1.1
- **EventCalendar (JavaScript) name**: `eventTextColor`

The text color of an event is the first of these that is set: the `TextColor` of the event, the `EventTextColor` of its resource (since v1.4), this option, the `EventText` color of the theme.

The example under [`EventColor`](#eventcolor) sets this option too.

## EventContent

A function that returns the text shown on an event. The text replaces the time and the title; colors and shape stay as they are.

- **Type**: `Func<EventContentInfo, string>`
- **Default**: `null` (time and title)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventContent`

| Property of `EventContentInfo` | Content |
|---|---|
| `Event` | The event to show |
| `TimeText` | The time, already formatted with [`EventTimeFormat`](locale-formats.md#eventtimeformat). Empty for all-day events |
| `View` | The current view; `View.Type` lets you return different texts per view |

- Return `null` for an event to keep its default text.
- The function is used in every view, list views included.
- When you return a text, the time is not shown separately. Put `info.TimeText` into your text if you want it.
- The result is plain text. To change how an event is drawn, use the `CustomDrawEvent` notification of the control (see [Theming](../more/theming.md)).

```csharp
engine.SetOption(CalendarOptionKeys.EventContent, info =>
    info.Event.ExtendedProps.ContainsKey("room")
        ? $"{info.TimeText} {info.Event.Title} @{info.Event.ExtendedProps["room"]}"
        : null);   // null: the default text (time and title)
```

See also the [Custom event content](../examples/custom-event-content.md) example.

## DisplayEventEnd

Whether the time of an event also shows its end ("10:00 – 11:30" instead of "10:00").

- **Type**: `bool`
- **Default**: decided by the view (see the table); `true` for a view that does not say
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `displayEventEnd`

| Views | Default |
|---|---|
| Time grid (`timeGridWeek`, `timeGridDay`, `resourceTimeGridWeek`, `resourceTimeGridDay`) and list views | `true` |
| Day grid (`dayGridMonth`, `dayGridWeek`, `dayGridDay`) and all timeline views (`timeline...`, `resourceTimeline...`) | `false` |

Setting the option globally changes it in every view. To change one view, set it per view:

```csharp
// Show the end time in the month view only
engine.SetOptions(o =>
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.DisplayEventEnd, true));
```
