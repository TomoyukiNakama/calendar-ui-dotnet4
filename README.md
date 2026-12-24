# CalendarUI for .NET Framework 4.8 and .NET 10

**日本語の説明は [README（日本語）](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/README.ja.md) と [日本語のドキュメント](https://tomoyukinakama.github.io/calendar-ui-dotnet4/ja/guide/) にあります。**

Event calendar controls that run on **.NET Framework 4.8** and **.NET 10** (since v1.5), for **Avalonia UI 11.3**, **WinForms** and **WPF**.
The API and the look are modeled on [EventCalendar](https://github.com/vkurko/calendar) (vkurko/calendar v5.23, MIT).

| Package | Target | Contents |
|---|---|---|
| `CalendarUI.Core` | netstandard2.0 | No control; comes in automatically with the others. The part that does not depend on a UI: date calculation, options, event layout, and the state machines of the interaction (dragging and so on) |
| `CalendarUI.Avalonia` | net48, net10.0 / Avalonia 11.3.x | The `EventCalendar` control |
| `CalendarUI.WinForms` | net48, net10.0-windows | The `EventCalendarControl` control (owner-drawn) |
| `CalendarUI.Wpf` | net48, net10.0-windows | The `EventCalendar` control (since v1.2) |

Views: `dayGridMonth` / `dayGridWeek` / `dayGridDay`, `timeGridWeek` / `timeGridDay`, `listDay` / `listWeek` / `listMonth` / `listYear`,
`timelineDay` / `timelineWeek` / `timelineMonth` / `timelineYear` with the time running from left to right, and, for each
resource (meeting room, person ...), `resourceTimeGridDay` / `resourceTimeGridWeek` and
`resourceTimelineDay` / `resourceTimelineWeek` / `resourceTimelineMonth` / `resourceTimelineYear`.

## Screenshots

| Month (`dayGridMonth`) | Week (`timeGridWeek`) |
|---|---|
| ![Month](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/month-view.png) | ![Week](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/week-view.png) |
| **A column per resource** (`resourceTimeGridDay`) | **List** (`listWeek`) |
| ![A column per resource](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/resource-columns.png) | ![List](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/list-view.png) |
| **A row per resource** (`resourceTimelineDay`) | **Timeline** (`timelineDay`) |
| ![A row per resource](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/resource-timeline.png) | ![Timeline](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/timeline.png) |

These are the WinForms control. The Avalonia and WPF controls have the same views, and all three have a dark theme.

## Documentation

The documentation takes you step by step from the installation onwards. It is available in English and
[Japanese](https://tomoyukinakama.github.io/calendar-ui-dotnet4/ja/guide/).

- **Getting started**: [What is CalendarUI](https://tomoyukinakama.github.io/calendar-ui-dotnet4/guide/), [Installation](https://tomoyukinakama.github.io/calendar-ui-dotnet4/guide/installation), quick start ([Avalonia](https://tomoyukinakama.github.io/calendar-ui-dotnet4/guide/avalonia) / [WinForms](https://tomoyukinakama.github.io/calendar-ui-dotnet4/guide/winforms) / [WPF](https://tomoyukinakama.github.io/calendar-ui-dotnet4/guide/wpf))
- **Learn**: [Tutorial](https://tomoyukinakama.github.io/calendar-ui-dotnet4/tutorial/) (eight steps from a small example), [Examples](https://tomoyukinakama.github.io/calendar-ui-dotnet4/examples/)
- **Look up**: [Options](https://tomoyukinakama.github.io/calendar-ui-dotnet4/options/), [Methods](https://tomoyukinakama.github.io/calendar-ui-dotnet4/reference/methods), [Notifications](https://tomoyukinakama.github.io/calendar-ui-dotnet4/reference/notifications), [Theming](https://tomoyukinakama.github.io/calendar-ui-dotnet4/more/theming), [Designer support](https://tomoyukinakama.github.io/calendar-ui-dotnet4/more/designer), [Differences between the UIs](https://tomoyukinakama.github.io/calendar-ui-dotnet4/more/ui-differences), [Troubleshooting](https://tomoyukinakama.github.io/calendar-ui-dotnet4/more/troubleshooting), [Changelog](https://tomoyukinakama.github.io/calendar-ui-dotnet4/more/changelog)

The rest of this page is a summary.

## Installation

The packages are on [nuget.org](https://www.nuget.org/packages?q=CalendarUI) (since v1.4.1). Add the one package of your UI;
`CalendarUI.Core` comes in automatically.

**dotnet CLI (SDK-style csproj)**

```
dotnet add package CalendarUI.WinForms     # or CalendarUI.Avalonia / CalendarUI.Wpf
```

**Visual Studio (also classic .NET Framework projects with packages.config)**

Search for `CalendarUI` on the "Browse" tab of "Manage NuGet Packages" and install `CalendarUI.WinForms`,
`CalendarUI.Avalonia` or `CalendarUI.Wpf`.

- The project must target .NET Framework 4.8 or .NET 10 (`net10.0-windows` for WinForms and WPF, `net10.0` for Avalonia).
  The same package serves both: NuGet picks the right assembly. .NET 8 and 9 are not supported.
- The Avalonia package needs Avalonia **11.3.x**, also on .NET 10. Avalonia 12 and later do not support .NET Framework, so the
  package limits its dependency to versions below 12.
- WinForms: after installing the package and building, `EventCalendarControl` appears in the Toolbox (see "UI designers").
  If it does not, add `CalendarUI.WinForms.dll` with "Choose Items" in the Toolbox.

To build from source, clone the repository and run `./build.ps1 -Configuration Release -Pack`. The same packages are
created in `artifacts/` (see "Build").

## Getting started

### Avalonia

```xml
<!-- App.axaml -->
<Application.Styles>
  <FluentTheme />
  <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
</Application.Styles>

<!-- MainWindow.axaml (xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia") -->
<cal:EventCalendar x:Name="Calendar" View="timeGridWeek" />
```

```csharp
Calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
Calendar.Events = new[]
{
    new EventInput { Id = "1", Title = "Meeting", Start = new DateTime(2026, 12, 10, 9, 0, 0), End = new DateTime(2026, 12, 10, 10, 0, 0) },
    new EventInput { Id = "2", Title = "Holiday", Start = new DateTime(2026, 12, 24), AllDay = true },
};
Calendar.EventClick += (_, e) => Debug.WriteLine(e.Event.Title);
```

When you set `Events` to an `ObservableCollection<EventInput>`, the calendar follows the changes of the collection.

### WinForms

```csharp
var calendar = new EventCalendarControl { Dock = DockStyle.Fill, View = "dayGridMonth" };
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
calendar.CalendarEvents = events;          // CalendarEvents, because Control already has Events
calendar.DateClick += (_, e) => MessageBox.Show(e.Date.ToString());
form.Controls.Add(calendar);
```

### WPF

The style is part of the library; the application does not have to load it.

```xml
<!-- MainWindow.xaml -->
<Window xmlns:cal="urn:calendarui-wpf" ...>
  <cal:EventCalendar x:Name="Calendar" View="timeGridWeek"
                     HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
</Window>
```

```csharp
Calendar.Events = events;                  // an ObservableCollection<EventInput> is followed
Calendar.EventClick += (_, e) => MessageBox.Show(e.Event.Title);
```

## Options

The common options are properties of the control (`View`, `FirstDay`, `Culture`, `HeaderToolbar`, `CalendarTheme`,
`SlotMinTime`, `Editable`, `Selectable`, `EventColor` ...). The type, default and description of every option are in
[Options](https://tomoyukinakama.github.io/calendar-ui-dotnet4/options/). All others are set through `Engine`, with typed keys.

```csharp
var engine = calendar.Engine;
engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.NowIndicator, true);
engine.SetOptions(o =>
{
    o.Editable = true;
    o.Selectable = true;
    o.SnapDuration = TimeSpan.FromMinutes(15);
});
```

### UI designers

- **WinForms**: drop `EventCalendarControl` from the Toolbox onto a form and set the options in the "Calendar ..." categories of
  the property grid. The smart tag (▸ at the top right) has the view, the theme and other settings, and moves to the previous
  and next period. Clicking a view button of the toolbar on the design surface changes `View`, and the value is saved.
  The smart tag is confirmed in .NET Framework projects; in .NET 10 projects it may not appear.
- **Avalonia**: the options can be written as XAML attributes, and the previewer shows the calendar with them.
- **WPF**: the same options can be written as XAML attributes, or set in the XAML designer and the Properties window of
  Visual Studio (with categories and descriptions). Right-clicking the calendar on the design surface shows a "Calendar" menu
  that switches the view and the theme (saved in the XAML) and previews the previous and next dates (not saved). In the
  Toolbox the control has a calendar icon. This menu and the icon are for .NET Framework projects only.

```xml
<cal:EventCalendar View="timeGridWeek" FirstDay="Monday" CalendarTheme="Dark" Culture="en-US"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00" Editable="True" Selectable="True" />
```

The string of `HeaderToolbar` has the form "left | center | right".

How the options correspond to those of EventCalendar is listed in [docs/spec/02-api.md](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/spec/02-api.md) (in Japanese).

Dates and times are **wall-clock times** (`DateTime`, `Kind=Unspecified`): what you pass is shown as it is. The exceptions are a
`DateTime` with `Kind=Utc` and ISO strings with `Z` or an offset (`EventInput.FromIso`); these are converted to the local
time of the PC.

## Timeline

Since v1.4 there are timeline views, with the time on the horizontal axis (`timelineDay` / `timelineWeek` / `timelineMonth` / `timelineYear`).

```csharp
calendar.View = BuiltInViews.TimelineWeek;
calendar.SlotWidth = 40;   // the width of one time slot (default 32)
```

- The day and week views have a column of the width `SlotWidth` for every slot (`SlotDuration`, 30 minutes by default) and
  scroll horizontally. They start at `ScrollTime` (6:00 by default). `SlotMinTime` / `SlotMaxTime` limit the hours shown.
- The month and year views have one column per day, which grows to fill the width (and scroll horizontally when there is too
  little space). The year view has an additional row with the months.
- Overlapping events are stacked downwards and the row grows. Events can be dragged to another time and resized at their right edge.
- In WinForms, Shift + mouse wheel scrolls horizontally.

## Resources (meeting rooms, people ...)

Since v1.4 a time grid can be split into a column per resource (`resourceTimeGridDay` / `resourceTimeGridWeek`), and a timeline
into a row per resource (`resourceTimelineDay` / `Week` / `Month` / `Year`). Set the resources as `CalendarResources` of the
control, and the `Id` of the resources an event belongs to as its `ResourceIds`.

```csharp
using CalendarUI;
...
calendar.CalendarResources = new[]
{
    new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#0984E3" },
    new ResourceInput { Id = "b", Title = "Room B" },
};
calendar.Events = new[]   // CalendarEvents in WinForms
{
    new EventInput { Title = "Review", Start = new DateTime(2026, 12, 10, 13, 0, 0),
                     End = new DateTime(2026, 12, 10, 14, 0, 0), ResourceIds = new object[] { "a" } },
};
calendar.View = BuiltInViews.ResourceTimeGridDay;
```

- An event without a color of its own gets the `EventBackgroundColor` / `EventTextColor` of its resource.
- The week view shows the dates below each resource. With `DatesAboveResources = true` the resources are below each date.
- Events with empty `ResourceIds` do not appear in the resource views. `FilterEventsWithResources = true` hides events that
  belong to no resource in all views. `FilterResourcesWithEvents = true` hides resources without events in the displayed period.
- Dragging an event to the column of another resource changes its `ResourceIds`; `OldResource` / `NewResource` of `EventDrop`
  are the resources before and after. Selecting a range and resizing stay inside the resource they started in, and `Resource` of
  `Select` and `DateClick` is that resource.
- `Engine.SetOption(CalendarOptionKeys.ResourceLabelContent, info => ...)` changes the text of the resource names.
- Resources can be nested with `Children` (for example rooms in a building). In a resource timeline the children are indented, and
  the "−" / "+" button in the row of the parent collapses and expands them. To start collapsed, set
  `ResourcesInitiallyExpanded = false`, or `ResourceInput.Expanded` for a single resource. `ResourceExpandChanged` is raised when a
  row is collapsed or expanded. In a time grid all resources are columns, nested or not.
- The toolbar buttons are named after the period by default ("Day", "Week"). When you put them next to the ordinary views, name
  them with `ButtonText` (the samples use "Rooms" and "Room timeline").

## Interaction (dragging, resizing, selecting)

| Setting | Effect |
|---|---|
| `Editable = true` | Events can be moved by dragging and resized at their end (the bottom edge in timeGrid, the right edge in dayGrid). `EventResizableFromStart` allows the start too |
| `Selectable = true` | A range of days or times can be selected by dragging. `Select` (`DatesSelected` in WinForms) is raised when it is completed |
| `DragConstraint` / `ResizeConstraint` / `SelectConstraint` | A `Func` that decides for each position during the operation whether it is allowed. The preview does not advance to a position for which it returns false |

Notifications: `DateClick`, `EventClick`, `EventDrop`, `EventResize` and `Select` are on the control;
`EventDragStart/Stop`, `EventResizeStart/Stop`, `EventPointerEnter/Leave` and `Unselected` are on `Engine`.
`Revert()` of `EventDrop` / `EventResize` undoes the change. The Esc key cancels a drag in progress.

## Customizing the look

- **Theme**: `CalendarTheme = CalendarTheme.Dark`. The colors are properties of `CalendarTheme` (`#RRGGBB`) and are changed with the
  `With...` methods, as in `CalendarTheme.Light.WithEventBackground("#2E7D32")` (with C# 9 or later, a `with` expression does the same).
  In Avalonia and WPF, the colors of the toolbar and the borders are also available as resources such as `EcBackgroundBrush`.
- **Texts**: `ButtonText`, `AllDayContent`, `NoEventsContent`, `MoreLinkContent`, `Icons` (the characters of the previous and next buttons). English and Japanese are built in.
- **Formats**: `TitleFormat`, `DayHeaderFormat`, `EventTimeFormat`, `SlotLabelFormat` and others. A `DateFormat` is a .NET format string or a `Func<DateTime, string>`.
- **Buttons of your own**: register them in `CustomButtons` and write their names in `HeaderToolbar`.
- **Text of events**: `EventContent = info => $"{info.Event.Title} ({info.TimeText})"`.
- **Drawing of events**: draw the event yourself in `CustomDrawEvent` and set `e.Handled = true`.

```csharp
calendar.CustomDrawEvent += (_, e) =>
{
    if (e.Event.ExtendedProps.ContainsKey("important"))
    {
        e.Graphics.FillRectangle(Brushes.Gold, e.Bounds);   // WinForms (e.Context in Avalonia and WPF)
        TextRenderer.DrawText(e.Graphics, "★ " + e.Title, calendar.Font, e.Bounds, Color.Black);
        e.Handled = true;
    }
};
```

## Build

```
./build.ps1                              # build and run all tests
./build.ps1 -Configuration Release -Pack # create the NuGet packages in artifacts/
```

Samples: `samples/CalendarUI.Samples.Avalonia`, `samples/CalendarUI.Samples.WinForms` and `samples/CalendarUI.Samples.Wpf` (with the same
demo data, so that you can compare them). The specification starts at
[docs/spec/README.md](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/docs/spec/README.md) (in Japanese).

## License

This project is under the [MIT License](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/LICENSE).

The MIT license notice of EventCalendar, from which it was ported, is in [THIRD-PARTY-NOTICES.md](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/THIRD-PARTY-NOTICES.md) and is included in every package.
