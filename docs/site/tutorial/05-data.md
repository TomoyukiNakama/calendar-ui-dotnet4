# 5. Keep your data in sync

Until now the events existed only inside the calendar. A real application has its own data: rows of a database,
objects of its own classes. In this step you put an `Appointment` class behind the calendar and make sure that the
two never disagree. The application looks the same afterwards, but it is built the way a real one is.

You start from the code at the end of [4. Drag, resize and select](04-editing.md).

## The problem

The calendar keeps its own copy of the events. It builds that copy from the list you assign, and from then on three
things are true:

1. **`AddEvent`, `UpdateEvent` and `RemoveEventById` change the copy,** not your list.
2. **Dragging and resizing change the copy,** not your list and not your `EventInput` objects.
3. **When the list is assigned again, the calendar builds its copy again from the list.** Everything that was changed
   only in the copy is gone: added events disappear and dragged events jump back.

You can see it in the application of step 4: all the events the user creates, and all the moves, are lost the moment
your code assigns a new list to `Events` / `CalendarEvents`.

So one side has to be the owner of the data, and every change has to reach it. There are two safe patterns:

| Pattern | How it works | Good for |
|---|---|---|
| **Your list is the owner** | You pass an `ObservableCollection<EventInput>` and make *every* change in that collection. Changes the user makes with the mouse are written back into it | Data that is loaded once and kept in memory. This step |
| **Your store is the owner, the calendar asks for data** | The calendar loads the events of the visible range from your store. Changes are saved to the store | Databases and web services. [Step 6](06-loading.md) |

What does not work is mixing: passing a collection *and* calling `AddEvent`.

## Your own class

Add a new file `Schedule.cs` to the project. It contains the data class and a class that keeps the data and the
events of the calendar together. It does not depend on the UI, so it is the same for Avalonia, WinForms and WPF.

```csharp
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using CalendarUI;

// One row of your data. In a real application it comes from a database.
public class Appointment
{
    public int Id { get; set; }
    public string Subject { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }       // exclusive, as in the calendar
    public bool AllDay { get; set; }
    public string Location { get; set; }
}

// Your data, and the events the calendar shows for it.
public class Schedule
{
    private readonly List<Appointment> appointments = new List<Appointment>();
    private int nextId = 1;

    // What the calendar shows: Events[i] is always made from appointments[i]
    public ObservableCollection<EventInput> Events { get; } = new ObservableCollection<EventInput>();

    public Appointment Add(string subject, DateTime start, DateTime end, bool allDay, string location)
    {
        var appointment = new Appointment
        {
            Id = nextId++, Subject = subject, Start = start, End = end, AllDay = allDay, Location = location,
        };
        appointments.Add(appointment);
        Events.Add(ToEventInput(appointment));
        return appointment;
    }

    // Find the appointment of an event of the calendar by its Id
    public Appointment Find(string eventId)
    {
        int id = int.Parse(eventId, CultureInfo.InvariantCulture);
        return appointments.Find(a => a.Id == id);
    }

    // After a drag or a resize: write the new times back
    public void Reschedule(CalendarEvent changed)
    {
        Appointment appointment = Find(changed.Id);
        appointment.Start = changed.Start;
        appointment.End = changed.End;
        Refresh(appointment);
    }

    public void Rename(Appointment appointment, string subject)
    {
        appointment.Subject = subject;
        Refresh(appointment);
    }

    public void Remove(Appointment appointment)
    {
        int index = appointments.IndexOf(appointment);
        appointments.RemoveAt(index);
        Events.RemoveAt(index);
    }

    // Replace the EventInput of a changed appointment by a new one
    private void Refresh(Appointment appointment)
    {
        Events[appointments.IndexOf(appointment)] = ToEventInput(appointment);
    }

    public static EventInput ToEventInput(Appointment appointment)
    {
        return new EventInput
        {
            Id = appointment.Id,
            Title = appointment.Subject,
            Start = appointment.Start,
            End = appointment.End,
            AllDay = appointment.AllDay,
            Color = appointment.AllDay ? "#00B894" : null,   // all-day appointments are green
            ExtendedProps = new Dictionary<string, object> { ["location"] = appointment.Location },
        };
    }
}
```

