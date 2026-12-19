# 6. Load events on demand

In step 5 the application gave the calendar every appointment it had. That stops working when the data is large or
lives in a database: you do not want to load ten years of appointments to show one week. In this step the calendar
asks for the appointments of the period it shows, and asks again when the user moves to another period.

You start from the code at the end of [5. Keep your data in sync](05-data.md).

## Event sources

An **event source** is a function that receives a period and returns the events of that period. The calendar calls it
when it is first shown and whenever it needs a period it has not loaded yet.

This changes who owns the data. The second pattern of step 5 applies now:

- Your store is the owner. The calendar shows what the store returned.
- A change by the user (drag, resize, create) is **saved to the store** in the notification.
- When events are loaded again, the events of the calendar are replaced by what the store returns. A change that was
  not saved is lost at that moment.

::: warning With an event source, the list of events is not used
As soon as one event source is set, the calendar ignores `Events` / `CalendarEvents`. Use one or the other.
:::

## Let the schedule answer queries

Change `Schedule.cs`. The collection `Events` goes away, together with `Refresh`, `Rename` and `Remove`, which only
existed to maintain it. A method that returns the appointments of a period is new:

```csharp
public async Task<IEnumerable<EventInput>> LoadAsync(DateTime start, DateTime end, CancellationToken cancellationToken)
{
    await Task.Delay(500, cancellationToken);   // pretend that the database takes a while

    var result = new List<EventInput>();
    foreach (Appointment appointment in appointments)
    {
        if (appointment.Start < end && appointment.End > start)
        {
            result.Add(ToEventInput(appointment));
        }
    }
    return result;
}
```

- **`start` is inclusive and `end` is exclusive,** as everywhere in the calendar. An appointment belongs to the period
  when it overlaps it.
- **The method is asynchronous.** A real implementation would `await` a database query here; `Task.Delay` stands in
  for it, so that you can see the loading happen.
- **The `CancellationToken` is cancelled** when the user moves on before the answer has arrived. The calendar throws
  the late answer away.

`Add` and `Reschedule` become shorter, because there is no collection to maintain. The complete file is at the end of
this page.

## Connect the calendar to the source

