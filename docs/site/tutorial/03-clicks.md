# 3. React to clicks

In this step the application starts to answer the user. A click on an event shows its details, and a click on an empty
place creates a new event there.

You start from the code at the end of [2. Views and the toolbar](02-views.md).

## Notifications

The calendar tells you what the user did by raising .NET events, such as `EventClick`. Because "event" already means an
item on the calendar, this documentation calls them **notifications**. You subscribe with `+=`, as for any .NET event.
The notifications of this step have the same names in the three UIs.

## Show the clicked event

Subscribe to `EventClick` at the end of the constructor:

```csharp
calendar.EventClick += Calendar_EventClick;
```

Then add two methods to the class. `ShowStatus` writes a text into the title bar of the window, which is enough for a
tutorial; your application would use a status bar or a dialog.

::: code-group

```csharp [Avalonia]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void ShowStatus(string text)
{
    Title = text;   // the title bar of the window
}
```

```csharp [WinForms]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void ShowStatus(string text)
{
    Text = text;   // the title bar of the window
}
```

```csharp [WPF]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void ShowStatus(string text)
{
    Title = text;   // the title bar of the window
}
```

:::

Run the application and click "Design review". The title bar shows its title, start and end.

`e.Event` is the clicked event as a `CalendarEvent`. That is what the calendar made from your `EventInput`:

| | `EventInput` (what you pass) | `CalendarEvent` (what you receive) |
|---|---|---|
| `Id` | A text or a number; may be left out | Always a text. A number became its text (`1` is `"1"`) |
| `Start`, `End` | `DateTime?` | `DateTime`. `End` is always set, also when you left it out |
| `AllDay` | `bool?` | `bool` |
| Changing it | You can set every property | Read-only for you; change events through the calendar |

For an all-day event, `End` is midnight of the day after the last day. Click "Business trip" to see it.

`e.View` describes the view on display: `e.View.Type` is its name, `e.View.Title` the text of the toolbar title.

## Create an event on the clicked date

A click on an empty place raises `DateClick`. Subscribe to it below the `EventClick` line:

```csharp
calendar.DateClick += Calendar_DateClick;
```

And add the method:

```csharp
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "New event",
        Start = e.Date,
        End = e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1),   // one day, or one hour
        AllDay = e.AllDay,
    });
}
```

Run the application. Click on an empty place in the week view: a one-hour event appears there. Switch to the month view
and click a day: you get an all-day event.

- **`e.Date`** is the clicked date. In a time grid it is the start of the clicked slot (slots are 30 minutes long
  unless you change `SlotDuration`). In a day cell or the all-day row it is midnight of that day.
- **`e.AllDay`** tells the two cases apart: `true` for a day cell or the all-day row, `false` for a time slot.
- **`calendar.AddEvent`** adds one event to the calendar and returns it as a `CalendarEvent`. It exists in the three
  UIs, together with `UpdateEvent`, `RemoveEventById`, `GetEventById` and `GetEvents`
  ([Methods](../reference/methods.md)).
- **The `Id` is a new GUID,** so every event has an `Id` of its own.

The list views have no dates to click: `DateClick` is not raised there.

::: warning The new events live only in the calendar
`AddEvent` changes what the calendar shows. It does not change the array you assigned in step 1, and nothing is saved.
That is fine for now. [Step 5](05-data.md) connects the calendar to your own data.
:::

## Try it

- Remove an event with a click instead of showing it. Change `Calendar_EventClick`, try it, and change it back:

  ```csharp
  private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
  {
      calendar.RemoveEventById(e.Event.Id);
      ShowStatus("Removed: " + e.Event.Title);
  }
  ```

- Show the view in the status: add `" (" + e.View.Type + ")"` to the text in `Calendar_EventClick`.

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

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "New event",
            Start = e.Date,
            End = e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1),   // one day, or one hour
            AllDay = e.AllDay,
        });
    }

    private void ShowStatus(string text)
    {
        Title = text;   // the title bar of the window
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

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "New event",
            Start = e.Date,
            End = e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1),   // one day, or one hour
            AllDay = e.AllDay,
        });
    }

    private void ShowStatus(string text)
    {
        Text = text;   // the title bar of the window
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

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "New event",
            Start = e.Date,
            End = e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1),   // one day, or one hour
            AllDay = e.AllDay,
        });
    }

    private void ShowStatus(string text)
    {
        Title = text;   // the title bar of the window
    }
}
```

:::

## What you learned

- The calendar reports what the user does through notifications. `EventClick` carries the clicked event, `DateClick` the
  clicked date and whether it was a whole day.
- You pass `EventInput` and receive `CalendarEvent`: the same event with an `Id` as text and an `End` that is always
  set.
- `AddEvent` and `RemoveEventById` change the events of the calendar, not your list.

All notifications are listed in [Notifications](../reference/notifications.md). More about clicks:
[Click events](../examples/click-events.md).

Next: [4. Drag, resize and select](04-editing.md)
