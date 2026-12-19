# 7. Resources

A team schedule has to answer "who is busy when". In this step every appointment gets a person, and the calendar gets
two views that show the people side by side: one column per person, and one row per person on a timeline. Dragging an
appointment to another column gives it to another person.

Everything in this step is available since v1.4.

You start from the code at the end of [6. Load events on demand](06-loading.md).

## What a resource is

A **resource** is something an event belongs to: a person, a room, a machine, a vehicle. You tell the calendar which
resources exist, and each event names its resources by their `Id`. The resource views then group the events by
resource. The other views keep working as before.

## Give every appointment a person

In `Schedule.cs`, add one property to `Appointment`:

```csharp
public class Appointment
{
    public int Id { get; set; }
    public string Subject { get; set; }
    public DateTime Start { get; set; }
    public DateTime End { get; set; }       // exclusive, as in the calendar
    public bool AllDay { get; set; }
    public string Location { get; set; }
    public string PersonId { get; set; }    // whose appointment it is
}
```

`Add` takes the person as one more argument:

```csharp
public Appointment Add(string subject, DateTime start, DateTime end, bool allDay, string location, string personId)
{
    var appointment = new Appointment
    {
        Id = nextId++, Subject = subject, Start = start, End = end, AllDay = allDay,
        Location = location, PersonId = personId,
    };
    appointments.Add(appointment);
    return appointment;
}
```

`ToEventInput` passes the person on as `ResourceIds`. Remove the `Color` line: from now on the color comes from the
person.

```csharp
public static EventInput ToEventInput(Appointment appointment)
{
    return new EventInput
    {
        Id = appointment.Id,
        Title = appointment.Subject,
        Start = appointment.Start,
        End = appointment.End,
        AllDay = appointment.AllDay,
        ResourceIds = new object[] { appointment.PersonId },   // the Id of a resource
        ExtendedProps = new Dictionary<string, object> { ["location"] = appointment.Location },
    };
}
```

- **`ResourceIds` is a list,** because an event can belong to several resources. It then appears in the column of
  each of them. Here every appointment has exactly one person.
- **An event without `ResourceIds` is not shown in the resource views.** It still appears in the month view and the
  other views without resources.

In the window, give the sample appointments their people. The beginning of the constructor becomes:

```csharp
DateTime today = DateTime.Today;
schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A", "sato");
schedule.Add("Customer call", today.AddHours(10), today.AddHours(11), false, "Room B", "suzuki");
schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B", "suzuki");
schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka", "tanaka");
for (int week = -8; week <= 8; week++)
{
    DateTime day = today.AddDays(7 * week);
    schedule.Add("Weekly sync", day.AddHours(16), day.AddHours(17), false, "Room A", "sato");
}
```

## Tell the calendar who is in the team

Resources are described by `ResourceInput` and assigned to `CalendarResources`. The property has this name in the
three UIs (Avalonia and WPF controls already have a member named `Resources`). Add this below the sample data:

```csharp
// The people of the team. Events without a color of their own take the color of their person
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "sato", Title = "Sato", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "suzuki", Title = "Suzuki", EventBackgroundColor = "#00B894" },
    new ResourceInput { Id = "tanaka", Title = "Tanaka", EventBackgroundColor = "#E17055" },
};
```

- **`Id`** is what the events refer to in `ResourceIds`. Like the `Id` of an event, it may be a text or a number and
  is handled as text.
- **`Title`** is the heading of the column or row.
- **`EventBackgroundColor`** colors the events of this resource that have no color of their own. `EventTextColor`
  does the same for the text.

The list may be an array, as here, or an `ObservableCollection<ResourceInput>` when people come and go while the
application runs. Resources can also be nested with `Children`; see
[Nested resources](../examples/nested-resources.md).

## Add the resource views

Two views go into the toolbar: `resourceTimeGridDay`, a day with one column per person, and
`resourceTimelineWeek`, a week with one row per person. Change the `HeaderToolbar` and `View` lines:

```csharp
calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
    "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
calendar.View = BuiltInViews.ResourceTimeGridDay;
```

