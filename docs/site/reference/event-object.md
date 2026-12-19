# Event

An event is an item on the calendar: a meeting, a holiday, a booking. Two types describe it.

- **`EventInput`** is what you give to the calendar. You create it and fill in its properties.
- **`CalendarEvent`** is what you get back, from `GetEvents()` and in notifications such as `EventClick`. It is the
  same event after the calendar has tidied it up: the id is a string, the end is always set, and so on.

Both are in the namespace `CalendarUI` (package `CalendarUI.Core`) and are the same in Avalonia, WinForms and WPF.

```csharp
using System;
using CalendarUI;

var events = new[]
{
    // A timed event: December 10, 9:00 to 10:00
    new EventInput
    {
        Id = "1", Title = "Meeting",
        Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0),
    },
    // An all-day event: December 24
    new EventInput { Id = "2", Title = "Holiday", Start = new DateTime(2026, 12, 24), AllDay = true },
};
```

You pass the list to the control. The name of the property differs between the UIs:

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

## EventInput

Only `Start` is required. Everything else can be left out.

| Property | Type | When left out | Meaning |
|---|---|---|---|
| `Id` | `object` | Generated | Identifies the event. Give a string or a number; it is turned into a string. You need it to update or remove the event, so set it yourself |
| `Title` | `string` | Empty | The text shown |
| `Start` | `DateTime?` | (required) | When the event starts. An `EventInput` without `Start` is ignored |
| `End` | `DateTime?` | No length (one day when all-day) | When the event ends. **Exclusive**: an event from 9:00 to 10:00 has `End` at 10:00 |
| `AllDay` | `bool?` | A timed event | `true` makes it an all-day event |
| `Display` | `EventDisplay?` | A normal event | `EventDisplay.Background` makes it a background event (see below) |
| `Color` | `string` | — | Short for `BackgroundColor`. When both are set, `BackgroundColor` is used |
| `BackgroundColor` | `string` | Resource, then options, then theme | The background color: `"#RRGGBB"` or a color name such as `"red"` |
| `TextColor` | `string` | Resource, then options, then theme | The text color |
| `Editable` | `bool?` | Follows option `Editable` | Whether this event can be dragged and resized |
| `StartEditable` | `bool?` | Follows option `EventStartEditable`, then `Editable` | Whether this event can be dragged |
| `DurationEditable` | `bool?` | Follows option `EventDurationEditable`, then `Editable` | Whether this event can be resized |
| `ResourceIds` | `IEnumerable<object>` | Belongs to no resource | The ids of the resources (rooms, people) the event belongs to (since v1.4). See [Resource](resource-object.md) |
| `LayoutGroup` | `object` | No group | In timeline views, events in the same row with the same value are laid out together as one unit (since v1.4) |
| `ClassNames` | `IEnumerable<string>` | Empty | Names you can attach to the event. The built-in drawing does not use them; they can serve as markers for your own drawing |
| `ExtendedProps` | `IDictionary<string, object>` | Empty | Your own data. The calendar does not look at it |

