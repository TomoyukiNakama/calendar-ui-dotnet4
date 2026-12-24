# Troubleshooting

Common problems, each as symptom, cause and fix. The page has four parts: installation, display, code and
designers.

## Installation

### The package is not found (NU1101)

**Symptom**: `dotnet add package` or the build reports `NU1101` (the package `CalendarUI.WinForms`, or
`CalendarUI.Core`, was not found). A search in "Manage NuGet Packages" in Visual Studio finds nothing.

**Causes and fixes**:

- **nuget.org is not a package source.** The packages are on nuget.org. Check that `https://api.nuget.org/v3/index.json`
  is in the list that `dotnet nuget list source` prints and is enabled. If it is missing, add it with
  `dotnet nuget add source https://api.nuget.org/v3/index.json --name nuget.org`.
- **Visual Studio looks at another package source.** In "Manage NuGet Packages", choose `nuget.org` (or "All") under
  "Package source" at the top right.
- **The version is older than 1.4.1 (NU1102).** nuget.org has 1.4.1 and later. Use one of these versions; older ones
  are only on [GitHub Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases).
- **You use packages you built yourself, and `CalendarUI.Core` is not in the folder.** Put
  `CalendarUI.Core.<version>.nupkg` of the same version into the folder of the UI package.

The steps are in [Installation](../guide/installation.md).

### NU1202 or NU1608 is reported (Avalonia 12)

**Symptom**: Restoring an Avalonia project reports `NU1202` (the package Avalonia 12.x is not compatible with
net48).

**Cause**: Avalonia 12 and later do not support .NET Framework. It happens when an update of the Avalonia packages
goes up to 12 or later.

**Fix**: Put all Avalonia packages (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent` ...) back to the same
11.3.x version. Do the same in a .NET 10 project: there the restore only warns with `NU1608` (CalendarUI.Avalonia
requires Avalonia below 12), but CalendarUI does not support Avalonia 12 yet.

```xml
<PackageReference Include="Avalonia" Version="11.3.23" />
<PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
<PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
```

### NU1701 in a .NET 8 or .NET 9 project

**Symptom**: Adding the package to a .NET 8 or .NET 9 project reports the warning `NU1701` (the package was restored
using .NET Framework 4.8 instead of the target framework of the project).

**Cause**: The packages contain builds for .NET Framework 4.8 and .NET 10 only. .NET 8 and .NET 9 are not supported,
so NuGet falls back to the .NET Framework build.

**Fix**: Change the target framework of the project to .NET 10 (`net10.0-windows` for WinForms and WPF, `net10.0` for
Avalonia) or to .NET Framework 4.8 (`net48`). See [Installation](../guide/installation.md#which-framework).

### A package rebuilt with the same version stays old

**Symptom**: You built the packages from source again and put them into the folder, but your changes do not show
up.

**Cause**: NuGet keeps every package it has fetched on the PC and reuses the stored copy when the version number is
the same.

**Fix**: Delete the folders `calendarui.core`, `calendarui.winforms` and so on inside
`%USERPROFILE%\.nuget\packages`, and build again.

## Display

### Nothing is shown in Avalonia

**Symptom**: In Avalonia there is no error, but the place of the calendar stays empty.

**Cause**: `App.axaml` does not load the style of the calendar. In Avalonia, the application has to load the look
(the template) of the control.

**Fix**: Add the `StyleInclude` to `Application.Styles` in `App.axaml`.

```xml
<!-- App.axaml -->
<Application.Styles>
  <FluentTheme />
  <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
</Application.Styles>
```

WinForms and WPF do not need this.

### Events are not shown

**Causes and fixes**:

- **`Start` is not set.** An `EventInput` without `Start` is ignored.
- **The event is outside the displayed period.** Go to a period that contains the day, with the previous and next
  buttons or with `GotoDate`.
- **In WinForms the events are set somewhere other than `CalendarEvents`.** See "Events cannot be assigned in
  WinForms" below.
- **In a resource view (since v1.4) the event has no `ResourceIds`.** A resource view shows only the events that
  belong to one of the displayed resources ([Tutorial: Resources](../tutorial/07-resources.md)).

### Changing the list of events does not change the display

**Symptom**: You call `Add` on the `List<EventInput>` you gave to `Events` (`CalendarEvents` in WinForms), but the
event does not appear.

**Cause**: The calendar reads the list when it is assigned to the property. A `List<T>` does not report changes,
so a later `Add` or `Remove` never reaches the calendar.

**Fix**: One of these two.

- Give it an `ObservableCollection<EventInput>`. Adding, removing and replacing items shows up immediately.

  ```csharp
  var events = new ObservableCollection<EventInput>();
  calendar.Events = events;          // WinForms: calendar.CalendarEvents = events;

  events.Add(new EventInput { Id = "1", Title = "Meeting", Start = DateTime.Today.AddHours(10), End = DateTime.Today.AddHours(11) });
  ```

- Assign a new list (another instance) after every change.

  ```csharp
  list.Add(new EventInput { Id = "2", Title = "Lunch", Start = DateTime.Today.AddHours(12), End = DateTime.Today.AddHours(13) });
  calendar.Events = list.ToArray();  // WinForms: calendar.CalendarEvents = list.ToArray();
  ```

  In Avalonia and WPF, assigning the same instance again does nothing. Always pass a new array or list.

Changing a property (such as `Title`) of an `EventInput` that is inside the `ObservableCollection` does not change
the display either. Replace it with a new `EventInput`, or use `UpdateEvent`
([Methods](../reference/methods.md#updateevent)).

### Times are shown shifted

**Symptom**: An event appears some hours away from where it should be — nine hours in Japan, for example.

**Cause**: The calendar treats dates as **wall-clock times** — exactly the date and time you want on screen — and
does no time zone calculation. There is one exception: a `DateTime` whose `Kind` is `DateTimeKind.Utc` is converted
to the local time of the PC first. If you pass `DateTime.UtcNow`, or UTC values read from a database or from JSON,
they look shifted by the difference to local time. Text with `Z` or an offset such as `+09:00` given to
`EventInput.FromIso` is converted to the local time of the PC in the same way.

**Fix**: Convert to the time zone you want to show yourself, and pass that value.

```csharp
// Show a value stored in UTC in Japan time
DateTime utc = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc);
TimeZoneInfo tokyo = TimeZoneInfo.FindSystemTimeZoneById("Tokyo Standard Time");
DateTime wall = TimeZoneInfo.ConvertTimeFromUtc(utc, tokyo);   // December 10, 2026 9:00

