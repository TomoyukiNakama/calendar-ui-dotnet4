# 8. Theme and language

The schedule works. In this last step you make it look and read the way you want: a dark theme or colors of your own,
the language and date formats of a culture, your own texts on the buttons, and a date format.

You start from the code at the end of [7. Resources](07-resources.md).

## The dark theme

The colors of the whole calendar — toolbar, views, the "+N more" popup — come from one object, a `CalendarTheme`. Two
are built in: `CalendarTheme.Light` (the default) and `CalendarTheme.Dark`. Add this line to the constructor, above
the `SetOptions` call:

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
```

The theme colors only the calendar. The window around it keeps its colors; if you use the dark theme, give the window
a matching background yourself. [Theming](../more/theming.md) shows how for each UI.

## A theme of your own

A theme cannot be modified, but you can derive a new one from `Light` or `Dark`. For every color there is a method
whose name starts with `With`. It returns a copy of the theme with that one color changed, so the calls can be
chained. Replace the line of the dark theme:

```csharp
calendar.CalendarTheme = CalendarTheme.Light
    .WithTodayBackground("#E8F5E9")              // the background of today
    .WithButtonActiveBackground("#C8E6C9")       // the pressed toolbar button (the current view)
    .WithNowIndicator("#2E7D32");                // the line at the current time
```

Colors are written as `"#RRGGBB"`. A few of the colors of a theme:

| Method | What it colors |
|---|---|
| `WithBackground`, `WithText`, `WithBorder` | The background, the text, and the lines of the grid |
| `WithTodayBackground` | The cell or column of today |
| `WithEventBackground`, `WithEventText` | Events that have no color of their own and no color from a resource |
| `WithButtonBackground`, `WithButtonActiveBackground` | The toolbar buttons, and the pressed one |
| `WithNowIndicator` | The line at the current time |

In this application every event gets its color from its person, so `WithEventBackground` would change nothing you can
see. The order is: the color of the event, then the color of its resource, then the options `EventBackgroundColor`
and `EventColor`, then the theme.

::: info Versions
The `With...` methods are available since v1.4. In a project that uses C# 9 or later you can also write
`CalendarTheme.Light with { TodayBackground = "#E8F5E9" }`.
:::

The full list of colors, and the ways to style the toolbar in Avalonia and WPF, are in
[Theming](../more/theming.md).

## Language and formats: Culture

`Culture` decides the language of the built-in texts and the way dates and times are written. Without it, the calendar
uses the current culture of the application (`CultureInfo.CurrentCulture`). Add this line below the theme, and
`using System.Globalization;` at the top of the file:

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("en-GB");
```

- **Dates and times** are formatted as the culture does it: the names of days and months, the order of day and month,
  12 or 24 hours.
- **Built-in texts** exist in English and Japanese. A Japanese culture (`ja`) gives Japanese texts ("今日", "月",
  "週" ...); every other culture gives English texts. For another language, replace the texts yourself, as the next
  section shows.
- **The first day of the week does not follow the culture.** It is Sunday unless you set `FirstDay`, as this
  application did in step 2.

## Your own texts on the buttons

Step 7 already used `ButtonText` to name the two team views. The same dictionary holds the text of every toolbar
button. The key is the name used in `HeaderToolbar`. Extend the dictionary in the `SetOptions` call:

```csharp
// The texts of the toolbar buttons
o.ButtonText = new Dictionary<string, string>
{
    ["today"] = "Go to today",
    [BuiltInViews.ResourceTimeGridDay] = "Team",
    [BuiltInViews.ResourceTimelineWeek] = "Team timeline",
};
```

Names you leave out keep their built-in text.

::: warning Set all texts in one dictionary
Setting `ButtonText` again replaces the dictionary you set before. Keep all your texts in one place.
:::

Other texts have options of their own, for example `AllDayContent` (the heading of the all-day row) and
`NoEventsContent` (the text of an empty list view). See [Locale and formats](../options/locale-formats.md).

## A date format

Every date the calendar writes has an option with a `DateFormat`: `TitleFormat` for the toolbar title,
`DayHeaderFormat` for the headings of the days, `EventTimeFormat` for the times of the events, and more. The simplest
`DateFormat` is a .NET format string. A text is converted automatically:

```csharp
calendar.Engine.SetOptions(o =>
{
    o.EventTimeFormat = "H:mm";    // the times of the events: "9:00"
    o.SlotLabelFormat = "H:mm";    // the labels of the time axis
});
```

These two would apply to all views. The application changes something else: the day headings of the week view. A
heading format that suits the week would be wrong for the month view, whose headings are plain weekday names. So the
option is set for one view only, through `Views[...]`. Add this line at the end of the `SetOptions` call:

