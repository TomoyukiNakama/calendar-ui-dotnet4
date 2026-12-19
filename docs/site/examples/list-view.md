# List view

Shows the events of a period as a list under a heading per day, with buttons to switch between a day, a week and a month.
When the period has no events, a text is shown and a click on it goes back to today. Use it as an agenda.

![The list view of a week](/images/en/list-view.png)

## Code

The code is the same for the three UIs.

```csharp
calendar.View = BuiltInViews.ListWeek;
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "listDay,listWeek,listMonth");
calendar.NoEventsContent = "Nothing planned. Click to go to today.";
calendar.Engine.SetOptions(o =>
{
    o.NoEventsClick = view => calendar.GotoToday();   // a click on the text above
});

DateTime today = DateTime.Today;
calendar.AddEvent(new EventInput
{
    Id = "standup", Title = "Stand-up",
    Start = today.AddHours(9), End = today.AddHours(9).AddMinutes(15),
});
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "Design review", Color = "#6C5CE7",
    Start = today.AddHours(13), End = today.AddHours(14).AddMinutes(30),
});
calendar.AddEvent(new EventInput
{
    Id = "holiday", Title = "Day off", AllDay = true,
    Start = today.AddDays(1),
});
calendar.AddEvent(new EventInput
{
    Id = "release", Title = "Release (overnight)", Color = "#D63031",   // listed on both days
    Start = today.AddDays(2).AddHours(22), End = today.AddDays(3).AddHours(2),
});
```

## How it works

- [`View`](../options/view-toolbar.md#view): `listWeek` lists the events of one week. Only days with events get a heading; under it
  there is a row per event with a colored dot, the time and the title.
- [`HeaderToolbar`](../options/view-toolbar.md#headertoolbar): the right part holds a button for each of the three list views.
- [`NoEventsContent`](../options/list.md#noeventscontent): the text in the middle of the view when the period has no events
  (built-in: "No events").
- [`NoEventsClick`](../options/list.md#noeventsclick): called when the user clicks that text. The argument is the current
  [view](../reference/view-object.md). It is not a control property, so it is set through `calendar.Engine.SetOptions`.
- An event that spans several days is listed on each of its days.

## Notes

- There are four list views: `listDay`, `listWeek`, `listMonth` and `listYear`.
- The user cannot select a range in a list view ([`Selectable`](../options/interaction.md#selectable) has no effect there).
- The day heading has a left and a right text: [`ListDayFormat`](../options/locale-formats.md#listdayformat) (the weekday by default) and
  [`ListDaySideFormat`](../options/locale-formats.md#listdaysideformat) (the date). The time of an event follows
  [`EventTimeFormat`](../options/locale-formats.md#eventtimeformat).
- If you put `timeGridWeek` and `listWeek` on the toolbar together, both buttons read "Week". Give them names with `ButtonText`,
  as in [Toolbar buttons](toolbar-buttons.md).

## See also

- [Custom view](custom-view.md): a list of two weeks
- [Date formats](date-formats.md)
- [List options](../options/list.md)
