# Timeline

Shows the time running from left to right, with the events as horizontal bars, and buttons to switch between a day, a week
and a month. Use it when you want to see how events follow each other over a longer time, as in a project plan.
The timeline views exist since v1.4. This example uses them without resources.

![The timeline of a day](/images/en/timeline.png)

## Code

The code is the same for the three UIs.

```csharp
calendar.View = BuiltInViews.TimelineWeek;
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "timelineDay,timelineWeek,timelineMonth");
calendar.SlotWidth = 40;                          // width of one slot (default 32)
calendar.SlotMinTime = TimeSpan.FromHours(8);     // show the days from 8:00 ...
calendar.SlotMaxTime = TimeSpan.FromHours(20);    // ... to 20:00
calendar.NowIndicator = true;
calendar.Engine.SetOptions(o =>
{
    // one-hour slots, in the day and the week timeline only
    o.Views[BuiltInViews.TimelineDay].Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("01:00"));
    o.Views[BuiltInViews.TimelineWeek].Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("01:00"));
});

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "design", Title = "Design", Color = "#6C5CE7",
    Start = today.AddHours(9), End = today.AddHours(15),
});
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "Review",                 // overlaps "Design": stacked below it
    Start = today.AddHours(13), End = today.AddHours(17),
});
calendar.AddEvent(new EventInput
{
    Id = "build", Title = "Build", Color = "#00897B", AllDay = true,
    Start = today.AddDays(1), End = today.AddDays(4),
});
```

## How it works

- [`View`](../options/view-toolbar.md#view): `timelineDay`, `timelineWeek`, `timelineMonth` and `timelineYear` are the timeline views
  without resources.
- [`SlotWidth`](../options/timeline.md#slotwidth): the width of one slot in the day and week timelines. What does not fit is reached by
  scrolling horizontally.
- [`SlotMinTime`](../options/time-grid.md#slotmintime), [`SlotMaxTime`](../options/time-grid.md#slotmaxtime) and
  [`NowIndicator`](../options/time-grid.md#nowindicator) work as in the time grid. The current time is a vertical line.
- [`SlotDuration`](../options/time-grid.md#slotduration) is set **for two views** through `Views[name]`, not for the whole calendar.
  The month and year timelines have a slot of one day; a `SlotDuration` set for the whole calendar would replace that too.
- Events that overlap in time are stacked, and the row grows with them. Events show their start time only.

## Notes

- **Month and year**: one column per day, widened to fill the control (scrolling when there is not enough room). The year timeline
  has a row of months above the days; its text follows [`MonthHeaderFormat`](../options/locale-formats.md#monthheaderformat).
  These two views have no line at the current time.
- **Week numbers**: `calendar.WeekNumbers = true;` adds a row of weeks to the heading, unless the view shows exactly one week
  ([`WeekNumbers`](../options/day-grid.md#weeknumbers)).
- The day and week timelines start scrolled to [`ScrollTime`](../options/time-grid.md#scrolltime) (default 6:00).
- **WinForms**: hold Shift and turn the mouse wheel to scroll horizontally.

## See also

- [Resource timeline](resource-timeline.md): the same views with a row per resource
- [Timeline options](../options/timeline.md)
- [Setting options](../options/index.md): options per view
