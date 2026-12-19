# Date formats

Changes how the calendar writes dates and times: 24-hour times, shorter day headings in the week view, a title of your own.
Use it when the formats of the culture are not the ones your application uses elsewhere.

## Code

The code is the same for the three UIs.

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek");
calendar.Engine.SetOptions(o =>
{
    // .NET format strings (a string converts to a DateFormat)
    o.EventTimeFormat = "H:mm";
    o.SlotLabelFormat = "H:mm";

    // A function of the date
    o.DayCellFormat = DateFormat.FromFunc(date => date.Day == 1 ? date.ToString("MMM d") : date.Day.ToString());

    // For one view only: the day headings and the title of the week view
    ViewOptions week = o.Views[BuiltInViews.TimeGridWeek];
    week.Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("ddd d"));
    week.Set(CalendarOptionKeys.TitleFormat, DateFormat.FromRangeFunc((start, end, culture) =>
        start.ToString("d MMM", culture) + " - " + end.ToString("d MMM yyyy", culture)));

    // For one view only: the title of the month view
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.TitleFormat, DateFormat.FromPattern("MMMM yyyy"));
});
```

## How it works

Every format option has the type [`DateFormat`](../reference/date-format-object.md). There are four ways to create one:

| Way | Use |
|---|---|
| A string, or `DateFormat.FromPattern("ddd d")` | A .NET date format string. Names of weekdays and months are written in the language of `Culture` |
| `DateFormat.FromFunc(date => ...)` | A function from the date to the text. A second form also receives the culture: `(date, culture) => ...` |
| `DateFormat.FromRangeFunc((start, end, culture) => ...)` | A function of a start and an end, for the title and for event times |
| `DateFormat.MediumDateRange`, `DateFormat.Time` ... | The built-in formats that the defaults use |

The format options are not control properties. Set them through `calendar.Engine.SetOptions`.

| Option | What it formats |
|---|---|
| [`TitleFormat`](../options/locale-formats.md#titleformat) | The title on the toolbar |
| [`DayHeaderFormat`](../options/locale-formats.md#dayheaderformat) | The day headings of the day grid, the time grid and the timeline |
| [`DayCellFormat`](../options/locale-formats.md#daycellformat) | The date in a day cell of the day grid |
| [`DayPopoverFormat`](../options/locale-formats.md#daypopoverformat) | The title of the "+N more" popup |
| [`EventTimeFormat`](../options/locale-formats.md#eventtimeformat) | The time of an event |
| [`SlotLabelFormat`](../options/locale-formats.md#slotlabelformat) | The time labels of the time grid and the timeline |
| [`ListDayFormat`](../options/locale-formats.md#listdayformat), [`ListDaySideFormat`](../options/locale-formats.md#listdaysideformat) | The left and the right text of a day heading in list views |
| [`MonthHeaderFormat`](../options/locale-formats.md#monthheaderformat) | The row of months in the month and year timelines (since v1.4) |

## Notes

- **Set `TitleFormat` and `DayHeaderFormat` per view.** Their defaults differ from view to view (a month title is "December 2026", a week
  title "Dec 6 – 12, 2026"). A value set for the whole calendar is used by all views, which is rarely what you want. `Views[name].Set(...)`
  sets it for one view, as above.
- **Titles and event times are ranges.** The format gets a start and an end; for a title, the end is the last day of the period. A format
  that is not made with `FromRangeFunc` is applied to both and the results are joined with " – ". When both give the same text, it is
  written once: that is why `"MMMM yyyy"` works as a month title.
- Whether an event shows its end time is decided by [`DisplayEventEnd`](../options/events.md#displayeventend), not by the format.
- When you only want the usual formats of another country, set [`Culture`](../options/locale-formats.md#culture) instead; see
  [Locale](locale.md).

## See also

- [Locale](locale.md)
- [Custom event content](custom-event-content.md): changing the whole text of an event, not only its time
- [Locale and format options](../options/locale-formats.md): the default of each format