`EventInput` also has one static method, [`FromIso`](#fromiso).

## Dates

Dates are wall-clock times: the year, month, day, hour and minute you want to see on screen. The calendar does not
convert between time zones. `new DateTime(2026, 12, 10, 9, 0, 0)` is shown at 9:00 on December 10 on every PC.

There are two exceptions, both converted to the local time of the PC:

- a `DateTime` with `Kind=Utc` (for example `DateTime.UtcNow`),
- an ISO text with `Z` or an offset given to `FromIso` (`"2026-12-10T09:00:00Z"`, `"...+09:00"`).

If your data is stored in UTC and you want another time zone than the one of the PC, convert before you pass it:

```csharp
DateTime utc = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc);
TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
DateTime wall = TimeZoneInfo.ConvertTimeFromUtc(utc, tokyo);   // 2026-12-10 9:00

var input = new EventInput { Id = "1", Title = "Meeting", Start = wall, End = wall.AddHours(1) };
```

Dates you get from the calendar always have `Kind=Unspecified`.

## All-day and timed events

- Without `AllDay`, the event is a **timed event**, also when `Start` is exactly midnight. Write `AllDay = true` for
  an all-day event.
- For an all-day event only the dates of `Start` and `End` are used; times are dropped.
- `End` is the day **after** the last day. Three days from December 28 to 30 have `End` on December 31.
- An all-day event without `End`, or with `End` on the same day as `Start`, is one day long. When `End` has a time
  of day, that day is included.
- A timed event without `End` has no length. In a time grid it is drawn one slot high.

```csharp
var events = new[]
{
    // December 24 only (one day without End)
    new EventInput { Id = "a", Title = "Holiday", Start = new DateTime(2026, 12, 24), AllDay = true },
    // Three days, December 28 to 30 (End is the day after the last day)
    new EventInput
    {
        Id = "b", Title = "Business trip", AllDay = true,
        Start = new DateTime(2026, 12, 28), End = new DateTime(2026, 12, 31),
    },
    // 22:00 until 2:00 the next day (a timed event across midnight)
    new EventInput
    {
        Id = "c", Title = "Release",
        Start = new DateTime(2026, 12, 10, 22, 0, 0), End = new DateTime(2026, 12, 11, 2, 0, 0),
    },
};
```

## FromIso

```csharp
public static EventInput FromIso(string start, string end = null, string title = null)
```

Creates an `EventInput` from ISO 8601 texts.

- When `start` and `end` are **both dates without a time** (`"2026-12-24"`), the event is all-day.
- With a time (`"2026-12-10T09:00:00"`), it is a timed event.
- Set `Id`, colors and the rest on the returned object.

```csharp
// Date-only texts: an all-day event (two days, December 24 and 25)
EventInput holiday = EventInput.FromIso("2026-12-24", "2026-12-26", "Winter break");
holiday.Id = "holiday";

// Texts with a time: a timed event
EventInput meeting = EventInput.FromIso("2026-12-10T09:00:00", "2026-12-10T10:00:00", "Meeting");
meeting.Id = "meeting";
meeting.Color = "#6C5CE7";
```

A text without an offset is used as written. A text with `Z` or an offset is converted to the local time of the PC
(see "Dates" above).

## Background events

With `Display = EventDisplay.Background` the event is not drawn as a box but as a tint over the cells of its period.
It does not take part in the stacking of events and cannot be dragged. Use it to mark closed days, focus weeks and
the like.

```csharp
var focus = new EventInput
{
    Id = "focus", Title = "Focus week", AllDay = true,
    Start = new DateTime(2026, 12, 14), End = new DateTime(2026, 12, 19),
    Display = EventDisplay.Background,
    Color = "#00B894",
};
```

`EventDisplay` has these values:

| Value | Meaning |
|---|---|
| `Auto` | A normal event (the default) |
| `Background` | A background event |
| `Ghost`, `Preview`, `Pointer` | Used by the calendar itself while dragging and for the pointer marker. Do not set them on an `EventInput` |

The month and year timeline views (`timelineMonth` and the like) show only all-day background events.

## Colors

The color of an event is the first one found in this order:

1. The event's `BackgroundColor` (or `Color`) / `TextColor`
2. `EventBackgroundColor` / `EventTextColor` of the resource the event belongs to (since v1.4)
3. The options `EventBackgroundColor`, then `EventColor` / `EventTextColor`
4. The theme

Colors are written as `"#RRGGBB"` or as a color name. When the text cannot be read as a color, the color of the
theme is used. See [Event colors](../examples/event-colors.md) and
[Theming](../more/theming.md).

## ExtendedProps

`ExtendedProps` carries data of your own with the event, such as a database key. The content is copied into the
event and can be read from the event you receive in notifications.

```csharp
var review = new EventInput
{
    Id = "review", Title = "Design review",
    Start = new DateTime(2026, 12, 10, 13, 30, 0), End = new DateTime(2026, 12, 10, 15, 0, 0),
    ExtendedProps = new Dictionary<string, object>
    {
        ["room"] = "Room A",
        ["customerId"] = 1024,
    },
};
```

```csharp
calendar.EventClick += (sender, e) =>
{
    if (e.Event.ExtendedProps.TryGetValue("room", out var room))
    {
        Debug.WriteLine(e.Event.Title + ": " + room);
    }
};
```

These examples need `using System.Collections.Generic;` and `using System.Diagnostics;`.

## Editable flags

Whether an event can be dragged is decided by the first of these that has a value (for resizing, read `Duration`
instead of `Start`):

1. The event's `StartEditable`
2. The option `EventStartEditable`
3. The event's `Editable`
4. The option `Editable`

```csharp
calendar.Editable = true;

// This event can neither be moved nor resized
calendar.AddEvent(new EventInput
{
    Id = "fixed", Title = "Weekly meeting", Editable = false,
    Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0),
});

// This event can be moved, but its length cannot be changed
calendar.AddEvent(new EventInput
{
    Id = "lunch", Title = "Lunch", DurationEditable = false,
    Start = new DateTime(2026, 12, 10, 12, 0, 0), End = new DateTime(2026, 12, 10, 13, 0, 0),
});
```

Note that the option `EventStartEditable`, once set, wins over the `Editable` of an event. To decide per event, use
only the option `Editable`, or set `StartEditable` / `DurationEditable` on the events.

## ResourceIds

`ResourceIds` lists the ids of the resources the event belongs to (since v1.4). With several ids the event is shown
in each of those resources. In resource views, an event without `ResourceIds`, or with only ids that are not
registered, is not shown; other views show it as usual.

```csharp
var allHands = new EventInput
{
    Id = "all-hands", Title = "All hands",       // shown in both rooms
    Start = new DateTime(2026, 12, 10, 15, 0, 0), End = new DateTime(2026, 12, 10, 16, 0, 0),
    ResourceIds = new object[] { "a", "b" },
};
```

## CalendarEvent

The events you get from `GetEvents()`, `GetEventById()` and from notifications are `CalendarEvent` objects. They
have the same properties as `EventInput`, with these differences:

| | `EventInput` (you give) | `CalendarEvent` (you get) |
|---|---|---|
| `Id` | `object`, may be left out | `string`. When it was left out, a generated value such as `{generated-1}` |
| `Start` / `End` | `DateTime?` | `DateTime`. `End` is always set (exclusive). Both are at midnight for all-day events |
| `AllDay` | `bool?` | `bool` |
| `Title` | May be `null` | Never `null` (empty text) |
| `Display` | `EventDisplay?` | `EventDisplay` (`Auto` for a normal event) |
| Color | `Color` and `BackgroundColor` | `BackgroundColor` only (`Color` ends up here) |
| `ResourceIds` | `IEnumerable<object>` | `IReadOnlyList<string>` |
| `LayoutGroup` | `object` | `string` |
| `ClassNames` | `IEnumerable<string>` | `IReadOnlyList<string>` |
| `ExtendedProps` | `IDictionary<string, object>` | `IReadOnlyDictionary<string, object>` (a copy) |
| `Editable`, `StartEditable`, `DurationEditable`, `TextColor` | Same | Same |

`CalendarEvent` has two methods:

| Method | What it does |
|---|---|
| `ToInput()` | Returns an `EventInput` with the same content, ready to change and pass to `UpdateEvent` |
| `Intersects(start, end, resourceId = null)` | Whether the event overlaps the period from `start` up to, but not including, `end` — and, when `resourceId` is given, belongs to that resource |

A `CalendarEvent` cannot be changed. To change an event, go through `ToInput()`:

```csharp
CalendarEvent current = calendar.GetEventById("review");
if (current != null)
{
    EventInput input = current.ToInput();
    input.Title = "Design review (moved)";
    input.Start = current.Start.AddHours(1);
    input.End = current.End.AddHours(1);
    calendar.UpdateEvent(input);
}
```

In a project that uses C# 9 or later you can also make a changed copy with a `with` expression and pass it to
`calendar.Engine.UpdateEvent(...)`.

## Related pages

- [Methods](methods.md): `AddEvent`, `UpdateEvent`, `RemoveEventById`, `GetEvents`
- [Notifications](notifications.md): where you receive `CalendarEvent` objects
- [Options: Events](../options/events.md)
- [Tutorial: Show events](../tutorial/01-events.md) and [Keep your data in sync](../tutorial/05-data.md)
