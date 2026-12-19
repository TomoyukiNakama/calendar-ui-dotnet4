# Valid range

Limits the calendar to this month and the two months after it. Days outside the range are shown as disabled, and the
toolbar buttons stop at the ends. Use it for bookings that are only accepted for a certain period.

![Days outside the valid range are disabled](/images/en/valid-range.png)

## Code

The code is the same for the three UIs.

```csharp
DateTime today = DateTime.Today;
DateTime first = new DateTime(today.Year, today.Month, 1);
DateTime last = first.AddMonths(3).AddDays(-1);   // the last day of the month after next; it is part of the range

calendar.Editable = true;
calendar.Selectable = true;
calendar.Engine.SetOption(CalendarOptionKeys.ValidRange, new ValidRange(first, last));
```

## How it works

- [`ValidRange`](../options/date-navigation.md#validrange): the range of dates the user can go to and work with. It is created with
  `new ValidRange(start, end)`. Both days belong to the range. The option is not a control property, so it is set through
  `calendar.Engine`.
- Days outside the range are drawn as disabled. They cannot be clicked or selected, and events cannot be dragged onto them.
- The toolbar buttons `prev`, `next` and `today` are disabled when all days they would show are outside the range.
- [`Editable`](../options/interaction.md#editable) and [`Selectable`](../options/interaction.md#selectable) are switched on here only so
  that you can try dragging and selecting at the edge of the range.

## Variations

- **Open on one side**: pass `null` for the side without a limit. `new ValidRange(DateTime.Today, null)` allows today and the future,
  `new ValidRange(null, DateTime.Today)` today and the past.
- **Remove the limit**: `calendar.Engine.SetOption(CalendarOptionKeys.ValidRange, ValidRange.Unbounded);`
- **Check a date yourself**: `calendar.Engine.GetOption(CalendarOptionKeys.ValidRange).IsOutside(date)` returns `true` for a date
  outside the range. Pass a date without a time of day (`date.Date`).

## Notes

- `calendar.Next()`, `calendar.Prev()` and `calendar.GotoDate(...)` called from your code are **not** limited. Check the date before
  you call them if you need that.
- The times of `start` and `end` are ignored; the range is made of whole days. Dates are wall-clock times and are not converted between
  time zones.

## See also

- [Drag constraints](drag-constraints.md): limiting where a single event can go
- [Highlighted dates](highlighted-dates.md)
- [Date and navigation options](../options/date-navigation.md)