Read it from the bottom:

- **`ToEventInput` is the one place where an appointment becomes an event.** It decides what the calendar shows: the
  subject becomes the title, and all-day appointments are green.
- **`Id` connects the two.** The event gets the `Id` of the appointment. When the calendar reports something about an
  event, `Find` takes `CalendarEvent.Id` (always a text) and finds the appointment.
- **`ExtendedProps` carries data of your own.** The calendar does not look at it. It copies it to the `CalendarEvent`,
  where you can read it in a notification. Here it carries the location.
- **`Events` is an `ObservableCollection<EventInput>`.** The calendar follows such a collection: when an item is
  added, removed or replaced, the display changes.
- **Every method changes the appointment and the collection together.** `Add` adds to both and `Remove` removes from
  both. `Rename` and `Reschedule` change the appointment and then *replace* its `EventInput` by a new one.

::: warning Replace, do not modify
The calendar notices that an item of the collection was replaced. It does not notice that a property of an
`EventInput` was changed: `Events[0].Title = "..."` changes nothing on screen. Always put a new `EventInput` into the
collection, as `Refresh` does.
:::

## Connect the window

Now the window uses the schedule instead of talking to the calendar directly. First, add a field to the class:

```csharp
private readonly Schedule schedule = new Schedule();
```

In the constructor, replace the array of events by appointments, and give the calendar the collection:

::: code-group

```csharp [Avalonia]
DateTime today = DateTime.Today;
schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A");
schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B");
schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka");
calendar.Events = schedule.Events;
```

```csharp [WinForms]
DateTime today = DateTime.Today;
schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A");
schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B");
schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka");
calendar.CalendarEvents = schedule.Events;
```

```csharp [WPF]
DateTime today = DateTime.Today;
schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A");
schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B");
schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka");
calendar.Events = schedule.Events;
```

:::

Then replace the methods `Calendar_EventClick`, `Calendar_DateClick`, the selection method and
`Calendar_EventChanged` by these. Delete `AddNewEvent`; it is no longer needed.

::: code-group

```csharp [Avalonia]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    object location;
    e.Event.ExtendedProps.TryGetValue("location", out location);
    ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    schedule.Add("New appointment", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    schedule.Add("New appointment", e.Start, e.End, e.AllDay, "");
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // put the event back where it was
        ShowStatus("Appointments cannot be moved to the past.");
        return;
    }
    schedule.Reschedule(e.Event);   // write the new times back to your data
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}
```

```csharp [WinForms]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    object location;
    e.Event.ExtendedProps.TryGetValue("location", out location);
    ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    schedule.Add("New appointment", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
}

private void Calendar_DatesSelected(object sender, SelectEventArgs e)
{
    schedule.Add("New appointment", e.Start, e.End, e.AllDay, "");
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // put the event back where it was
        ShowStatus("Appointments cannot be moved to the past.");
        return;
    }
    schedule.Reschedule(e.Event);   // write the new times back to your data
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}
```

```csharp [WPF]
private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
{
    object location;
    e.Event.ExtendedProps.TryGetValue("location", out location);
    ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}

private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    schedule.Add("New appointment", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    schedule.Add("New appointment", e.Start, e.End, e.AllDay, "");
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // put the event back where it was
        ShowStatus("Appointments cannot be moved to the past.");
        return;
    }
    schedule.Reschedule(e.Event);   // write the new times back to your data
    ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
}
```

:::

Run the application. It behaves as before, with two differences you cannot see: every appointment the user creates is
in your list, and every move is written back.

What changed in the methods:

- **Creating** no longer calls `calendar.AddEvent`. It calls `schedule.Add`, which adds to the collection, and the
  calendar shows the new item by itself.
- **Clicking** reads the location from `e.Event.ExtendedProps`. To get the whole appointment, call
  `schedule.Find(e.Event.Id)`.
