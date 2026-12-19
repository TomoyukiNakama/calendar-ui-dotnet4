# 1. Show events

In this step you put three events on the calendar: a short meeting, a longer one in its own color, and a trip that
lasts two days. You learn how an event is described and how the calendar gets its events.

You start from the empty window of [About the tutorial](index.md).

## The first event

An event is described by an `EventInput`. Only `Start` is required, but an event usually also has an `Id`, a `Title`
and an `End`. Add this to the constructor, after `InitializeComponent()`:

::: code-group

```csharp [Avalonia]
DateTime today = DateTime.Today;
calendar.Events = new[]
{
    new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
};
```

```csharp [WinForms]
DateTime today = DateTime.Today;
calendar.CalendarEvents = new[]
{
    new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
};
```

```csharp [WPF]
DateTime today = DateTime.Today;
calendar.Events = new[]
{
    new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
};
```

:::

Run the application. The calendar shows the current month, and today's cell contains "Stand-up" with its start time.

Three things happened here:

- **You gave the calendar a list of events.** The property is called `Events` in Avalonia and WPF and `CalendarEvents`
  in WinForms (a WinForms control already has a member named `Events`). Any list of `EventInput` works; here it is an
  array.
- **The dates are computed from `DateTime.Today`,** so the sample shows something whenever you run it.
  `today.AddHours(9)` is 9:00 today.
- **`End` is exclusive.** The event lasts from 9:00 up to, but not including, 9:30.

::: info Dates are wall-clock times
The calendar shows the year, month, day, hour and minute you pass, exactly as they are. It has no time zones and
converts nothing. Create your dates with `new DateTime(...)` or from `DateTime.Today`. There is one exception: a
`DateTime` with `Kind=Utc`, and a text with `Z` or an offset passed to `EventInput.FromIso`, is converted to the local
time of the PC first.
:::

## More events: a color and an all-day event

Replace the list by three events:

::: code-group

```csharp [Avalonia]
DateTime today = DateTime.Today;
calendar.Events = new[]
{
    // A timed event: today from 9:00 to 9:30
    new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
    // Tomorrow afternoon, in a color of its own
    new EventInput
    {
        Id = "2", Title = "Design review", Color = "#E17055",
        Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
    },
    // An all-day event of two days. End is the day after the last day
    new EventInput
    {
        Id = "3", Title = "Business trip", AllDay = true, Color = "#00B894",
        Start = today.AddDays(2), End = today.AddDays(4),
    },
};
```

```csharp [WinForms]
DateTime today = DateTime.Today;
calendar.CalendarEvents = new[]
{
    // A timed event: today from 9:00 to 9:30
    new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
    // Tomorrow afternoon, in a color of its own
    new EventInput
    {
        Id = "2", Title = "Design review", Color = "#E17055",
        Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
    },
    // An all-day event of two days. End is the day after the last day
    new EventInput
    {
        Id = "3", Title = "Business trip", AllDay = true, Color = "#00B894",
        Start = today.AddDays(2), End = today.AddDays(4),
    },
};
```

```csharp [WPF]
DateTime today = DateTime.Today;
calendar.Events = new[]
{
    // A timed event: today from 9:00 to 9:30
    new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
    // Tomorrow afternoon, in a color of its own
    new EventInput
    {
        Id = "2", Title = "Design review", Color = "#E17055",
        Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
    },
    // An all-day event of two days. End is the day after the last day
    new EventInput
    {
        Id = "3", Title = "Business trip", AllDay = true, Color = "#00B894",
        Start = today.AddDays(2), End = today.AddDays(4),
    },
};
```

:::

![The month view with the three events](/images/en/tutorial-1.png)

- **`Color`** sets the background color of one event, as `"#RRGGBB"` or as a color name such as `"red"`. Events
  without a color use the color of the theme. `TextColor` sets the color of the text.
- **`AllDay = true`** makes an all-day event. Only the dates of `Start` and `End` are used, and `End` is still
  exclusive: the trip starts in two days and `End` is the day *after* its last day, so it covers two days. Without
  `End`, an all-day event lasts one day.
- **Without `AllDay`, an event is a timed event,** even when it starts at midnight.
- **`Id`** identifies an event. You need it later to find, update and remove events, so always set it. Use a text or a
  number that is unique among your events.

