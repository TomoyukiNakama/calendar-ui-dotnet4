# Date format

`DateFormat` (namespace `CalendarUI`) describes how a date, a time, or a range of dates is turned into text. All
options that decide how dates are written — the title, the day headers, the event times — take a `DateFormat`.

The simplest `DateFormat` is a .NET format string. You can assign the string as it is:

```csharp
calendar.Engine.SetOptions(o =>
{
    o.DayHeaderFormat = "M/d (ddd)";
    o.EventTimeFormat = "H:mm";
});
```

None of the format options is a property of the controls, so they are set through `calendar.Engine`, in the same
way in all three UIs.

## Creating a format

| How | What it is |
|---|---|
| Assign a string, or `DateFormat.FromPattern("M/d (ddd)")` | A .NET date format string. Day and month names come out in the language of `Culture` |
| `DateFormat.FromFunc(date => ...)` | A function from the date to the text (`Func<DateTime, string>`) |
| `DateFormat.FromFunc((date, culture) => ...)` | A function from the date and the calendar's `Culture` |
| `DateFormat.FromRangeFunc((start, end, culture) => ...)` | A function from a start and an end, for the title and for event times |
| A static property such as `DateFormat.LongDate` | A built-in format, the ones the defaults use (listed below) |

```csharp
calendar.Engine.SetOptions(o =>
{
    // A .NET format string (a string converts to a DateFormat implicitly)
    o.SlotLabelFormat = "H:mm";

    // A function
    o.DayCellFormat = DateFormat.FromFunc(date => date.Day.ToString());
    o.ListDayFormat = DateFormat.FromFunc((date, culture) => date.ToString("dddd, MMM d", culture));

    // A function of the range. For the title, the end is the last day of the period
    o.TitleFormat = DateFormat.FromRangeFunc((start, end, culture) =>
        start == end ? start.ToString("yyyy/M/d", culture) : start.ToString("yyyy/M/d", culture) + " - " + end.ToString("M/d", culture));
});
```

`FromPattern`, `FromFunc` and `FromRangeFunc` throw `ArgumentNullException` for `null`. A `DateFormat` cannot be
changed after it is created.

## Ranges

Two options format a range instead of one date: the title (`TitleFormat`, from the first to the last day of the
period) and the event time (`EventTimeFormat`, from start to end, when the end is shown).

- A format made with `FromRangeFunc` gets both dates and decides everything.
- Any other format is applied to the start and to the end, and the two texts are joined with " – " ("～" in
  Japanese). When both texts are the same, it is written once. A month view with the title format `"MMMM yyyy"`
  therefore shows "December 2026", not "December 2026 – December 2026".

## Where formats are used

The default texts are examples for the cultures `en-US` and `ja-JP`.

| Option | What it formats | Default (en-US / ja-JP) |
|---|---|---|
| `TitleFormat` | The title in the toolbar | Week: `Dec 6 – 12, 2026` / `2026年12月6日～12日`; month: `December 2026` / `2026年12月`; day: `December 10, 2026` / `2026年12月10日`; year: `2026` / `2026年` |
| `DayHeaderFormat` | The headers of the day columns | Week: `Thu, 12/10` / `12/10(木)`; month: `Thu` / `木`; day: `Thursday` / `木曜日`; month and year timelines: `10 Thu` / `10日(木)` |
| `DayCellFormat` | The date in the cells of day grid views | `10` / `10日` |
| `DayPopoverFormat` | The title of the "+N more" popup | `December 10, 2026` / `2026年12月10日` |
| `EventTimeFormat` | The time of events | `10:00 AM`, with end `10:00 – 11:30 AM` / `10:00`, with end `10:00～11:30` |
| `SlotLabelFormat` | The time labels of time grids and timelines | `10:00 AM` / `10:00` |
| `ListDayFormat` | The left side of a day heading in list views | `Thursday` / `木曜日` |
| `ListDaySideFormat` | The right side of a day heading in list views | `December 10, 2026` / `2026年12月10日` |
| `MonthHeaderFormat` | The month row of month and year timelines (since v1.4) | `December` / `12月` |

The defaults of `TitleFormat` and `DayHeaderFormat` depend on the view. Once you set the option, **every** view
uses your format. To change one view only, set the format for that view:

```csharp
calendar.Engine.SetOptions(o =>
{
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.TitleFormat, DateFormat.FromPattern("MMMM yyyy"));
    o.Views[BuiltInViews.TimeGridDay].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("dddd, MMM d"));
});
```

Whether the end time of an event is shown is decided by the option `DisplayEventEnd` (on by default in time grids
and lists, off in day grids and timelines), not by the format.

## Built-in formats

These static properties are the formats the defaults are made of. They follow the culture: `en-US` and `ja-JP`
give the texts below, other cultures a close equivalent built from the culture's own patterns.

| Property | en-US | ja-JP |
|---|---|---|
| `DateFormat.Year` | `2026` | `2026年` |
| `DateFormat.YearMonth` | `December 2026` | `2026年12月` |
| `DateFormat.LongDate` | `December 10, 2026` | `2026年12月10日` |
| `DateFormat.MediumDateRange` | `Dec 6 – 12, 2026` (one day: `Dec 10, 2026`) | `2026年12月6日～12日` |
| `DateFormat.MonthLong` | `December` | `12月` |
| `DateFormat.WeekdayShort` | `Thu` | `木` |
| `DateFormat.WeekdayLong` | `Thursday` | `木曜日` |
| `DateFormat.WeekdayShortMonthDay` | `Thu, 12/10` | `12/10(木)` |
| `DateFormat.WeekdayShortDay` | `10 Thu` | `10日(木)` |
| `DateFormat.DayNumber` | `10` | `10日` |
| `DateFormat.Time` | `10:00 AM` (range: `10:00 – 11:30 AM`) | `10:00` (range: `10:00～11:30`) |

Use them to put a default back for one view, or to reuse one in another place:

```csharp
calendar.Engine.SetOptions(o => o.ListDaySideFormat = DateFormat.WeekdayShortMonthDay);
```

## Using a format yourself

A `DateFormat` has two methods, so you can produce the same texts as the calendar in your own UI:

| Method | Returns |
|---|---|
| `Format(date, culture)` | The text of one date |
| `FormatRange(start, end, culture)` | The text of a range (see "Ranges" above) |

```csharp
CalendarEngine engine = calendar.Engine;
DateFormat format = engine.GetOption(CalendarOptionKeys.DayPopoverFormat);
string text = format.Format(new DateTime(2026, 12, 10), engine.Culture);   // "December 10, 2026" in en-US
```

## Related pages

- [Options: Locale and formats](../options/locale-formats.md)
- [Example: Date formats](../examples/date-formats.md) and [Locale](../examples/locale.md)
- [View](view-object.md): the `Title` of a view is made with `TitleFormat`