var input = new EventInput { Id = "1", Title = "Meeting", Start = wall, End = wall.AddHours(1) };
```

The dates you get from the calendar (`e.Event.Start`, `e.Date` of `DateClick` ...) are wall-clock times too; their
`Kind` is `Unspecified`.

### An all-day event is one day short

**Symptom**: An all-day event meant for December 10 to 12 is shown only until the 11th.

**Cause**: The `End` of an all-day event is exclusive: that day is not part of the event.

**Fix**: Set `End` to the day after the last day.

```csharp
// Three days: December 10, 11 and 12
var trip = new EventInput
{
    Id = "3", Title = "Business trip", AllDay = true,
    Start = new DateTime(2026, 12, 10), End = new DateTime(2026, 12, 13),
};
```

An all-day event without `End` covers the one day of `Start`.

### Two toolbar buttons have the same text

**Symptom**: With `timeGridWeek` and `listWeek` in `HeaderToolbar`, there are two buttons that say "Week".

**Cause**: The default text of a view button is the name of the period of the view (day, week, month, year). Views
with the same period get the same text.

**Fix**: Give the buttons texts with `ButtonText`. It is not a property of the control, so set it with
`Engine.SetOption`.

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string>
{
    ["listWeek"] = "List",
});
```

### Buttons and weekdays are in the wrong language

**Cause**: By default the texts and date formats follow the regional settings of the PC (the current culture). The
texts are built in for Japanese and English; every culture other than Japanese gets English.

**Fix**: Set `Culture`.

```csharp
calendar.Culture = CultureInfo.GetCultureInfo("en-US");
```

In XAML (Avalonia, WPF) you can write `Culture="en-US"`. More in [Locale](../examples/locale.md).

### WinForms looks different on .NET 10 and .NET Framework

**Symptom**: The same WinForms code shows the calendar with a slightly different font, and so slightly different
sizes, in a .NET 10 application and in a .NET Framework 4.8 application.

