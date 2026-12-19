# Highlighted dates

Gives some days another background: here two company holidays and December 25. Use it for public holidays, closing days
or deadlines that are not events.

![Highlighted dates in the month view](/images/en/highlighted-dates.png)

## Code

The code is the same for the three UIs.

```csharp
DateTime today = DateTime.Today;
calendar.Engine.SetOption(CalendarOptionKeys.HighlightedDates, new[]
{
    today.AddDays(3),
    today.AddDays(10),
    new DateTime(today.Year, 12, 25),
});

// Optional: another highlight color (since v1.4)
calendar.CalendarTheme = CalendarTheme.Light.WithHighlightBackground("#FFE4E6");
```

## How it works

- [`HighlightedDates`](../options/date-navigation.md#highlighteddates): the list of days to highlight. Times of day are ignored.
  The option is not a control property, so it is set through `calendar.Engine`.
- The days get the color `HighlightBackground` of the theme: a light blue (`#ECFEFF`) in the light theme and a dark blue (`#053345`)
  in the dark theme.
- The highlight appears in every kind of view: as the background of the day cell in the day grid, of the day column in the time grid
  and the timeline, and of the day heading in the list views.
- `WithHighlightBackground` creates a theme with another highlight color; see [Dark and custom themes](dark-theme.md).

## Variations

- **Change the days later**: set the option again with a new list. The calendar does not watch the list, so do not
  rely on changing an array or list you passed before.
- **Only the days that are shown**: compute the list when the period changes. The control raises the notification (.NET event)
  `DatesSet` with the period that is shown; see [Notifications](../reference/notifications.md).
- **Remove all highlights**: `calendar.Engine.ResetOption(CalendarOptionKeys.HighlightedDates);`

## Notes

- A highlighted day is a matter of display only. It can still be clicked and selected, and events can be dropped on it. To keep the
  user away from days, use [Valid range](valid-range.md) or a [drag constraint](drag-constraints.md).
- Today has its own background (`TodayBackground` of the theme).
- To color a period *with a label*, a background event is the better tool: see [Background events](background-events.md).

## See also

- [Dark and custom themes](dark-theme.md)
- [Theming](../more/theming.md): all colors of a theme
- [Date and navigation options](../options/date-navigation.md)
