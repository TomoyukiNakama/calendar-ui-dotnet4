# List

Options of the list views (`listDay`, `listWeek`, `listMonth`, `listYear`), which show the events of the period as rows under day headings. Both options are about the one case a list handles specially: a period without events.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`NoEventsContent`](#noeventscontent) | `null` (built-in text) | The text of a list without events |
| [`NoEventsClick`](#noeventsclick) | `null` | Called when the "no events" text is clicked |

The day headings of a list are formatted with [`ListDayFormat`](locale-formats.md#listdayformat) (left) and [`ListDaySideFormat`](locale-formats.md#listdaysideformat) (right), the time of a row with [`EventTimeFormat`](locale-formats.md#eventtimeformat). See also the [List view](../examples/list-view.md) example.

## NoEventsContent

The text a list view shows when the displayed period has no events.

- **Type**: `string`
- **Default**: `null` — the built-in text: "No events", or "予定はありません" when the language of [`Culture`](locale-formats.md#culture) is Japanese
- **Control property**: Avalonia `NoEventsContent`, WinForms `NoEventsContent`, WPF `NoEventsContent` (an empty string means the built-in text); since v1.1
- **EventCalendar (JavaScript) name**: `noEventsContent`

The text is shown in the middle of the view.

```csharp
calendar.NoEventsContent = "Nothing planned in this period";
```

```csharp
engine.SetOption(CalendarOptionKeys.NoEventsContent, "Nothing planned in this period");
engine.SetOption(CalendarOptionKeys.NoEventsClick,
    view => Debug.WriteLine("Nothing planned in " + view.Title));
```

`Debug` needs `using System.Diagnostics;`.

## NoEventsClick

A function that is called when the user clicks the [`NoEventsContent`](#noeventscontent) text.

- **Type**: `Action<CalendarView>`
- **Default**: `null` (a click does nothing)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `noEventsClick`

The argument is the current view (see [View](../reference/view-object.md)): its `Title`, and `CurrentStart` / `CurrentEnd` for the period, are what you need to offer "create the first event of this period".

Unlike the other clicks, this one is an option, not a notification of the control. The example under [`NoEventsContent`](#noeventscontent) sets both options.
