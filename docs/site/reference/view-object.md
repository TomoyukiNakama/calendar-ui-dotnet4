# View

A view is one way of showing the calendar: a month as a grid, a week as a timetable, a list of events. This page
describes the `CalendarView` object, which tells you which view is shown and for which dates, and lists the names of
the built-in views.

## CalendarView

A `CalendarView` (namespace `CalendarUI`) is a snapshot of what the calendar shows at one moment. You get it:

- from `calendar.Engine.View`, at any time;
- as `e.View` in the arguments of every notification (`DatesSet`, `DateClick`, `EventClick`, `EventDrop`,
  `Select` ...);
- in the arguments of the function options (`EventContent`, `EventFilter`, `ResourceLabelContent`, `NoEventsClick`).

| Property | Type | Meaning |
|---|---|---|
| `Type` | `string` | The name of the view: `dayGridMonth`, `timeGridWeek` ..., or the name of a view you defined |
| `Title` | `string` | The title as shown in the toolbar, for example "December 2026". It is the current range formatted with the option `TitleFormat` |
| `CurrentStart` | `DateTime` | The start of the period the view is about: the first of the month in a month view |
| `CurrentEnd` | `DateTime` | The end of that period, exclusive: the first of the next month |
| `ActiveStart` | `DateTime` | The first day that is actually displayed. It can be earlier than `CurrentStart`: a month view shows whole weeks |
| `ActiveEnd` | `DateTime` | The end of the displayed range, exclusive |

Dates are wall-clock times (`Kind=Unspecified`) at midnight; they are not converted between time zones. Every end
is exclusive: it is the day after the last day.

```csharp
CalendarView view = calendar.Engine.View;
Debug.WriteLine(view.Type);                                      // "dayGridMonth"
Debug.WriteLine(view.Title);                                     // "December 2026"
Debug.WriteLine(view.CurrentStart + " - " + view.CurrentEnd);    // December 1 - January 1
Debug.WriteLine(view.ActiveStart + " - " + view.ActiveEnd);      // November 29 - January 3 (weeks start on Sunday)
```

A `CalendarView` does not change. After the user moves to other dates or switches the view, `Engine.View` returns a
new object; one you kept from before still describes the old state. Read `Engine.View` again, or use the one in
the notification.

### Current range and active range

| View | Current range | Active range |
|---|---|---|
| `dayGridMonth` | The month | The whole weeks that contain the month |
| Week views | The week | The same |
| Day views | The day | The same |
| Time grids and timelines with `SlotMaxTime` above 24 hours | The day or week | Extended to the morning after the last day |

`DatesSet` reports the active range in `e.Start` and `e.End`. Event sources are asked for the active range.

### Showing the title yourself

If you hide the toolbar and build your own, take the title from the view:

::: code-group

```csharp [Avalonia]
calendar.HeaderToolbar = HeaderToolbar.None;
calendar.DatesSet += (sender, e) => titleText.Text = e.View.Title;   // titleText: a TextBlock of yours
```

```csharp [WinForms]
calendar.HeaderToolbar = HeaderToolbar.None;
calendar.DatesSet += (sender, e) => titleLabel.Text = e.View.Title;   // titleLabel: a Label of yours
```

```csharp [WPF]
calendar.HeaderToolbar = HeaderToolbar.None;
calendar.DatesSet += (sender, e) => titleText.Text = e.View.Title;   // titleText: a TextBlock of yours
```

:::

`DatesSet` is raised only when the displayed range changes. Switching between two views that show the same dates
(for example `timeGridWeek` and `listWeek`) does not raise it; with the default formats the title of such views is
the same.

## Built-in views

Set the name on the `View` property of the control. Names are case-sensitive. `BuiltInViews` has a constant for
each name, so `"dayGridMonth"` can be written as `BuiltInViews.DayGridMonth`. The view shown when you set nothing is
`dayGridMonth`.

