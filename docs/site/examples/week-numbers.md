# Week numbers

Shows the number of each week in the month view and changes its text from "W51" to "Week 51". Use it where people plan
by calendar week.

![Week numbers in the month view](/images/en/week-numbers.png)

## Code

The code is the same for the three UIs.

```csharp
calendar.View = BuiltInViews.DayGridMonth;
calendar.FirstDay = DayOfWeek.Monday;   // weeks from Monday to Sunday: ISO week numbers
calendar.WeekNumbers = true;
calendar.Engine.SetOptions(o =>
{
    o.WeekNumberContent = (week, date) => "Week " + week;
});
```

## How it works

- [`WeekNumbers`](../options/day-grid.md#weeknumbers): shows the week number in the day grid views (`dayGridMonth`, `dayGridWeek`,
  `dayGridDay`). It is written into the cell of the Monday, or of the Sunday when the week starts on Sunday.
- [`FirstDay`](../options/date-navigation.md#firstday) decides how weeks are counted. When the week starts on Sunday (the default),
  week 1 is the week that contains January 1. With any other first day, the ISO rule is used: week 1 is the week that contains the
  first Thursday of the year.
- [`WeekNumberContent`](../options/day-grid.md#weeknumbercontent): a function that returns the text from the week number and a date of
  that week. Without it, the text is "W" and two digits ("W05"). It is not a control property, so it is set through
  `calendar.Engine.SetOptions`.

## Variations

- **Number only**: `o.WeekNumberContent = (week, date) => week.ToString();`
- **Timelines** (since v1.4): with `WeekNumbers`, the timeline views get a row of weeks in the heading, unless the view shows exactly
  one week. The same `WeekNumberContent` is used. See [Timeline](timeline.md).
- **In XAML** (Avalonia, WPF): `WeekNumbers="True"` on the `EventCalendar` element. In WinForms, the property is in the property grid
  of the designer.

## Notes

- The time grid and list views do not show week numbers.
- The week number is drawn at 0.85 times the font size of the control, like the text of events.

## See also

- [Month view](month-view.md)
- [Day grid options](../options/day-grid.md)
- [Locale](locale.md): the first day of the week does not follow the culture
