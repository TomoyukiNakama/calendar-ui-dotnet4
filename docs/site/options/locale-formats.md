# Locale and formats

These options decide the language of the built-in texts and how dates and times are written: the title, the day headers, the time labels and the time of events.

All format options have the type `DateFormat`. A .NET format string converts to it by itself, and a format can also be a function; the ways to make one are described in [Date format](../reference/date-format-object.md). None of the format options is a control property: set them with `Engine.SetOption` or `Engine.SetOptions`.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default (en-US) | Description |
|---|---|---|
| [`Culture`](#culture) | the current culture of the application | The culture of the texts and the date formats |
| [`TitleFormat`](#titleformat) | depends on the view | The title of the toolbar |
| [`DayHeaderFormat`](#dayheaderformat) | depends on the view | The day headers |
| [`DayCellFormat`](#daycellformat) | `10` | The date in a day cell |
| [`DayPopoverFormat`](#daypopoverformat) | `December 10, 2026` | The title of the "+N more" popup |
| [`EventTimeFormat`](#eventtimeformat) | `10:00 AM` | The time of an event |
| [`SlotLabelFormat`](#slotlabelformat) | `10:00 AM` | The time labels |
| [`ListDayFormat`](#listdayformat) | `Thursday` | The left text of a day heading in list views |
| [`ListDaySideFormat`](#listdaysideformat) | `December 10, 2026` | The right text of a day heading in list views |
| [`MonthHeaderFormat`](#monthheaderformat) | `December` | The month row of timeline headers |

The defaults are built-in formats that follow `Culture`. The sections show what they produce for `en-US` and for `ja-JP`.

Several formats set together:

```csharp
engine.SetOptions(o =>
{
    // A .NET format string converts to a DateFormat by itself
    o.DayHeaderFormat = "M/d (ddd)";
    o.EventTimeFormat = "H:mm";
    o.SlotLabelFormat = "H:mm";

    // A function of the date, or of the date and the culture of the calendar
    o.DayCellFormat = DateFormat.FromFunc(date => date.Day.ToString());
    o.ListDayFormat = DateFormat.FromFunc((date, culture) => date.ToString("dddd, MMM d", culture));

    // A function of the first and the last day shown
    o.TitleFormat = DateFormat.FromRangeFunc((start, end, culture) =>
        start == end ? start.ToString("yyyy/M/d", culture) : $"{start:yyyy/M/d} - {end:M/d}");
});
```

With `SetOption`, wrap a format string in `DateFormat.FromPattern`:

```csharp
engine.SetOption(CalendarOptionKeys.EventTimeFormat, DateFormat.FromPattern("H:mm"));
```

`TitleFormat` and `DayHeaderFormat` have different defaults in different views, so setting them globally, as above, changes every view. To change one view, set the format per view:

```csharp
engine.SetOptions(o =>
{
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.TitleFormat, DateFormat.FromPattern("MMM yyyy"));
    o.Views[BuiltInViews.TimeGridDay].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("dddd, MMM d"));
});
```

See also the [Date formats](../examples/date-formats.md) and [Locale](../examples/locale.md) examples.

## Culture

The culture that decides the language of the built-in texts and the date and time formats.

- **Type**: `CultureInfo`
- **Default**: `null`, which means the current culture of the application (`CultureInfo.CurrentCulture`)
- **Control property**: Avalonia `Culture`, WinForms `Culture`, WPF `Culture` (in XAML and in the designer: a culture name such as `"ja-JP"`)
- **EventCalendar (JavaScript) name**: `locale`

- **Texts.** The built-in texts (button texts, "All-day", "No events", "+N more") exist in English and Japanese. A culture whose language is Japanese (`ja`) gets Japanese; every other culture gets English. For another language, replace the texts with [`ButtonText`](view-toolbar.md#buttontext), [`AllDayContent`](time-grid.md#alldaycontent), [`NoEventsContent`](list.md#noeventscontent) and [`MoreLinkContent`](day-grid.md#morelinkcontent).
- **Formats.** Dates and times are formatted with the culture, whatever it is: day and month names, the order of day and month, 12 or 24 hours. This also applies to format strings and functions you set yourself.
- **First day of the week.** It is not taken from the culture. Set [`FirstDay`](date-navigation.md#firstday).

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("ja-JP");
```

```csharp
engine.SetOption(CalendarOptionKeys.Culture, CultureInfo.GetCultureInfo("ja-JP"));
```

::: code-group

```xml [Avalonia (.axaml)]
<cal:EventCalendar Culture="ja-JP" />
```

```xml [WPF (.xaml)]
<cal:EventCalendar Culture="ja-JP" />
```

:::

`CultureInfo` needs `using System.Globalization;`.

## TitleFormat

The format of the title in the toolbar.

- **Type**: `DateFormat`
- **Default**: decided by the view (see the table)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `titleFormat`

| Views | Default | en-US | ja-JP |
|---|---|---|---|
| `dayGridMonth`, `listMonth`, `timelineMonth`, `resourceTimelineMonth` | `DateFormat.YearMonth` | `December 2026` | `2026年12月` |
| `timeGridDay`, `listDay`, `resourceTimeGridDay`, `timelineDay`, `resourceTimelineDay` | `DateFormat.LongDate` | `December 10, 2026` | `2026年12月10日` |
| `listYear`, `timelineYear`, `resourceTimelineYear` | `DateFormat.Year` | `2026` | `2026年` |
| All other views (the week views, `dayGridDay`, your own views unless their base view says otherwise) | `DateFormat.MediumDateRange` | `Dec 6 – 12, 2026` | `2026年12月6日～12日` |

The title is made from two dates: the first and the last day of the displayed period (the last day itself, not the day after).

- A format made with `DateFormat.FromRangeFunc` receives both dates.
- Any other format (a pattern, a function of one date) is applied to each date, and the two results are joined with " – " ("～" in Japanese). When both results are the same text, it is shown once: the pattern `"MMMM yyyy"` gives "December 2026" for a month.

The current title is available as `engine.View.Title`.

## DayHeaderFormat

The format of the day headers in day grid, time grid and timeline views.

- **Type**: `DateFormat`
- **Default**: decided by the view (see the table)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `dayHeaderFormat`

| Views | Default | en-US | ja-JP |
|---|---|---|---|
| `dayGridMonth` | `DateFormat.WeekdayShort` | `Thu` | `木` |
| `dayGridDay`, `timeGridDay`, `resourceTimeGridDay`, `timelineDay`, `resourceTimelineDay` | `DateFormat.WeekdayLong` | `Thursday` | `木曜日` |
| `timelineMonth`, `timelineYear`, `resourceTimelineMonth`, `resourceTimelineYear` | `DateFormat.WeekdayShortDay` | `10 Thu` | `10日(木)` |
| All other views (the week views) | `DateFormat.WeekdayShortMonthDay` | `Thu, 12/10` | `12/10(木)` |

List views do not use this option; see [`ListDayFormat`](#listdayformat).

## DayCellFormat

The format of the date shown in each cell of the day grid views.

- **Type**: `DateFormat`
- **Default**: `DateFormat.DayNumber` — `10` (en-US), `10日` (ja-JP)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `dayCellFormat`

## DayPopoverFormat

The format of the title of the popup that the "+N more" link opens (see [`DayMaxEvents`](day-grid.md#daymaxevents)).

- **Type**: `DateFormat`
- **Default**: `DateFormat.LongDate` — `December 10, 2026` (en-US), `2026年12月10日` (ja-JP)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `dayPopoverFormat`

## EventTimeFormat

The format of the time shown on an event.

- **Type**: `DateFormat`
- **Default**: `DateFormat.Time` — `10:00 AM` (en-US), `10:00` (ja-JP)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `eventTimeFormat`

Whether the end is shown too is decided by [`DisplayEventEnd`](events.md#displayeventend). When it is, the format is applied to the start and the end as a range, by the rules described under [`TitleFormat`](#titleformat): the default gives `10:00 – 11:30 AM` (en-US) and `10:00～11:30` (ja-JP).

All-day events show no time. The formatted time is also what a function in [`EventContent`](events.md#eventcontent) receives as `TimeText`.

## SlotLabelFormat

The format of the time labels of time grid and timeline views.

- **Type**: `DateFormat`
- **Default**: `DateFormat.Time` — `10:00 AM` (en-US), `10:00` (ja-JP)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `slotLabelFormat`

How often a label appears is decided by [`SlotLabelInterval`](time-grid.md#slotlabelinterval).

## ListDayFormat

The format of the text at the start (left) of a day heading in list views.

- **Type**: `DateFormat`
- **Default**: `DateFormat.WeekdayLong` — `Thursday` (en-US), `木曜日` (ja-JP)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `listDayFormat`

## ListDaySideFormat

The format of the text at the end (right) of a day heading in list views.

- **Type**: `DateFormat`
- **Default**: `DateFormat.LongDate` — `December 10, 2026` (en-US), `2026年12月10日` (ja-JP)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `listDaySideFormat`

## MonthHeaderFormat

The format of the month row in the header of the month and year timelines (`timelineMonth`, `timelineYear` and their resource variants).

- **Type**: `DateFormat`
- **Default**: `DateFormat.MonthLong` — `December` (en-US), `12月` (ja-JP)
- **Control property**: none; set it with `Engine.SetOption`
- **Since**: v1.4
- **EventCalendar (JavaScript) name**: `monthHeaderFormat`

```csharp
engine.SetOption(CalendarOptionKeys.MonthHeaderFormat, DateFormat.FromPattern("MMM"));
```
