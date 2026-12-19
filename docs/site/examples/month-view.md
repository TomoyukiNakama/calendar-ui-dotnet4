# Month view

Shows a whole month as a table of day cells, with the weeks starting on Monday and busy days folded into "+N more".
Use it as the overview of a calendar application.

![The month view with a "+N more" link](/images/en/more-link.png)

## Code

The code is the same for the three UIs.

```csharp
calendar.View = BuiltInViews.DayGridMonth;   // the default view
calendar.FirstDay = DayOfWeek.Monday;        // weeks start on Monday
calendar.DayMaxEvents = true;                // weeks of equal height; what does not fit becomes "+N more"

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "trip", Title = "Business trip", AllDay = true,
    Start = today.AddDays(2), End = today.AddDays(5),   // 3 days: the end is the day after the last day
});
for (int i = 0; i < 6; i++)
{
    calendar.AddEvent(new EventInput
    {
        Id = "meeting" + i, Title = "Meeting " + (i + 1),
        Start = today.AddHours(9 + i), End = today.AddHours(10 + i),
    });
}
```

In Avalonia and WPF you can set the three options as attributes instead:

```xml
<cal:EventCalendar x:Name="calendar" View="dayGridMonth" FirstDay="Monday" DayMaxEvents="True" />
```

## How it works

- [`View`](../options/view-toolbar.md#view): the name of the view. `dayGridMonth` is the view you get when you set nothing.
- [`FirstDay`](../options/date-navigation.md#firstday): the first day of the week (default Sunday). It decides the order of the columns.
- [`DayMaxEvents`](../options/day-grid.md#daymaxevents): when `true`, the rows share the height of the control and the events that
  do not fit are hidden behind "+N more". The user clicks it to open a small popup with all events of that day.
- The month view shows whole weeks, so it also contains days of the previous and the next month. Their numbers are dimmed.
- Events show their start time only. All-day events and events that span several days are drawn as a bar across the days.

## Variations

- **Without `DayMaxEvents`** (the default) no event is hidden: a row grows with its events, and the view scrolls vertically.
- **Text of "+N more"**: set [`MoreLinkContent`](../options/day-grid.md#morelinkcontent), for example
  `calendar.Engine.SetOptions(o => o.MoreLinkContent = count => count + " more");`.
- **Popup from code**: `calendar.OpenPopup(date)` opens the popup of a day that is shown, `calendar.ClosePopup()` closes it,
  and `calendar.PopupDate` tells you which day is open ([Methods](../reference/methods.md)).
- **No weekends**: `calendar.Engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });`
  removes the two columns ([`HiddenDays`](../options/date-navigation.md#hiddendays)).
- `dayGridWeek` and `dayGridDay` show the same kind of cells for one week or one day.

## See also

- [Week numbers](week-numbers.md) and [Highlighted dates](highlighted-dates.md)
- [Day grid options](../options/day-grid.md)
- [Date formats](date-formats.md): the texts of the day headings and of the day numbers
