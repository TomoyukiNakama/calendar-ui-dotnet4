# Day grid

Options of the day grid views (`dayGridMonth`, `dayGridWeek`, `dayGridDay`), where each day is a cell and events are stacked inside it: what happens when a cell has more events than fit, the gap between events, and week numbers. Some of them also apply to other views; each section says so.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`DayMaxEvents`](#daymaxevents) | `false` | Limit a day cell to the events that fit, with "+N more" |
| [`MoreLinkContent`](#morelinkcontent) | `null` (built-in text) | The text of the "+N more" link |
| [`EventGap`](#eventgap) | `1` | The vertical gap between stacked events |
| [`WeekNumbers`](#weeknumbers) | `false` | Show week numbers |
| [`WeekNumberContent`](#weeknumbercontent) | `null` ("W" and two digits) | A function that returns the text of a week number |

The date in a cell and the day headers are formatted with [`DayCellFormat`](locale-formats.md#daycellformat) and [`DayHeaderFormat`](locale-formats.md#dayheaderformat).

## DayMaxEvents

Whether a day cell shows only the events that fit into its height and puts the rest behind a "+N more" link.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `DayMaxEvents`, WinForms `DayMaxEvents`, WPF `DayMaxEvents`
- **EventCalendar (JavaScript) name**: `dayMaxEvents`

- With `false`, no event is hidden. A row of cells grows with its events, and the view scrolls vertically when it gets taller than the control.
- With `true`, the rows have equal heights. Events that do not fit are hidden, and the cell shows "+N more". Pressing it opens a small popup with all events of that day.
- The option is a switch. It does not take a number of events.
- The all-day row of time grid views is not limited by this option; it grows with its events.

The popup can also be driven from code with the control's `OpenPopup(date)`, `ClosePopup()` and `PopupDate` (see [Methods](../reference/methods.md)). Its title is formatted with [`DayPopoverFormat`](locale-formats.md#daypopoverformat), and the text of its close button is the `close` key of [`ButtonText`](view-toolbar.md#buttontext).

```csharp
calendar.DayMaxEvents = true;
```

```csharp
engine.SetOption(CalendarOptionKeys.DayMaxEvents, true);
```

See also the [Month view](../examples/month-view.md) example.

## MoreLinkContent

A function that returns the text of the "+N more" link from the number of hidden events.

- **Type**: `Func<int, string>`
- **Default**: `null` — the built-in text: "+N more", or "他 N 件" when the language of [`Culture`](locale-formats.md#culture) is Japanese
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `moreLinkContent`

The link only exists when [`DayMaxEvents`](#daymaxevents) is `true`.

```csharp
engine.SetOption(CalendarOptionKeys.MoreLinkContent, count => count + " more");
```

## EventGap

The vertical gap between events that are stacked on top of each other, in pixels at 96 DPI.

- **Type**: `double`
- **Default**: `1`
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventGap`

Besides the day grid views, the gap is used in the all-day row of time grid views and between the stacked events of a timeline row.

```csharp
engine.SetOption(CalendarOptionKeys.EventGap, 3.0);
```

## WeekNumbers

Whether week numbers are shown.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `WeekNumbers`, WinForms `WeekNumbers`, WPF `WeekNumbers`
- **EventCalendar (JavaScript) name**: `weekNumbers`

- In day grid views, each week shows its number.
- In timeline views (since v1.4), the header gets a row of weeks. The row is left out when the view shows exactly one week.
- How weeks are numbered depends on [`FirstDay`](date-navigation.md#firstday): when the week starts on Sunday, week 1 is the week that contains January 1; with any other first day, the ISO 8601 week number is used.
- The text is "W" and two digits ("W05") unless you set [`WeekNumberContent`](#weeknumbercontent).

```csharp
calendar.WeekNumbers = true;
```

```csharp
engine.SetOption(CalendarOptionKeys.WeekNumbers, true);
```

See also the [Week numbers](../examples/week-numbers.md) example.

## WeekNumberContent

A function that returns the text of a week number from the number and a date of that week.

- **Type**: `Func<int, DateTime, string>`
- **Default**: `null` — "W" and the number with two digits
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `weekNumberContent`

The function is only called while [`WeekNumbers`](#weeknumbers) is `true`. When it returns `null`, the default text is used for that week.

```csharp
engine.SetOption(CalendarOptionKeys.WeekNumberContent, (week, date) => "Week " + week);
```