```csharp
// The headers of the day columns of the week view: "14 (Mon)"
o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
```

Run the application and press "Week": the columns are headed, for example, "14 (Mon)", "15 (Tue)" and so on. The names of the days
come from the `Culture`.

![The finished application with its own colors](/images/en/tutorial-8.png)

A `DateFormat` can also be a function, for formats a pattern cannot express. See
[Date format](../reference/date-format-object.md) and the example [Date formats](../examples/date-formats.md).

## Try it

- Derive from the dark theme instead: `CalendarTheme.Dark.WithTodayBackground("#1B3A2F")`.
- Set the culture to `"de-DE"`. The dates are German; the button texts stay English, except for the ones you set.
- Change the title: add `o.TitleFormat = "yyyy-MM";` to the `SetOptions` call and look at the month view.

## The complete code so far

Only the constructor changed in this step. The other methods of the window and `Schedule.cs` are as at the end of
[step 7](07-resources.md). The file needs `using System.Globalization;` in addition.

::: code-group

```csharp [Avalonia]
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

    // A theme of your own: start from Light and change some colors
    calendar.CalendarTheme = CalendarTheme.Light
        .WithTodayBackground("#E8F5E9")
        .WithButtonActiveBackground("#C8E6C9")
        .WithNowIndicator("#2E7D32");
    calendar.Culture = CultureInfo.GetCultureInfo("en-GB");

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
        // The texts of the toolbar buttons
        o.ButtonText = new Dictionary<string, string>
        {
            ["today"] = "Go to today",
            [BuiltInViews.ResourceTimeGridDay] = "Team",
            [BuiltInViews.ResourceTimelineWeek] = "Team timeline",
        };
        // The headers of the day columns of the week view: "14 (Mon)"
        o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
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
```

```csharp [WinForms]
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

    // A theme of your own: start from Light and change some colors
    calendar.CalendarTheme = CalendarTheme.Light
        .WithTodayBackground("#E8F5E9")
        .WithButtonActiveBackground("#C8E6C9")
        .WithNowIndicator("#2E7D32");
    calendar.Culture = CultureInfo.GetCultureInfo("en-GB");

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
        // The texts of the toolbar buttons
        o.ButtonText = new Dictionary<string, string>
        {
            ["today"] = "Go to today",
            [BuiltInViews.ResourceTimeGridDay] = "Team",
            [BuiltInViews.ResourceTimelineWeek] = "Team timeline",
        };
        // The headers of the day columns of the week view: "14 (Mon)"
        o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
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
```

```csharp [WPF]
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

    // A theme of your own: start from Light and change some colors
    calendar.CalendarTheme = CalendarTheme.Light
        .WithTodayBackground("#E8F5E9")
        .WithButtonActiveBackground("#C8E6C9")
        .WithNowIndicator("#2E7D32");
    calendar.Culture = CultureInfo.GetCultureInfo("en-GB");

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
        // The texts of the toolbar buttons
        o.ButtonText = new Dictionary<string, string>
        {
            ["today"] = "Go to today",
            [BuiltInViews.ResourceTimeGridDay] = "Team",
            [BuiltInViews.ResourceTimelineWeek] = "Team timeline",
        };
        // The headers of the day columns of the week view: "14 (Mon)"
        o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.DayHeaderFormat, DateFormat.FromPattern("d (ddd)"));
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
```

:::

## What you learned

- `CalendarTheme.Light` and `CalendarTheme.Dark` are built in. `With...` methods derive a theme with other colors.
- The theme is the last source of an event color, after the event, its resource and the options.
- `Culture` sets the language of the built-in texts (English or Japanese) and the formats of dates and times.
- `ButtonText` sets the texts of the toolbar buttons, all in one dictionary.
- Date formats are options of type `DateFormat`; `Views[...]` sets an option for one view.

## Where to go next

You have built a complete small application. From here on, look things up as you need them:

- **[Examples](../examples/index.md)**: one short page per topic, each with code you can copy. Good next reads are
  [Custom event content](../examples/custom-event-content.md), [Background events](../examples/background-events.md)
  and [Filter and order events](../examples/event-filter.md).
- **[Options](../options/index.md)**: every option with its type, default value and whether it is a property of the
  control.
- **[Methods](../reference/methods.md)** and **[Notifications](../reference/notifications.md)**: everything the control
  and `calendar.Engine` offer.
- **[Differences between the UIs](../more/ui-differences.md)**: read it when you move code from one UI to another.
- **[Designer support](../more/designer.md)**: setting options in the Visual Studio designer.
- **[Troubleshooting](../more/troubleshooting.md)**: when the calendar stays empty or an event does not appear.