Event sources are an option that is not a property of the control, so you set it through `calendar.Engine`. In the
constructor, remove the line that assigns `schedule.Events` and add:

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[]
{
    new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
});
```

`DelegateEventSource` makes an event source from a function. `info.Start` and `info.End` are the period the calendar
needs: the visible range, which in a month view includes the days of the neighbouring months that are visible.

To have something to load, give the schedule a few months of data. Add a loop below the three `schedule.Add` lines,
so that the constructor begins like this:

```csharp
DateTime today = DateTime.Today;
schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A");
schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B");
schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka");
for (int week = -8; week <= 8; week++)
{
    DateTime day = today.AddDays(7 * week);
    schedule.Add("Weekly sync", day.AddHours(16), day.AddHours(17), false, "Room A");
}
```

## Show that loading is going on

The calendar raises `Loading` when it starts to load and again when everything has arrived. This notification is on
`calendar.Engine`, not on the control. Subscribe at the end of the constructor:

```csharp
calendar.Engine.Loading += Engine_Loading;
```

```csharp
private void Engine_Loading(object sender, LoadingEventArgs e)
{
    ShowStatus(e.IsLoading ? "Loading..." : calendar.GetEvents().Count + " appointments loaded");
}
```

Run the application. For half a second the title bar says "Loading..." and the calendar is empty; then the events
appear and the title bar shows how many were loaded. Press "›": the next week is loaded.

![The week view after the appointments were loaded](/images/en/tutorial-6.png)

If the function throws an exception, the calendar raises `Engine.EventSourceFailed`. You could report it like this:

```csharp
calendar.Engine.EventSourceFailed += (sender, e) => ShowStatus("Loading failed: " + e.Exception.Message);
```

## Save what the user creates

`Calendar_EventChanged` already calls `schedule.Reschedule`, which now simply saves the new times. Creating needs
one more line. The store saves the appointment, but the calendar will not ask the store again until the user moves to
a period it has not loaded. So the new appointment is also handed to the calendar directly:

::: code-group

```csharp [Avalonia]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddAppointment(DateTime start, DateTime end, bool allDay)
{
    Appointment appointment = schedule.Add("New appointment", start, end, allDay, "");   // save it ...
    calendar.AddEvent(Schedule.ToEventInput(appointment));                            // ... and show it
}
```

```csharp [WinForms]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_DatesSelected(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddAppointment(DateTime start, DateTime end, bool allDay)
{
    Appointment appointment = schedule.Add("New appointment", start, end, allDay, "");   // save it ...
    calendar.AddEvent(Schedule.ToEventInput(appointment));                            // ... and show it
}
```

```csharp [WPF]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddAppointment(DateTime start, DateTime end, bool allDay)
{
    Appointment appointment = schedule.Add("New appointment", start, end, allDay, "");   // save it ...
    calendar.AddEvent(Schedule.ToEventInput(appointment));                            // ... and show it
}
```

:::

This is the one case in which `AddEvent` is correct together with your own data: the appointment is saved first, so
the next load returns it as well.

To change or delete an appointment the same way, save the change to the store and then call `calendar.UpdateEvent` or
`calendar.RemoveEventById`.

## Load again

When the data may have changed outside the calendar — another user edited it, or your code changed many rows — ask
the calendar to load the visible period again:

```csharp
private async Task ReloadAsync()
{
    await calendar.Engine.RefetchEventsAsync();
}
```

The application gets a toolbar button for it. `CustomButtons` defines a button under a name, and that name is then
used in `HeaderToolbar` like the built-in names:

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.CustomButtons, new Dictionary<string, CustomButton>
{
    ["reload"] = new CustomButton("Reload", () => calendar.Engine.RefetchEventsAsync()),
});
calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title", "dayGridMonth,timeGridWeek,timeGridDay");
```

The window file needs `using System.Collections.Generic;` for the `Dictionary`.

In the complete code below, the event source and the button are set together in one `SetOptions` call. `SetOptions`
sets several options at once.

## When the calendar loads: LazyFetching

Run the application and watch the title bar:

1. The week view opens: the week is loaded.
2. Press "Month": the month is loaded, because it is larger than the week.
3. Press "Week" again: **nothing is loaded.** The week lies inside the month that was already loaded.
4. Press "›" a few times: a new load happens only when you leave the loaded month.

This is the option `LazyFetching`, which is `true` by default: the calendar loads only when the visible range is not
inside the range it loaded last. Set it to `false` to load on every change of the visible range:

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.LazyFetching, false);
```

## Know what is visible: DatesSet

The control raises `DatesSet` whenever the visible range changes, with or without event sources. Use it for anything
that depends on the period: a title of your own, a summary next to the calendar, a small month picker. Subscribe at
the end of the constructor and add the method:

```csharp
calendar.DatesSet += Calendar_DatesSet;
```

```csharp
private void Calendar_DatesSet(object sender, DatesSetEventArgs e)
{
    // e.End is exclusive: the last visible day is the day before
    ShowStatus("Showing " + e.Start.ToString("d") + " - " + e.End.AddDays(-1).ToString("d"));
}
```

Now the title bar shows the range when you move without loading, and the number of loaded appointments when a load
has finished.

- **`e.Start` and `e.End`** are the visible range; `e.End` is exclusive. In a month view they include the visible days
  of the neighbouring months. `e.View.CurrentStart` and `e.View.CurrentEnd` are the month itself.
- **`DatesSet` is not raised when the range stays the same,** for example when you switch between two week views.
- **The first `DatesSet`** is raised when the control appears on screen. Subscribe in the constructor, as here.

With an event source you do not need `DatesSet` to load data; the source is called for you.

## Try it

- Set `LazyFetching` to `false` and repeat the four steps above: every change of the view loads.
- Press "Reload" in the toolbar: the same period is loaded again.
- Make the delay 3 seconds and press "›" three times quickly. Only the last period is shown; the earlier loads were
  cancelled.

## The complete code so far

`Schedule.cs`:

```csharp
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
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

// Your data. The calendar asks it for the appointments of the range it shows.
public class Schedule
{
    private readonly List<Appointment> appointments = new List<Appointment>();
    private int nextId = 1;

    // The appointments between start (inclusive) and end (exclusive), as events
    public async Task<IEnumerable<EventInput>> LoadAsync(DateTime start, DateTime end, CancellationToken cancellationToken)
    {
        await Task.Delay(500, cancellationToken);   // pretend that the database takes a while

        var result = new List<EventInput>();
        foreach (Appointment appointment in appointments)
        {
            if (appointment.Start < end && appointment.End > start)
            {
                result.Add(ToEventInput(appointment));
            }
        }
        return result;
    }

    public Appointment Add(string subject, DateTime start, DateTime end, bool allDay, string location)
    {
        var appointment = new Appointment
        {
            Id = nextId++, Subject = subject, Start = start, End = end, AllDay = allDay, Location = location,
        };
        appointments.Add(appointment);
        return appointment;
    }

    // Find the appointment of an event of the calendar by its Id
    public Appointment Find(string eventId)
    {
        int id = int.Parse(eventId, CultureInfo.InvariantCulture);
        return appointments.Find(a => a.Id == id);
    }

