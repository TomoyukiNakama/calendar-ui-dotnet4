# Day view

Shows a single day as a time grid with 15-minute slots, scrolled to the morning, with a line at the current time and a
marker under the mouse pointer. Use it for a detailed plan of one day, such as appointments.

![The day view](/images/en/day-view.png)

## Code

The code is the same for the three UIs.

```csharp
calendar.View = BuiltInViews.TimeGridDay;
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "");
calendar.SlotDuration = TimeSpan.FromMinutes(15);   // 15-minute slots
calendar.ScrollTime = TimeSpan.FromHours(8);        // start scrolled to 8:00
calendar.NowIndicator = true;                       // a line at the current time
calendar.Pointer = true;                            // a marker at the time under the pointer
calendar.Engine.SetOptions(o =>
{
    o.SlotLabelInterval = TimeSpan.FromMinutes(30); // a time label every 30 minutes
});

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "checkup", Title = "Check-up",
    Start = today.AddHours(9), End = today.AddHours(9).AddMinutes(45),
});
calendar.AddEvent(new EventInput
{
    Id = "call", Title = "Call with the supplier", Color = "#00897B",
    Start = today.AddHours(10).AddMinutes(15), End = today.AddHours(10).AddMinutes(30),
});
calendar.AddEvent(new EventInput
{
    Id = "lunch", Title = "Lunch",
    Start = today.AddHours(12), End = today.AddHours(13),
});
```

## How it works

- [`View`](../options/view-toolbar.md#view): `timeGridDay` shows the current date of the calendar, which is today at the start.
  The buttons `prev` and `next` move by one day.
- [`SlotDuration`](../options/time-grid.md#slotduration): the length of one slot (default 30 minutes).
- [`ScrollTime`](../options/time-grid.md#scrolltime): the time the grid is scrolled to at first (default 6:00). It is applied again when
  the view or the period changes.
- [`NowIndicator`](../options/time-grid.md#nowindicator) and [`Pointer`](../options/interaction.md#pointer): the line at the current time
  and the marker under the pointer.
- [`SlotLabelInterval`](../options/time-grid.md#slotlabelinterval): how often a time label is written. This option is not a control
  property, so it is set through `calendar.Engine.SetOptions`. Without it, slots shorter than an hour get a label every hour.

## Variations

- **Start on another day**: `calendar.GotoDate(new DateTime(2027, 4, 1));` ([Methods](../reference/methods.md)).
  Dates are wall-clock times; the calendar does not convert between time zones.
- **A day that ends after midnight**: `calendar.SlotMaxTime = TimeSpan.FromHours(26);` shows the time until 2:00 of the next day in the
  same column ([`SlotMaxTime`](../options/time-grid.md#slotmaxtime)).
- **Step by a week**: `calendar.Engine.SetOptions(o => o.DateIncrement = CalendarDuration.FromWeeks(1));` makes `prev` and `next` jump
  to the same weekday ([`DateIncrement`](../options/date-navigation.md#dateincrement)).
- `dayGridDay` shows the day as one cell, `listDay` as a list, `timelineDay` as a timeline.

## See also

- [Week view](week-view.md)
- [Custom view](custom-view.md): a time grid of four days
- [Time grid options](../options/time-grid.md)