The two buttons need texts of their own. By default a view button is labelled with the period of the view, so they
would read "Day" and "Week". `ButtonText` gives names to buttons. Add it to the `SetOptions` call:

```csharp
// Names for the buttons of the resource views
o.ButtonText = new Dictionary<string, string>
{
    [BuiltInViews.ResourceTimeGridDay] = "Team",
    [BuiltInViews.ResourceTimelineWeek] = "Team timeline",
};
```

Run the application. The day of today is shown with three columns: Sato, Suzuki and Tanaka. "Stand-up" and "Weekly
sync" are in Sato's column in blue, "Customer call" in Suzuki's column in green.

![One column per person](/images/en/tutorial-7.png)

Press "Team timeline". Time now runs from left to right, with one row per person and the names on the left. Scroll
horizontally to see the other days of the week.

Press "Month": the same events in the usual month view, still in the color of their person.

The options of the time grid apply to the resource views as well: the columns show 7:00 to 20:00, because
`SlotMinTime` and `SlotMaxTime` are set.

## Create an appointment for a person

In a resource view, a click or a selection happens in the column or row of one resource. `DateClick` and the
selection notification report it as `e.Resource`. In the other views `e.Resource` is `null`. Replace the three
methods that create appointments:

::: code-group

```csharp [Avalonia]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
{
    // person is null in the views without resources: use the first person
    string personId = person != null ? person.Id : "sato";
    Appointment appointment = schedule.Add("New appointment", start, end, allDay, "", personId);   // save it ...
    calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // ... and show it
}
```

```csharp [WinForms]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
}

private void Calendar_DatesSelected(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
{
    // person is null in the views without resources: use the first person
    string personId = person != null ? person.Id : "sato";
    Appointment appointment = schedule.Add("New appointment", start, end, allDay, "", personId);   // save it ...
    calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // ... and show it
}
```

```csharp [WPF]
private void Calendar_DateClick(object sender, DateClickEventArgs e)
{
    AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
}

private void Calendar_Select(object sender, SelectEventArgs e)
{
    AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
    calendar.Engine.Unselect();   // remove the highlight of the selection
}

private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
{
    // person is null in the views without resources: use the first person
    string personId = person != null ? person.Id : "sato";
    Appointment appointment = schedule.Add("New appointment", start, end, allDay, "", personId);   // save it ...
    calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // ... and show it
}
```

:::

Run the application and drag over an empty place in Tanaka's column: the new appointment belongs to Tanaka and is
orange. A selection stays inside the resource in which it started.

## Drag between people

`Editable` is already `true`, so appointments can be dragged from one column or row to another. The calendar then
replaces the old resource by the new one in the `ResourceIds` of the event. Your data has to follow. In
`Schedule.cs`, let `Reschedule` save the person too:

```csharp
public void Reschedule(CalendarEvent changed)
{
    Appointment appointment = Find(changed.Id);
    appointment.Start = changed.Start;
    appointment.End = changed.End;
    if (changed.ResourceIds.Count > 0)
    {
        appointment.PersonId = changed.ResourceIds[0];
    }
}
```

`EventDrop` tells you that the resource changed: `e.OldResource` and `e.NewResource` are set when the event went to
another resource, and both are `null` when only the time changed. Use them for the status text:

```csharp
private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
{
    if (e.Event.Start < DateTime.Today)
    {
        e.Revert();   // put the event back: its times and its person
        ShowStatus("Appointments cannot be moved to the past.");
        return;
    }
    schedule.Reschedule(e.Event);   // save the new times and the new person
    if (e.NewResource != null)
    {
        ShowStatus(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
    }
    else
    {
        ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
    }
}
```

Run the application. Drag "Customer call" from Suzuki to Tanaka: it changes its color, and the title bar says
"Customer call: Suzuki -> Tanaka". Press "Reload": it stays with Tanaka, because the change was saved.

`e.Revert()` puts back both the time and the resource. To keep events away from certain resources during the drag,
use a constraint: [Drag between resources](../examples/drag-between-resources.md).

