# Date and navigation

These options decide which dates the calendar shows: the date the display is built around, how long the displayed period is, how far the prev and next buttons move, where the week starts, and which days are hidden, highlighted or out of range.

Dates are wall-clock times (`DateTime` with `Kind=Unspecified`); the calendar does not convert between time zones. A `DateTime` with `Kind=Utc` is the exception: it is converted to the local time of the PC.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`Date`](#date) | today | The date the displayed period is built around |
| [`Duration`](#duration) | depends on the view | The length of the displayed period |
| [`DateIncrement`](#dateincrement) | `null` (same as `Duration`) | How far prev and next move |
| [`FirstDay`](#firstday) | `Sunday` | The first day of the week |
| [`HiddenDays`](#hiddendays) | empty | Days of the week that are not shown |
| [`HighlightedDates`](#highlighteddates) | empty | Dates with a highlighted background |
| [`ValidRange`](#validrange) | no limit | The dates the user can go to and work with |

## Date

The date the displayed period is built around. The calendar shows the period that contains this date: in the month view its month, in a week view its week.

- **Type**: `DateTime?`
- **Default**: `null`, which means today
- **Control property**: none; set it with `Engine.SetOption`, or move with the `GotoDate` method of the control
- **EventCalendar (JavaScript) name**: `date`

The time of day is dropped: the value is stored as midnight of that day. Setting `null` goes to today.

"Today" is the day on which the calendar was created. When your application keeps running past midnight, the date does not move forward by itself.

The current value is `engine.Date`. The prev, next and today buttons, and the methods `Next()`, `Prev()`, `GotoToday()` and `GotoDate()`, change it (see [Methods](../reference/methods.md)). Switching the view does not.

```csharp
engine.SetOption(CalendarOptionKeys.Date, new DateTime(2026, 12, 1));
```

## Duration

The length of the period one screen shows.

- **Type**: `CalendarDuration`
- **Default**: decided by the view (see the table); 1 week for a view that does not say
- **Control property**: none; set it per view with `Views[name].Duration`
- **EventCalendar (JavaScript) name**: `duration`

| Views | Default |
|---|---|
| `dayGridMonth`, `listMonth`, `timelineMonth`, `resourceTimelineMonth` | 1 month |
| `dayGridWeek`, `timeGridWeek`, `listWeek`, `timelineWeek`, `resourceTimeGridWeek`, `resourceTimelineWeek` | 1 week |
| `dayGridDay`, `timeGridDay`, `listDay`, `timelineDay`, `resourceTimeGridDay`, `resourceTimelineDay` | 1 day |
| `listYear`, `timelineYear`, `resourceTimelineYear` | 1 year |

You normally set this option when you define a view of your own: give `Views` a new name, say which built-in view it starts from (`Type`), and set its `Duration`. Define the view before you make it the current view; an unknown view name throws `InvalidOperationException`.

```csharp
engine.SetOptions(o =>
{
    ViewOptions fourDays = o.Views["fourDays"];
    fourDays.Type = BuiltInViews.TimeGridDay;            // the built-in view to start from
    fourDays.Duration = CalendarDuration.FromDays(4);    // show four days
});
engine.SetOption(CalendarOptionKeys.View, "fourDays");
```

::: warning
Setting `Duration` globally (with `SetOption`, or `o.Duration = ...`) changes the period of every view, the built-in ones included. Set it per view.
:::

The [Custom view](../examples/custom-view.md) example shows a complete custom view with a toolbar button.

## DateIncrement

How far the prev and next buttons, `Next()` and `Prev()` move.

- **Type**: `CalendarDuration?`
- **Default**: `null`, which means the [`Duration`](#duration) of the view (the month view moves by a month)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `dateIncrement`

Use it when the calendar should move by less than it shows, for example a week view that moves one day at a time.

```csharp
// The week view moves one day at a time
engine.SetOption(CalendarOptionKeys.DateIncrement, CalendarDuration.FromDays(1));
```

## FirstDay

The first day of the week. It decides the order of the columns in the month view and the day a week view starts on.

- **Type**: `DayOfWeek`
- **Default**: `DayOfWeek.Sunday`
- **Control property**: Avalonia `FirstDay`, WinForms `FirstDay`, WPF `FirstDay`
- **EventCalendar (JavaScript) name**: `firstDay`

The first day of the week is not taken from [`Culture`](locale-formats.md#culture). It is Sunday until you change it.

It also decides how weeks are numbered when [`WeekNumbers`](day-grid.md#weeknumbers) is on.

```csharp
calendar.FirstDay = DayOfWeek.Monday;
```

```csharp
engine.SetOption(CalendarOptionKeys.FirstDay, DayOfWeek.Monday);
```

## HiddenDays

Days of the week that are not shown.

- **Type**: `IReadOnlyList<DayOfWeek>`
- **Default**: empty (every day is shown)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `hiddenDays`

The columns of the hidden days disappear, and `Next()` / `Prev()` skip those days. Days listed twice count once; `null` is the same as an empty list.

```csharp
engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

## HighlightedDates

Dates that are shown with a highlighted background, for example public holidays.

- **Type**: `IReadOnlyList<DateTime>`
- **Default**: empty
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `highlightedDates`

The time of day of each value is dropped. `null` is the same as an empty list. The color is the `HighlightBackground` color of the theme (see [Theming](../more/theming.md)).

```csharp
engine.SetOption(CalendarOptionKeys.HighlightedDates, new[]
{
    new DateTime(2026, 12, 24),
    new DateTime(2026, 12, 25),
});
```

See also the [Highlighted dates](../examples/highlighted-dates.md) example.

## ValidRange

The range of dates the user can go to and work with.

- **Type**: `ValidRange` (a start and an end, both `DateTime?`)
- **Default**: `ValidRange.Unbounded` (no limit)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `validRange`

Create the value with `new ValidRange(start, end)`. Either bound may be `null`, which leaves that side open. The time of day of the bounds is dropped, and **the end date itself is inside the range**.

With a valid range:

- Days outside the range are drawn as disabled. They cannot be clicked, selected or dragged onto.
- The prev, next and today buttons of the toolbar are disabled when every day they would show is outside the range.
- `Next()`, `Prev()` and `GotoDate()` called from your code are **not** limited. Check the date yourself when that matters.

```csharp
// Only the year 2026 (the end date is inside the range)
engine.SetOption(CalendarOptionKeys.ValidRange,
    new ValidRange(new DateTime(2026, 1, 1), new DateTime(2026, 12, 31)));

// From today on, no upper limit
engine.SetOption(CalendarOptionKeys.ValidRange, new ValidRange(DateTime.Today, null));

// No limit again
engine.ResetOption(CalendarOptionKeys.ValidRange);
```

See also the [Valid range](../examples/valid-range.md) example.
