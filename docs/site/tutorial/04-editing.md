# 4. Drag, resize and select

In this step the user edits the schedule with the mouse: dragging an event to another time, changing its length, and
selecting a range to create an event with exactly that length. You also learn how to refuse a change.

You start from the code at the end of [3. React to clicks](03-clicks.md).

## Switch editing on

Two options switch the mouse operations on. Add them above the notification lines:

```csharp
calendar.Editable = true;      // drag events to move and resize them
calendar.Selectable = true;    // drag over empty space to select a range
```

Run the application and try this in the week view:

- Drag "Design review" to another day or another time. While you drag, the event stays pale at its old place and a
  preview shows where it will land.
- Move the pointer to the lower edge of an event until the cursor changes, and drag: the event gets longer or shorter.
- Drag over an empty place: the range is highlighted.
- Press Esc during any of these to cancel.

Times move in steps of one slot (30 minutes). In the month view everything moves by whole days, and a timed event
keeps its time. An event cannot be dragged between the all-day row and the hours.

## Know what changed, and take it back

When the user drops an event, the calendar has already changed it. Then it raises `EventDrop`; after a resize it
raises `EventResize`. Both carry the same data, so one method can handle both. Subscribe at the end of the
constructor:

```csharp
calendar.EventDrop += Calendar_EventChanged;      // after an event was moved
calendar.EventResize += Calendar_EventChanged;    // after an event was resized
```

And add the method:

```csharp
private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // put the event back where it was
        ShowStatus("Events cannot be moved to the past.");
        return;
    }
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}
```

Run the application. Move an event: the title bar shows its new times. Now drag one to yesterday: it jumps back, and
the title bar says why.

- **`e.Event`** is the event after the change, **`e.OldEvent`** the event before it.
- **`e.Revert()`** undoes the change. Call it when your application cannot accept the change: a rule was broken, the
  user answered "No" to a question, or saving failed. You can also call it later, for example after a dialog was
  closed.

The example [Confirm and revert](../examples/confirm-and-revert.md) asks the user before it keeps a change. To refuse
positions already *during* the drag, so that the preview does not even go there, use a constraint:
[Drag constraints](../examples/drag-constraints.md).

## Create an event from a selection

When the user finishes a selection, the calendar raises a notification with the selected range. This is the one
notification whose name differs: `Select` in Avalonia and WPF, `DatesSelected` in WinForms (a WinForms control already
has a method named `Select`).

::: code-group

```csharp [Avalonia]
calendar.Select += Calendar_Select;
```

```csharp [WinForms]
calendar.DatesSelected += Calendar_DatesSelected;
```

```csharp [WPF]
calendar.Select += Calendar_Select;
```

:::

The click of step 3 and the selection now do the same thing with different lengths, so both call one method. Replace
`Calendar_DateClick` by these three methods:

::: code-group

```csharp [Avalonia]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddNewEvent(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddNewEvent(DateTime start, DateTime end, bool allDay)
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "New event",
        Start = start,
        End = end,
        AllDay = allDay,
    });
}
```

```csharp [WinForms]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_DatesSelected(object sender, SelectEventArgs e)
{
    AddNewEvent(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddNewEvent(DateTime start, DateTime end, bool allDay)
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "New event",
        Start = start,
        End = end,
        AllDay = allDay,
    });
}
```

```csharp [WPF]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddNewEvent(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddNewEvent(DateTime start, DateTime end, bool allDay)
{
    calendar.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "New event",
        Start = start,
        End = end,
        AllDay = allDay,
    });
}
```

:::

Run the application. Drag from 10:00 to 12:00 on an empty place: you get a two-hour event. In the month view, drag
across three days: you get an all-day event of three days. A plain click still creates a one-hour event, because a
click without a movement is a `DateClick`, not a selection.

- **`e.Start` and `e.End`** are the selected range. `e.End` is exclusive, exactly as `EventInput.End`, so the two
  values can be passed on unchanged.
- **`e.AllDay`** is `true` when whole days were selected.
- **`calendar.Engine.Unselect()`** removes the highlight. Without it, the selected range stays highlighted until the
  user clicks somewhere else.

The list views cannot be selected in.

## Try it

- Make one event fixed. `Editable` on an `EventInput` overrides the option for that event. Add `Editable = false` to
  the stand-up:

  ```csharp
  new EventInput
  {
      Id = "1", Title = "Stand-up", Editable = false,   // this event cannot be moved or resized
      Start = today.AddHours(9), End = today.AddHours(9.5),
  },
  ```

- Try two more options. `SnapDuration` is not a property of the control, so it is set through `calendar.Engine`:

  ```csharp
  calendar.EventResizableFromStart = true;   // resize from the start of an event too

  // Move and resize in steps of 15 minutes
  calendar.Engine.SetOption(CalendarOptionKeys.SnapDuration, CalendarDuration.FromTimeSpan(TimeSpan.FromMinutes(15)));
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

        calendar.Editable = true;      // drag events to move and resize them
        calendar.Selectable = true;    // drag over empty space to select a range

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
        calendar.EventDrop += Calendar_EventChanged;
        calendar.EventResize += Calendar_EventChanged;
        calendar.Select += Calendar_Select;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddNewEvent(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddNewEvent(DateTime start, DateTime end, bool allDay)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "New event",
            Start = start,
            End = end,
            AllDay = allDay,
        });
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Events cannot be moved to the past.");
            return;
        }
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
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

        calendar.Editable = true;      // drag events to move and resize them
        calendar.Selectable = true;    // drag over empty space to select a range

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
        calendar.EventDrop += Calendar_EventChanged;
        calendar.EventResize += Calendar_EventChanged;
        calendar.DatesSelected += Calendar_DatesSelected;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_DatesSelected(object sender, SelectEventArgs e)
    {
        AddNewEvent(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddNewEvent(DateTime start, DateTime end, bool allDay)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "New event",
            Start = start,
            End = end,
            AllDay = allDay,
        });
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Events cannot be moved to the past.");
            return;
        }
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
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

        calendar.Editable = true;      // drag events to move and resize them
        calendar.Selectable = true;    // drag over empty space to select a range

        calendar.EventClick += Calendar_EventClick;
        calendar.DateClick += Calendar_DateClick;
        calendar.EventDrop += Calendar_EventChanged;
        calendar.EventResize += Calendar_EventChanged;
        calendar.Select += Calendar_Select;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddNewEvent(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddNewEvent(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddNewEvent(DateTime start, DateTime end, bool allDay)
    {
        calendar.AddEvent(new EventInput
        {
            Id = Guid.NewGuid().ToString(),
            Title = "New event",
            Start = start,
            End = end,
            AllDay = allDay,
        });
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Events cannot be moved to the past.");
            return;
        }
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void ShowStatus(string text)
    {
        Title = text;   // the title bar of the window
    }
}
```

:::

## What you learned

- `Editable` switches dragging and resizing on, `Selectable` the selection of ranges.
- `EventDrop` and `EventResize` are raised after the calendar changed the event. `e.Event` is the new state,
  `e.OldEvent` the old one, and `e.Revert()` takes the change back.
- The selection is reported by `Select` (Avalonia, WPF) or `DatesSelected` (WinForms), with an exclusive `End`.
- A click without a movement stays a click.

All options of this step are described in [Interaction](../options/interaction.md). More examples:
[Drag and resize](../examples/drag-and-resize.md), [Select to create](../examples/select-to-create.md).

Next: [5. Keep your data in sync](05-data.md)
