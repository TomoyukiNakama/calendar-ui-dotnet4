# 2. Views and the toolbar

A *view* is a way to show the events: a month as a table, a week with a time axis, a list, and so on. In this step you
switch to the week view, let the user switch views with toolbar buttons, and adjust the week view with a few options.

You start from the code at the end of [1. Show events](01-events.md).

## Switch the view

Change the `View` line of step 1:

```csharp
calendar.View = BuiltInViews.TimeGridWeek;   // the same as "timeGridWeek"
```

Run the application. The week of today is shown with one column per day and the hours running down. "Stand-up" sits
at 9:00 and is half an hour high. "Business trip" is in the all-day row above the hours.

The built-in views:

| Views | What they show |
|---|---|
| `dayGridMonth`, `dayGridWeek`, `dayGridDay` | Day cells with the events stacked inside. `dayGridMonth` is the default view |
| `timeGridWeek`, `timeGridDay` | One column per day with a time axis, and a row for all-day events above |
| `listDay`, `listWeek`, `listMonth`, `listYear` | The events of the period as a list under day headings |
| `timelineDay`, `timelineWeek`, `timelineMonth`, `timelineYear` | Time runs from left to right (since v1.4) |
| `resourceTimeGridDay`, `resourceTimeGridWeek` | A time grid with one column per resource (since v1.4). See [7. Resources](07-resources.md) |
| `resourceTimelineDay`, `resourceTimelineWeek`, `resourceTimelineMonth`, `resourceTimelineYear` | A timeline with one row per resource (since v1.4) |

The names are case-sensitive. An unknown name throws an `InvalidOperationException`. Each view has an example page,
for instance [Week view](../examples/week-view.md) and [List view](../examples/list-view.md).

## Let the user switch: the toolbar

The bar above the calendar is the toolbar. Until now it showed the title on the left and the buttons "Today", "‹" and
"›" on the right. (The built-in texts are English unless the culture of the application is Japanese;
[step 8](08-appearance.md) explains this.) `HeaderToolbar` decides what it contains. Add this line above the `View` line:

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
```

The three texts are the left, the middle and the right part of the toolbar. Each part is a list of names:

| Name | What it is |
|---|---|
| `title` | The period on display, for example "December 2026". A text, not a button |
| `prev`, `next` | Buttons that move to the previous and the next period |
| `today` | A button that moves back to today. It is disabled while today is visible |
| A view name, such as `timeGridWeek` | A button that switches to that view. The button of the current view looks pressed |

Names separated by a **comma** form a group of joined buttons. Names separated by a **space** stand apart. So
`"prev,next today"` is a group of two buttons and a separate "Today" button.

Run the application and press "Month", "Week" and "Day". The date stays where it is when the view changes: from a week
you get to the month that contains that week.

The text of a view button is the name of the period the view shows: "Month", "Week", "Day". Two week views next to each
other, such as `timeGridWeek` and `listWeek`, would both be labelled "Week". [Step 8](08-appearance.md) shows how to
change the texts.

## Move from code

The buttons call methods that you can call yourself, for example from your own buttons or a menu. They are the same in
the three UIs:

```csharp
calendar.Next();                                  // the next period (the next week in a week view)
calendar.Prev();                                  // the previous period
calendar.GotoToday();                             // back to today
calendar.GotoDate(new DateTime(2027, 4, 1));      // the period that contains this date
```

You do not need them in this application; the toolbar does the work.

## Adjust the week view

Options change how a view looks and behaves. The most common ones are properties of the control. Add these lines below
the `GotoDate` line:

```csharp
calendar.FirstDay = DayOfWeek.Monday;             // weeks start on Monday
calendar.SlotMinTime = TimeSpan.FromHours(7);     // the time grid starts at 7:00 ...
calendar.SlotMaxTime = TimeSpan.FromHours(20);    // ... and ends at 20:00
calendar.NowIndicator = true;                     // a line at the current time
```

![The week view with the toolbar](/images/en/tutorial-2.png)

- **`FirstDay`** is the first day of the week (the default is Sunday). It changes the order of the columns in the month
  view too.
- **`SlotMinTime` and `SlotMaxTime`** limit the hours of the time grid (the default is 0:00 to 24:00). They are
  `TimeSpan` values measured from midnight.
- **`NowIndicator`** draws a line at the current time in the column of today.

Not every option is a property of the control. The others are set through `calendar.Engine`, which is the same object
in the three UIs:

```csharp
// Hide Saturday and Sunday
calendar.Engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

The pages under [Setting options](../options/index.md) describe both ways and list every option with its type and
default value. Do not add the `HiddenDays` line to the application; the tutorial keeps the weekend.

## Try it

- Add the list view to the toolbar: change the right part to `"dayGridMonth,timeGridWeek,timeGridDay listWeek"`.
  You get a fourth button, labelled "Week" like the second one. Remove it again afterwards.
- Hide the toolbar with `calendar.HeaderToolbar = HeaderToolbar.None;`.
- Try two more options:

  ```csharp
  calendar.SlotDuration = TimeSpan.FromMinutes(15);   // rows of 15 minutes instead of 30
  calendar.WeekNumbers = true;                        // week numbers in the month view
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

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
        calendar.View = BuiltInViews.TimeGridWeek;
        calendar.GotoDate(today);
        calendar.FirstDay = DayOfWeek.Monday;             // weeks start on Monday
        calendar.SlotMinTime = TimeSpan.FromHours(7);     // the time grid starts at 7:00 ...
        calendar.SlotMaxTime = TimeSpan.FromHours(20);    // ... and ends at 20:00
        calendar.NowIndicator = true;                     // a line at the current time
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

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
        calendar.View = BuiltInViews.TimeGridWeek;
        calendar.GotoDate(today);
        calendar.FirstDay = DayOfWeek.Monday;             // weeks start on Monday
        calendar.SlotMinTime = TimeSpan.FromHours(7);     // the time grid starts at 7:00 ...
        calendar.SlotMaxTime = TimeSpan.FromHours(20);    // ... and ends at 20:00
        calendar.NowIndicator = true;                     // a line at the current time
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

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
        calendar.View = BuiltInViews.TimeGridWeek;
        calendar.GotoDate(today);
        calendar.FirstDay = DayOfWeek.Monday;             // weeks start on Monday
        calendar.SlotMinTime = TimeSpan.FromHours(7);     // the time grid starts at 7:00 ...
        calendar.SlotMaxTime = TimeSpan.FromHours(20);    // ... and ends at 20:00
        calendar.NowIndicator = true;                     // a line at the current time
    }
}
```

:::

## What you learned

- `View` switches the view; `BuiltInViews` has the names.
- `HeaderToolbar` has a left, a middle and a right part with `title`, `prev`, `next`, `today` and view names.
  A comma joins buttons, a space separates them.
- `Next()`, `Prev()`, `GotoToday()` and `GotoDate()` move the calendar from code.
- Common options are properties of the control; every option can be set through `calendar.Engine`.

Next: [3. React to clicks](03-clicks.md)