In the month view the timed events show their start time in front of the title. The all-day event is drawn as a bar
across its days.

All properties of `EventInput` are described in [Event](../reference/event-object.md).

## The first date and the first view

Without any setting, the calendar shows the month of today. Both can be chosen. Add these lines below the events:

```csharp
calendar.View = BuiltInViews.DayGridMonth;   // the month view (the default)
calendar.GotoDate(today);                    // show the month of today (the default)
```

They set the values the calendar already had, so nothing changes yet. The next step uses them.

- **`View`** is the name of the view. `BuiltInViews` has a constant for each built-in view; `BuiltInViews.DayGridMonth`
  is the text `"dayGridMonth"`.
- **`GotoDate`** moves the calendar to the period that contains the date: the month in a month view, the week in a
  week view.

## Try it

- Show next month in a week view. The calendar opens on the week one month from now, which may be empty. Change the
  lines back afterwards.

  ```csharp
  calendar.View = BuiltInViews.TimeGridWeek;
  calendar.GotoDate(today.AddMonths(1));
  ```

- Remove `AllDay = true` from the trip. It becomes a timed event that starts at midnight. The difference is easy to see
  in the week view of the next step: an all-day event is shown in a row of its own above the hours.
- Give the stand-up `TextColor = "#000000"` and `Color = "#FDCB6E"`.
- Create an event from text. `EventInput.FromIso` reads dates in the form `2027-01-01` or `2027-01-01T09:00:00`. When
  both are dates without a time, the event is an all-day event:

  ```csharp
  EventInput holiday = EventInput.FromIso("2027-01-01", "2027-01-02", "New Year's Day");
  holiday.Id = "holiday";
  ```

## The complete code so far

::: code-group

```csharp [Avalonia]
using System;
using Avalonia.Controls;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.Events = new[]
        {
            // A timed event: today from 9:00 to 9:30
            new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // Tomorrow afternoon, in a color of its own
            new EventInput
            {
                Id = "2", Title = "Design review", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // An all-day event of two days. End is the day after the last day
            new EventInput
            {
                Id = "3", Title = "Business trip", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.View = BuiltInViews.DayGridMonth;   // the month view (the default)
        calendar.GotoDate(today);                    // show the month of today (the default)
    }
}
```

```csharp [WinForms]
using System;
using System.Windows.Forms;
using CalendarUI;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.CalendarEvents = new[]
        {
            // A timed event: today from 9:00 to 9:30
            new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // Tomorrow afternoon, in a color of its own
            new EventInput
            {
                Id = "2", Title = "Design review", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // An all-day event of two days. End is the day after the last day
            new EventInput
            {
                Id = "3", Title = "Business trip", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.View = BuiltInViews.DayGridMonth;   // the month view (the default)
        calendar.GotoDate(today);                    // show the month of today (the default)
    }
}
```

```csharp [WPF]
using System;
using System.Windows;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        calendar.Events = new[]
        {
            // A timed event: today from 9:00 to 9:30
            new EventInput { Id = "1", Title = "Stand-up", Start = today.AddHours(9), End = today.AddHours(9.5) },
            // Tomorrow afternoon, in a color of its own
            new EventInput
            {
                Id = "2", Title = "Design review", Color = "#E17055",
                Start = today.AddDays(1).AddHours(13), End = today.AddDays(1).AddHours(15),
            },
            // An all-day event of two days. End is the day after the last day
            new EventInput
            {
                Id = "3", Title = "Business trip", AllDay = true, Color = "#00B894",
                Start = today.AddDays(2), End = today.AddDays(4),
            },
        };

        calendar.View = BuiltInViews.DayGridMonth;   // the month view (the default)
        calendar.GotoDate(today);                    // show the month of today (the default)
    }
}
```

:::

## What you learned

- An event is an `EventInput` with `Id`, `Title`, `Start` and `End`. `End` is exclusive.
- `AllDay = true` makes an all-day event. Its `End` is the day after the last day.
- `Color` and `TextColor` color one event.
- The list of events goes to `Events` (Avalonia, WPF) or `CalendarEvents` (WinForms).
- `View` chooses the view and `GotoDate` the date.

Next: [2. Views and the toolbar](02-views.md)
