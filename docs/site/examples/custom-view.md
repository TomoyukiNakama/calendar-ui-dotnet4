# Custom view

Defines two views of your own: a time grid of four days and a list of two weeks. A custom view is a built-in view under a
new name, with another duration and other options. Use it when the built-in periods (day, week, month, year) do not fit.

![A time grid of four days](/images/en/custom-view.png)

## Code

The code is the same for the three UIs. It needs `using System.Collections.Generic;`.

```csharp
calendar.Engine.SetOptions(o =>
{
    // A time grid of four days
    ViewOptions fourDays = o.Views["fourDays"];
    fourDays.Type = BuiltInViews.TimeGridDay;                  // the built-in view it is made from
    fourDays.Duration = CalendarDuration.FromDays(4);          // show four days
    fourDays.Set(CalendarOptionKeys.TitleFormat, DateFormat.MediumDateRange);
    fourDays.Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("00:15"));

    // A list of two weeks
    ViewOptions twoWeeks = o.Views["twoWeeks"];
    twoWeeks.Type = BuiltInViews.ListWeek;
    twoWeeks.Duration = CalendarDuration.FromWeeks(2);

    o.ButtonText = new Dictionary<string, string>
    {
        ["fourDays"] = "4 days",
        ["twoWeeks"] = "2 weeks",
    };
    o.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,fourDays,twoWeeks");
});
calendar.View = "fourDays";   // only after the view has been defined
```

## How it works

- `Views["name"]` returns the options of the view with that name and creates them when the name is new. The name is yours to choose.
- `Type`: the built-in view the new view is made from. It decides the kind of display (day grid, time grid, list or timeline) and
  the default values, such as the formats.
- `Duration`: the period shown at once ([`Duration`](../options/date-navigation.md#duration)). `prev` and `next` move by this period.
  Create it with [`CalendarDuration`](../reference/duration-object.md). A duration in weeks starts on the first day of the week.
- `Set(CalendarOptionKeys.X, value)`: any other option, for this view only. Here the title is written as a date range
  ([`TitleFormat`](../options/locale-formats.md#titleformat)) and the slots are 15 minutes long.
- [`ButtonText`](../options/view-toolbar.md#buttontext) names the buttons, and [`HeaderToolbar`](../options/view-toolbar.md#headertoolbar)
  places them. A custom view is used like a built-in one: on the toolbar and in `View`.

## Notes

- Set `View` to the new name **after** defining it. An unknown name throws `InvalidOperationException`. For the same reason, do not
  write the name in the `View` attribute in XAML; set it from code as above.
- `Type` must be the name of a built-in view. You can change the duration and the options, but you cannot create a new kind of display.
- A view made from a resource view (`resourceTimeGridDay`, `resourceTimelineWeek` ...) shows resources as well (since v1.4).
- To change an option of a built-in view only, use the same `Views` collection with the built-in name:
  `o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("00:15"));`
  ([Setting options](../options/index.md)).

## See also

- [Toolbar buttons](toolbar-buttons.md)
- [Day view](day-view.md) and [List view](list-view.md): the views this example starts from
- [View](../reference/view-object.md): reading the name, the title and the period of the current view
