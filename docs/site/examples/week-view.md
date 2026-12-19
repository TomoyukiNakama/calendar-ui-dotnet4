# Week view

Shows one week as a time grid: a column per day, with the time running from top to bottom. The example limits the grid
to the hours people work and marks the current time. Use it when the time of day matters, as in a schedule.

![The week view](/images/en/week-view.png)

## Code

The code is the same for the three UIs.

```csharp
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(7);    // show the day from 7:00 ...
calendar.SlotMaxTime = TimeSpan.FromHours(21);   // ... to 21:00
calendar.NowIndicator = true;                    // a line at the current time

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "conference", Title = "Conference", AllDay = true,
    Start = today, End = today.AddDays(2),
});
calendar.AddEvent(new EventInput
{
    Id = "standup", Title = "Stand-up",
    Start = today.AddHours(9), End = today.AddHours(9).AddMinutes(30),
});
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "Design review", Color = "#6C5CE7",
    Start = today.AddHours(13), End = today.AddHours(14).AddMinutes(30),
});
calendar.AddEvent(new EventInput
{
    Id = "pairing", Title = "Pairing",               // overlaps the review
    Start = today.AddHours(14), End = today.AddHours(15),
});
```

## How it works

- [`View`](../options/view-toolbar.md#view): `timeGridWeek` shows the week that contains the current date of the calendar (today at the start).
- [`SlotMinTime`](../options/time-grid.md#slotmintime) and [`SlotMaxTime`](../options/time-grid.md#slotmaxtime): the first and the last
  time of day that is shown (default 0:00 to 24:00). The control properties are `TimeSpan` values.
- [`NowIndicator`](../options/time-grid.md#nowindicator): draws a line at the current time in the column of today. The line moves by itself.
- Events with a time are placed at their time. All-day events are shown in the "all-day" row above the grid.
- Events that overlap in time are drawn slightly over each other; see [`SlotEventOverlap`](../options/time-grid.md#sloteventoverlap).

## Variations

- **Finer slots**: `calendar.SlotDuration = TimeSpan.FromMinutes(15);` (default 30 minutes), and
  `calendar.SlotHeight = 32;` for higher slots ([`SlotDuration`](../options/time-grid.md#slotduration),
  [`SlotHeight`](../options/time-grid.md#slotheight)).
- **Working week**: `calendar.Engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });`
  removes the weekend columns ([`HiddenDays`](../options/date-navigation.md#hiddendays)).
- **Events outside the hours**: an event at 22:00 is not visible with the settings above. Set
  [`FlexibleSlotTimeLimits`](../options/time-grid.md#flexibleslottimelimits) to `true` to let the grid grow when such events exist.
- **Without the all-day row**: `calendar.AllDaySlot = false;` ([`AllDaySlot`](../options/time-grid.md#alldayslot)).
- `dayGridWeek` shows the week as one row of day cells, `listWeek` as a list, `timelineWeek` as a timeline.

## See also

- [Day view](day-view.md), [List view](list-view.md), [Timeline](timeline.md)
- [Time grid options](../options/time-grid.md)
- [Resource columns](resource-columns.md): the same grid with a column per resource