## Try it

- Two options of the resource views:

  ```csharp
  calendar.SlotWidth = 48;                     // wider slots in the timeline (the default is 32)
  calendar.FilterResourcesWithEvents = true;   // hide people without events in the visible range
  ```

- Show the week with a column per person and day: put `resourceTimeGridWeek` into the toolbar and add a text for it
  to `ButtonText`. With `calendar.DatesAboveResources = true;` the days are on top and the people below them.
- Give "Weekly sync" two people: in `ToEventInput`, `ResourceIds` could hold several ids. The appointment then
  appears in both columns.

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
    public string PersonId { get; set; }    // whose appointment it is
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

    public Appointment Add(string subject, DateTime start, DateTime end, bool allDay, string location, string personId)
    {
        var appointment = new Appointment
        {
            Id = nextId++, Subject = subject, Start = start, End = end, AllDay = allDay,
            Location = location, PersonId = personId,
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

    // After a drag or a resize: save the new times and the new person
    public void Reschedule(CalendarEvent changed)
    {
        Appointment appointment = Find(changed.Id);
        appointment.Start = changed.Start;
        appointment.End = changed.End;
        if (changed.ResourceIds.Count > 0)
        {
            appointment.PersonId = changed.ResourceIds[0];
        }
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
            ResourceIds = new object[] { appointment.PersonId },   // the Id of a resource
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
        schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A", "sato");
        schedule.Add("Customer call", today.AddHours(10), today.AddHours(11), false, "Room B", "suzuki");
        schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B", "suzuki");
        schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka", "tanaka");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("Weekly sync", day.AddHours(16), day.AddHours(17), false, "Room A", "sato");
        }

        // The people of the team. Events without a color of their own take the color of their person
        calendar.CalendarResources = new[]
        {
            new ResourceInput { Id = "sato", Title = "Sato", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "suzuki", Title = "Suzuki", EventBackgroundColor = "#00B894" },
            new ResourceInput { Id = "tanaka", Title = "Tanaka", EventBackgroundColor = "#E17055" },
        };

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
            // Names for the buttons of the resource views
            o.ButtonText = new Dictionary<string, string>
            {
                [BuiltInViews.ResourceTimeGridDay] = "Team",
                [BuiltInViews.ResourceTimelineWeek] = "Team timeline",
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
            "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
        calendar.View = BuiltInViews.ResourceTimeGridDay;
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
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
    {
        // person is null in the views without resources: use the first person
        string personId = person != null ? person.Id : "sato";
        Appointment appointment = schedule.Add("New appointment", start, end, allDay, "", personId);   // save it ...
        calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // ... and show it
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back: its times and its person
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // save the new times and the new person
        if (e.NewResource != null)
        {
            ShowStatus(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        }
        else
        {
            ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
        }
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
        schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A", "sato");
        schedule.Add("Customer call", today.AddHours(10), today.AddHours(11), false, "Room B", "suzuki");
        schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B", "suzuki");
        schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka", "tanaka");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("Weekly sync", day.AddHours(16), day.AddHours(17), false, "Room A", "sato");
        }

        // The people of the team. Events without a color of their own take the color of their person
        calendar.CalendarResources = new[]
        {
            new ResourceInput { Id = "sato", Title = "Sato", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "suzuki", Title = "Suzuki", EventBackgroundColor = "#00B894" },
            new ResourceInput { Id = "tanaka", Title = "Tanaka", EventBackgroundColor = "#E17055" },
        };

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
            // Names for the buttons of the resource views
            o.ButtonText = new Dictionary<string, string>
            {
                [BuiltInViews.ResourceTimeGridDay] = "Team",
                [BuiltInViews.ResourceTimelineWeek] = "Team timeline",
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
            "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
        calendar.View = BuiltInViews.ResourceTimeGridDay;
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
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
    }

    private void Calendar_DatesSelected(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
    {
        // person is null in the views without resources: use the first person
        string personId = person != null ? person.Id : "sato";
        Appointment appointment = schedule.Add("New appointment", start, end, allDay, "", personId);   // save it ...
        calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // ... and show it
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back: its times and its person
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // save the new times and the new person
        if (e.NewResource != null)
        {
            ShowStatus(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        }
        else
        {
            ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
        }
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
        schedule.Add("Stand-up", today.AddHours(9), today.AddHours(9.5), false, "Room A", "sato");
        schedule.Add("Customer call", today.AddHours(10), today.AddHours(11), false, "Room B", "suzuki");
        schedule.Add("Design review", today.AddDays(1).AddHours(13), today.AddDays(1).AddHours(15), false, "Room B", "suzuki");
        schedule.Add("Business trip", today.AddDays(2), today.AddDays(4), true, "Osaka", "tanaka");
        for (int week = -8; week <= 8; week++)
        {
            DateTime day = today.AddDays(7 * week);
            schedule.Add("Weekly sync", day.AddHours(16), day.AddHours(17), false, "Room A", "sato");
        }

        // The people of the team. Events without a color of their own take the color of their person
        calendar.CalendarResources = new[]
        {
            new ResourceInput { Id = "sato", Title = "Sato", EventBackgroundColor = "#0984E3" },
            new ResourceInput { Id = "suzuki", Title = "Suzuki", EventBackgroundColor = "#00B894" },
            new ResourceInput { Id = "tanaka", Title = "Tanaka", EventBackgroundColor = "#E17055" },
        };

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
            // Names for the buttons of the resource views
            o.ButtonText = new Dictionary<string, string>
            {
                [BuiltInViews.ResourceTimeGridDay] = "Team",
                [BuiltInViews.ResourceTimelineWeek] = "Team timeline",
            };
        });

        calendar.HeaderToolbar = new HeaderToolbar("prev,next today reload", "title",
            "dayGridMonth,timeGridWeek resourceTimeGridDay,resourceTimelineWeek");
        calendar.View = BuiltInViews.ResourceTimeGridDay;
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
        AddAppointment(e.Date, e.AllDay ? e.Date.AddDays(1) : e.Date.AddHours(1), e.AllDay, e.Resource);
    }

    private void Calendar_Select(object sender, SelectEventArgs e)
    {
        AddAppointment(e.Start, e.End, e.AllDay, e.Resource);
        calendar.Engine.Unselect();   // remove the highlight of the selection
    }

    private void AddAppointment(DateTime start, DateTime end, bool allDay, CalendarResource person)
    {
        // person is null in the views without resources: use the first person
        string personId = person != null ? person.Id : "sato";
        Appointment appointment = schedule.Add("New appointment", start, end, allDay, "", personId);   // save it ...
        calendar.AddEvent(Schedule.ToEventInput(appointment));                                      // ... and show it
    }

    private void Calendar_EventChanged(object sender, EventChangeEventArgs e)
    {
        if (e.Event.Start < DateTime.Today)
        {
            e.Revert();   // put the event back: its times and its person
            ShowStatus("Appointments cannot be moved to the past.");
            return;
        }
        schedule.Reschedule(e.Event);   // save the new times and the new person
        if (e.NewResource != null)
        {
            ShowStatus(e.Event.Title + ": " + e.OldResource.Title + " -> " + e.NewResource.Title);
        }
        else
        {
            ShowStatus(e.Event.Title + ": " + e.Event.Start.ToString("g") + " - " + e.Event.End.ToString("g"));
        }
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

- Resources are `ResourceInput` objects assigned to `CalendarResources`; events refer to them with `ResourceIds`.
- `resourceTimeGrid...` views show one column per resource, `resourceTimeline...` views one row.
- A resource can give its events a color.
- `e.Resource` of a click or a selection is the resource of the column or row, and `null` in views without resources.
- Dragging to another resource changes `ResourceIds`; `EventDrop` reports `OldResource` and `NewResource`.

Reference: [Resources](../options/resources.md), [Resource](../reference/resource-object.md). More examples:
[Resource columns](../examples/resource-columns.md), [Resource timeline](../examples/resource-timeline.md).

Next: [8. Theme and language](08-appearance.md)