**Cause**: The calendar draws its text with the `Font` of the control, which comes from the form. In .NET 10 the
default font of forms is Segoe UI 9pt; a .NET Framework application on a Japanese PC uses an older default font
(MS UI Gothic). With the same font the calendar draws the same on both.

**Fix**: Set `Font` on the form or on the control, for example `Font = new Font("Segoe UI", 9f);` in the constructor
of the form.

## Code

### Events cannot be assigned in WinForms

**Symptom**: In WinForms, `calendar.Events = ...` is a compile error.

**Cause**: A WinForms `Control` already has a member called `Events`, for another purpose. In WinForms the property
for the events is therefore called `CalendarEvents`.

**Fix**:

```csharp
calendar.CalendarEvents = events;   // Avalonia, WPF: calendar.Events = events;
```

### WinForms has no Select notification

**Cause**: The notification for a finished selection is called `Select` in Avalonia and WPF, and `DatesSelected` in
WinForms (because of the `Control.Select()` method).

**Fix**:

```csharp
calendar.Selectable = true;
calendar.DatesSelected += (sender, e) => MessageBox.Show(e.Start + " - " + e.End);
```

All differing names are listed in [Differences between the UIs](ui-differences.md).

### The option you want is not a property of the control

**Cause**: Only the most used options are properties of the controls.

**Fix**: Set the other options through the `Engine` of the control: `SetOption` for one option, `SetOptions` for
several at once.

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string> { ["today"] = "Now" });

calendar.Engine.SetOptions(o =>
{
    o.HiddenDays = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday };   // do not show weekends
    o.DisplayEventEnd = false;                                       // do not show the end time of events
});
```

The options are listed in [Options](../options/index.md).

### Events cannot be dragged, or a range cannot be selected

**Cause**: Moving and resizing by dragging (`Editable`) and selecting a range (`Selectable`) are off by default.

**Fix**:

```csharp
calendar.Editable = true;     // move events and change their length
calendar.Selectable = true;   // select days and time ranges
```

More in [Tutorial: Moving and resizing](../tutorial/04-editing.md).

### The exception "Unknown view"

**Symptom**: Setting `View` throws `InvalidOperationException: Unknown view '...'`.

**Cause**: There is no view with that name. Either the name is misspelled (names are case-sensitive), or the view
does not exist yet in the version of the package you use. The timelines (`timelineWeek` ...) and the resource views
(`resourceTimeGridDay` ...) exist since v1.4.

**Fix**: Check the name in [View](../reference/view-object.md). To use a newer view, update to a package of that
version or later ([Installation](../guide/installation.md)).

### FormatException for a HeaderToolbar text

**Cause**: The text of `HeaderToolbar` has the form "start | center | end". `|` can separate at most three
sections; with three or more `|` an exception is thrown.

**Fix**: Use at most two `|`. To leave the center empty, write it empty: `prev,next today | | dayGridMonth,timeGridWeek`.

## Designers

### The control is not in the WinForms Toolbox

**Causes and fixes**:

- **The project has not been built since the package was added.** Build the project, then open the form designer
  again.
- **It is still missing.** Right-click the Toolbox, choose "Choose Items...", then ".NET Framework Components" and
  "Browse...", and select `CalendarUI.WinForms.dll` ([Designer support](designer.md)).

You can also do without the Toolbox: create a `new EventCalendarControl()` in code and add it to the form
([Quick start: WinForms](../guide/winforms.md)).

### The "Calendar" menu is missing in the WPF designer

**Causes and fixes**:

- **The package is older than 1.4.0.** The "Calendar" menu was added in v1.3, and the first package that contains
  it is 1.4.0.
- **"New WPF XAML Designer for .NET Framework" is switched on.** The designer of that setting does not show the
  "Calendar" menu. Setting things in the Properties window works.
- **The project targets .NET 10.** The "Calendar" menu is available in .NET Framework projects only. Setting things
  in the Properties window works ([Designer support](designer.md#net-10-projects)).

Without the menu you can make the same settings by writing the XAML attributes (`View="timeGridWeek"` ...)
yourself ([Designer support](designer.md)).

## Related pages

- [Installation](../guide/installation.md)
- [Differences between the UIs](ui-differences.md)
- [Designer support](designer.md)