| Name | `BuiltInViews` constant | Shows | Period | Since |
|---|---|---|---|---|
| `dayGridMonth` | `DayGridMonth` | A month as a grid of day cells, in whole weeks | 1 month | v1.0 |
| `dayGridWeek` | `DayGridWeek` | A week as one row of day cells | 1 week | v1.0 |
| `dayGridDay` | `DayGridDay` | One day as a single cell | 1 day | v1.0 |
| `timeGridWeek` | `TimeGridWeek` | A week with a column per day and the time running down | 1 week | v1.0 |
| `timeGridDay` | `TimeGridDay` | One day as a column with the time running down | 1 day | v1.0 |
| `listDay` | `ListDay` | The events of a day as a list | 1 day | v1.0 |
| `listWeek` | `ListWeek` | The events of a week as a list under day headings | 1 week | v1.0 |
| `listMonth` | `ListMonth` | The events of a month as a list | 1 month | v1.0 |
| `listYear` | `ListYear` | The events of a year as a list | 1 year | v1.0 |
| `timelineDay` | `TimelineDay` | A day of time slots laid out from left to right | 1 day | v1.4 |
| `timelineWeek` | `TimelineWeek` | A week of time slots laid out from left to right | 1 week | v1.4 |
| `timelineMonth` | `TimelineMonth` | A month from left to right, a column per day | 1 month | v1.4 |
| `timelineYear` | `TimelineYear` | A year from left to right, a column per day, with a row of months | 1 year | v1.4 |
| `resourceTimeGridDay` | `ResourceTimeGridDay` | `timeGridDay` with a column per resource | 1 day | v1.4 |
| `resourceTimeGridWeek` | `ResourceTimeGridWeek` | `timeGridWeek` with columns per resource | 1 week | v1.4 |
| `resourceTimelineDay` | `ResourceTimelineDay` | `timelineDay` with a row per resource | 1 day | v1.4 |
| `resourceTimelineWeek` | `ResourceTimelineWeek` | `timelineWeek` with a row per resource | 1 week | v1.4 |
| `resourceTimelineMonth` | `ResourceTimelineMonth` | `timelineMonth` with a row per resource | 1 month | v1.4 |
| `resourceTimelineYear` | `ResourceTimelineYear` | `timelineYear` with a row per resource | 1 year | v1.4 |

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
```

In Avalonia and WPF the view can also be set in XAML:

```xml
<cal:EventCalendar View="timeGridWeek" />
```

- A name that is neither built in nor defined by you throws `InvalidOperationException` ("Unknown view").
- `BuiltInViews.Names` lists all built-in names.
- The default texts of the view buttons are the names of the periods ("Day", "Week", "Month", "Year"). Two views
  with the same period get the same text; give them names with the option `ButtonText`.

## Views you define

You can define a view of your own under a new name. It is based on a built-in view and changes its period or
options; `CalendarView.Type` is then your name.

```csharp
calendar.Engine.SetOptions(o =>
{
    ViewOptions fourDays = o.Views["fourDays"];
    fourDays.Type = BuiltInViews.TimeGridDay;            // the built-in view it is based on
    fourDays.Duration = CalendarDuration.FromDays(4);    // show four days
    o.ButtonText = new Dictionary<string, string> { ["fourDays"] = "4 days" };
    o.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,fourDays");
});
calendar.View = "fourDays";
```

Define the view before you set `View` to its name. The whole topic is in
[Custom view](../examples/custom-view.md).

## Related pages

- [Tutorial: Views and the toolbar](../tutorial/02-views.md)
- [Options: View and toolbar](../options/view-toolbar.md)
- Examples: [Month view](../examples/month-view.md), [Week view](../examples/week-view.md),
  [Day view](../examples/day-view.md), [List view](../examples/list-view.md), [Timeline](../examples/timeline.md)
- [Notifications](notifications.md): `DatesSet`
- [Duration](duration-object.md) and [Date format](date-format-object.md)