    // After a drag or a resize: save the new times
    public void Reschedule(CalendarEvent changed)
    {
        Appointment appointment = Find(changed.Id);
        appointment.Start = changed.Start;
        appointment.End = changed.End;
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

The window:

::: code-group

```csharp [Avalonia]
using System;
using System.Collections.Generic;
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
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("Weekly sync", day.AddHours(16), day.AddHours(17), false, "Room A");
        }

        calendar.Engine.SetOptions(o =>
        {
            // The calendar calls this whenever it needs the events of a range
            o.EventSources = new IEventSource[]
            {
                new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
            };
            // A toolbar button that loads the visible range again
            o.CustomButtons = new Dictionary<string, CustomButton>
            {
                ["reload"] = new CustomButton("Reload", () => calendar.Engine.RefetchEventsAsync()),
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title", "dayGridMonth,timeGridWeek,timeGridDay");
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
        calendar.DatesSet += Calendar_DatesSet;
        calendar.Engine.Loading += Engine_Loading;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay)
    {
        Appointment appointment = schedule.Add("New appointment", start, end, allDay, "");   // save it ...
        calendar.AddEvent(Schedule.ToEventInput(appointment));                            // ... and show it
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // save the new times
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DatesSet(object sender, DatesSetEventArgs e)
    {
        // e.End is exclusive: the last visible day is the day before
        ShowStatus("Showing " + e.Start.ToString("d") + " - " + e.End.AddDays(-1).ToString("d"));
    }

    private void Engine_Loading(object sender, LoadingEventArgs e)
    {
        ShowStatus(e.IsLoading ? "Loading..." : calendar.GetEvents().Count + " appointments loaded");
    }

    private void ShowStatus(string text)
    {
        Title = text;   // the title bar of the window
    }
}
```

```csharp [WinForms]
using System;
using System.Collections.Generic;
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
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("Weekly sync", day.AddHours(16), day.AddHours(17), false, "Room A");
        }

        calendar.Engine.SetOptions(o =>
        {
            // The calendar calls this whenever it needs the events of a range
            o.EventSources = new IEventSource[]
            {
                new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
            };
            // A toolbar button that loads the visible range again
            o.CustomButtons = new Dictionary<string, CustomButton>
            {
                ["reload"] = new CustomButton("Reload", () => calendar.Engine.RefetchEventsAsync()),
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title", "dayGridMonth,timeGridWeek,timeGridDay");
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
        calendar.DatesSet += Calendar_DatesSet;
        calendar.Engine.Loading += Engine_Loading;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_DatesSelected(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay)
    {
        Appointment appointment = schedule.Add("New appointment", start, end, allDay, "");   // save it ...
        calendar.AddEvent(Schedule.ToEventInput(appointment));                            // ... and show it
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // save the new times
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DatesSet(object sender, DatesSetEventArgs e)
    {
        // e.End is exclusive: the last visible day is the day before
        ShowStatus("Showing " + e.Start.ToString("d") + " - " + e.End.AddDays(-1).ToString("d"));
    }

    private void Engine_Loading(object sender, LoadingEventArgs e)
    {
        ShowStatus(e.IsLoading ? "Loading..." : calendar.GetEvents().Count + " appointments loaded");
    }

    private void ShowStatus(string text)
    {
        Text = text;   // the title bar of the window
    }
}
```

```csharp [WPF]
using System;
using System.Collections.Generic;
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
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("Weekly sync", day.AddHours(16), day.AddHours(17), false, "Room A");
        }

        calendar.Engine.SetOptions(o =>
        {
            // The calendar calls this whenever it needs the events of a range
            o.EventSources = new IEventSource[]
            {
                new DelegateEventSource((info, token) => schedule.LoadAsync(info.Start, info.End, token)),
            };
            // A toolbar button that loads the visible range again
            o.CustomButtons = new Dictionary<string, CustomButton>
            {
                ["reload"] = new CustomButton("Reload", () => calendar.Engine.RefetchEventsAsync()),
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title", "dayGridMonth,timeGridWeek,timeGridDay");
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
        calendar.DatesSet += Calendar_DatesSet;
        calendar.Engine.Loading += Engine_Loading;
    }

    private void Calendar_EventClick(object sender, CalendarEventEventArgs e)
    {
        object location;
        e.Event.ExtendedProps.TryGetValue("location", out location);
        ShowStatus(e.Event.Title + " (" + location + "): " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DateClick(object sender, DateClickEventArgs e)
    {
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay)
    {
        Appointment appointment = schedule.Add("New appointment", start, end, allDay, "");   // save it ...
        calendar.AddEvent(Schedule.ToEventInput(appointment));                            // ... and show it
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back where it was
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // save the new times
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }

    private void Calendar_DatesSet(object sender, DatesSetEventArgs e)
    {
        // e.End is exclusive: the last visible day is the day before
        ShowStatus("Showing " + e.Start.ToString("d") + " - " + e.End.AddDays(-1).ToString("d"));
    }

    private void Engine_Loading(object sender, LoadingEventArgs e)
    {
        ShowStatus(e.IsLoading ? "Loading..." : calendar.GetEvents().Count + " appointments loaded");
    }

    private void ShowStatus(string text)
    {
        Title = text;   // the title bar of the window
    }
}
```

:::

## What you learned

- An event source returns the events of a period; the calendar calls it when it needs a period.
  `Events` / `CalendarEvents` is ignored when a source is set.
- Changes are saved to your store in the notifications. New appointments are saved and then shown with `AddEvent`.
- `Engine.Loading` reports the start and the end of loading, `Engine.RefetchEventsAsync()` loads again.
- `LazyFetching` avoids loading a range that is already there.
- `DatesSet` tells you which range is visible.

Reference: [Events](../options/events.md), [Notifications](../reference/notifications.md). Another example:
[Event sources](../examples/event-sources.md), [Toolbar buttons](../examples/toolbar-buttons.md).

Next: [7. Resources](07-resources.md)