- **Moving and resizing** end in `schedule.Reschedule(e.Event)`. This line is easy to forget, and the result of
  forgetting it is confusing: the event stays where the user dropped it, until the collection changes for any other
  reason. Then the calendar rebuilds all events from the collection and the event jumps back to its old time.
- **`e.Revert()` comes first.** When a change is refused, nothing is written back.

## Change and remove from code

When your application changes an appointment — the user edits it in a dialog, or deletes it — call the methods of
`Schedule`. Never change the calendar directly while a collection is assigned.

For comparison, this is how the same operations look when the *calendar* is the owner and no collection is used.
`UpdateEvent` replaces the whole event, so you take the current one with `ToInput()`, change what you need and pass it
back:

```csharp
// Add: the calendar returns the event it made
CalendarEvent added = calendar.AddEvent(new EventInput
{
    Id = "42", Title = "Interview",
    Start = DateTime.Today.AddHours(15), End = DateTime.Today.AddHours(16),
});

// Update: take the current event, change what you need, and pass it back
CalendarEvent current = calendar.GetEventById("42");
if (current != null)
{
    EventInput input = current.ToInput();
    input.Title = "Interview (extended)";
    input.End = current.End.AddMinutes(30);
    calendar.UpdateEvent(input);
}

// Remove
calendar.RemoveEventById("42");
```

This is fine for small tools in which the calendar holds all the data and you read it back with `GetEvents()`. Do
not combine it with a collection.

## Try it

- Delete with a click. Change `Calendar_EventClick`, try it, and change it back:

  ```csharp
  private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
  {
      Appointment appointment = schedule.Find(e.Event.Id);
      schedule.Remove(appointment);
      ShowStatus("Removed: " + appointment.Subject);
  }
  ```

- See the pitfall with your own eyes. Comment out the line `schedule.Reschedule(e.Event);`. Move "Design review" to
  another day, then click an empty place to create an appointment: "Design review" jumps back. Restore the line.

## The complete code so far

`Schedule.cs` is the file shown above. The window:

::: code-group

```csharp [Avalonia]
using System;
using Avalonia.Controls;
using CalendarUI;

public partial class MainWindow : Window
{
    private readonly Schedule schedule = new Schedule();

    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A");
        schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B");
        schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka");
        calendar.Events = schedule.Events;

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
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        schedule.Add("New appointment", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        schedule.Add("New appointment", e.Start, e.End, e.AllDay, "");
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // write the new times back to your data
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
    private readonly Schedule schedule = new Schedule();

    public MainForm()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A");
        schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B");
        schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka");
        calendar.CalendarEvents = schedule.Events;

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
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        schedule.Add("New appointment", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
    }

    private void Calendar_DatesSelected(object sender, SelectEventArgs e)
    {
        schedule.Add("New appointment", e.Start, e.End, e.AllDay, "");
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // write the new times back to your data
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
    private readonly Schedule schedule = new Schedule();

    public MainWindow()
    {
        InitializeComponent();

        DateTime today = DateTime.Today;
        schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A");
        schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B");
        schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka");
        calendar.Events = schedule.Events;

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
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        schedule.Add("New appointment", e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, "");
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        schedule.Add("New appointment", e.Start, e.End, e.AllDay, "");
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // write the new times back to your data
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

- The calendar works on a copy of your events. The copy is rebuilt whenever your list is assigned again or your
  `ObservableCollection` changes.
- Choose one owner of the data. With an `ObservableCollection<EventInput>`, make every change in the collection and
  do not call `AddEvent`, `UpdateEvent` or `RemoveEventById`.
- Replace items of the collection; changing a property of an `EventInput` has no effect.
- Write the result of `EventDrop` and `EventResize` back to your data, using `Id` to find the object.
- `ExtendedProps` carries your own data along with an event.

Reference: [Event](../reference/event-object.md), [Events](../options/events.md),
[Methods](../reference/methods.md).

Next: [6. Load events on demand](06-loading.md)
