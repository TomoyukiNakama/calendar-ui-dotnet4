# Designer support

You can place and configure the calendar without writing code: with XAML attributes and the previewer in Avalonia,
with the Windows Forms designer in WinForms, and with the XAML designer in WPF.

The smallest example, as XAML for Avalonia and WPF (in WinForms you set the same items in the property grid):

```xml
<cal:EventCalendar View="timeGridWeek" FirstDay="Monday" CalendarTheme="Dark" Culture="en-US"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00" Editable="True" Selectable="True" />
```

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| Since | v1.1 | v1.1 | v1.3 (the first package that contains it is 1.4.0) |
| Where you set things | XAML attributes (shown in the previewer) | Property grid, smart tag (the small arrow at the top right of the control) | Properties window, XAML attributes, context menu |
| Switching the view at design time | The `View` attribute | Click the toolbar on the design surface, or the smart tag | The `View` attribute, the Properties window, the context menu |

This page describes .NET Framework projects. In .NET 10 projects (since v1.5) some WinForms and WPF extras are
missing; see [.NET 10 projects](#net-10-projects).

## Properties you can set in a designer

The three controls have properties with the same names. The WinForms property grid and the WPF Properties window
show them in these categories:

| Category | Properties |
|---|---|
| Calendar | `View`, `FirstDay`, `DayMaxEvents`, `WeekNumbers`, `Culture`, `HeaderToolbar` |
| Calendar Time Grid | `AllDaySlot`, `SlotDuration`, `SlotHeight`, `SlotMinTime`, `SlotMaxTime`, `ScrollTime`, `NowIndicator`, `SlotEventOverlap`, `AllDayContent` |
| Calendar Timeline (since v1.4) | `SlotWidth` |
| Calendar Interaction | `Editable`, `EventResizableFromStart`, `Selectable`, `UnselectAuto`, `DragScroll`, `Pointer` |
| Calendar Resources (since v1.4) | `DatesAboveResources`, `FilterEventsWithResources`, `FilterResourcesWithEvents`, `ResourcesInitiallyExpanded` |
| Calendar Appearance | `CalendarTheme`, `EventColor`, `EventTextColor`, `SelectBackgroundColor`, `NoEventsContent` |

What each one means, and its default, is in [Options](../options/index.md). The values are written like this:

| Property | How to write it | Example |
|---|---|---|
| `View` | A view name. You can pick from a list, and type a name that is not in it | `timeGridWeek` |
| `HeaderToolbar` | "start \| center \| end". Items separated by a space stand apart; items separated by a comma form one group of buttons | `prev,next today \| title \| dayGridMonth,timeGridWeek` |
| `CalendarTheme` | `Light` or `Dark` | `Dark` |
| `Culture` | A culture name. Empty follows the settings of the PC | `ja-JP` |
| `FirstDay` | The name of a weekday | `Monday` |
| Times (`SlotDuration`, `SlotMinTime` ...) | `hours:minutes:seconds` | `08:00:00` |
| Colors (`EventColor` ...) | Avalonia, WPF: text such as `#RRGGBB`. WinForms: the color picker | `#3788D8` |

These cannot be set in a designer; set them from code:

- The events (`Events` in Avalonia and WPF, `CalendarEvents` in WinForms) and the resources (`CalendarResources`).
  In Avalonia and WPF you can bind them in XAML.
- A theme of your own, other than `Light` and `Dark` ([Theming](theming.md)).
- Options that are not properties of the control, such as `ButtonText` and `EventContent`. Use
  `Engine.SetOption` ([Methods](../reference/methods.md#setoption)).

## Avalonia

### Setting properties in XAML

All properties of the table above can be written as XAML attributes. They can also be set by styles and bindings.

```xml
<!-- MainWindow.axaml -->
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
        x:Class="CalendarSample.MainWindow"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="Calendar"
                     View="timeGridWeek"
                     FirstDay="Monday"
                     HeaderToolbar="title | dayGridMonth,timeGridWeek | today prev,next"
                     CalendarTheme="Dark"
                     Culture="en-US"
                     SlotDuration="00:15:00"
                     SlotMinTime="08:00:00"
                     SlotMaxTime="20:00:00"
                     SlotHeight="30"
                     AllDaySlot="False"
                     NowIndicator="True"
                     Editable="True"
                     Selectable="True"
                     EventColor="#FF0000"
                     NoEventsContent="Nothing planned" />
</Window>
```

### The previewer

The Avalonia previewer (the Avalonia extension of Visual Studio or Rider) shows the calendar with the settings
written in XAML.

- Build the project once before you open the previewer.
- Without the `StyleInclude` in `App.axaml` (see [Quick start: Avalonia](../guide/avalonia.md)) nothing is shown, in
  the previewer and at run time alike.
- The previewer only displays. You cannot press toolbar buttons or drag events in it.

## WinForms

### Placing the control on a form

1. Add `CalendarUI.WinForms` to the project as described in [Installation](../guide/installation.md), and build the
   project.
2. Open the form in the designer.
3. Drag `EventCalendarControl` from the Toolbox onto the form. Its icon is the same picture as the standard
   `MonthCalendar`.
4. When it is dropped, the smart tag (see below) opens at the top right of the control.

If `EventCalendarControl` is not in the Toolbox, add it:

1. Right-click inside the Toolbox and choose "Choose Items...".
2. On the ".NET Framework Components" tab, press "Browse...".
3. Select the `CalendarUI.WinForms.dll` your project references (after a build it is in the output folder
   `bin\Debug`).
4. Make sure `EventCalendarControl` is checked in the list and press "OK".

### The property grid

Select the calendar on the form. The property grid shows the properties of the table above in the categories that
start with "Calendar".

- `HeaderToolbar` can be typed as one line ("start | center | end"). Expand it with the arrow on its left to edit
  `Start`, `Center` and `End` separately.
- `View` and `CalendarTheme` have drop-down lists. For `View` you can also type a name that is not in the list.
- Color properties use the color picker. "Reset" in the context menu of a property puts the default color back.
- Properties that still have their default are not written to the generated code (`*.Designer.cs`).
- A double-click on the calendar creates a handler for `DatesSet`, the notification for a change of the displayed
  dates. Handlers for `EventClick` and the others are created from the events list of the property grid (the
  lightning button).

### The smart tag

A selected calendar shows a small arrow at its top right. Pressing it opens a panel with the most used settings.

| Item | What it does |
|---|---|
| View | The view to show |
| First day | The first day of the week |
| Theme | `Light` / `Dark` |
| Editable | Lets the user move events and change their length by dragging |
| Selectable | Lets the user select days and times by dragging |
| Previous / Next / Today (under "Preview (not saved)") | Moves the dates shown on the design surface |

The first five change properties: they are saved and can be undone. Previous / Next / Today are only for looking
around at design time and are not saved. The same three are in the context menu of the calendar.

### Clicking the toolbar at design time

The toolbar of the calendar on the design surface can be clicked directly.

- **A view button** ("Month", "Week" ...) changes the `View` property. The change is saved and can be undone.
- **Previous, next and "Today"** move the dates shown on the design surface. This is for looking only and is not
  saved.
- A click anywhere else selects or moves the control as usual.

Events are not shown on the design surface. Set `CalendarEvents` from code and run the application to see them.

## WPF

### Setting properties in XAML

All properties of the table above can be written as XAML attributes, in the same way as in Avalonia.

```xml
<!-- MainWindow.xaml -->
<Window x:Class="CalendarSample.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="urn:calendarui-wpf"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="Calendar"
                     View="timeGridWeek" FirstDay="Monday"
                     HeaderToolbar="title | dayGridMonth,timeGridWeek | today prev,next"
                     CalendarTheme="Dark" Culture="en-US"
                     SlotDuration="00:15:00" SlotMinTime="08:00:00" SlotMaxTime="20:00:00" SlotHeight="30"
                     AllDaySlot="False" NowIndicator="True" Editable="True" Selectable="True"
                     EventColor="#FF0000" NoEventsContent="Nothing planned" />
</Window>
```

`View` also changes when the user presses a view button of the toolbar. A binding such as
`View="{Binding SelectedView}"` is two-way by default.

### The Properties window

When you select the calendar in the XAML designer of Visual Studio, the Properties window shows the properties in
the categories of the table above. `View` offers the view names and `CalendarTheme` offers `Light` / `Dark`. The
properties have descriptions (in English).

### The "Calendar" context menu

Since v1.3. A right-click on the calendar on the design surface shows a "Calendar" menu. It is the counterpart of
the WinForms smart tag.

| Menu | What it does |
|---|---|
| Calendar ▸ View | Chooses the view. It is written to the `View` attribute in XAML. The current value is checked |
| Calendar ▸ Theme | Chooses `Light` / `Dark`. It is written to the `CalendarTheme` attribute in XAML |
| Calendar ▸ Preview (not saved) | Previous / Next / Today. Only moves the dates shown on the design surface; the XAML does not change |

Changes of View and Theme can be undone.

Unlike in WinForms, the toolbar buttons on the design surface cannot be pressed (a click selects the element). Use
this menu instead.

### The Toolbox

Since v1.3. The Toolbox shows `EventCalendar` with a calendar icon. The parts the calendar uses internally, such
as the toolbar, are not listed. If it is missing, add `CalendarUI.Wpf.dll` on the "WPF Components" tab of
"Choose Items...", or write the XAML by hand as in [Quick start: WPF](../guide/wpf.md).

### Notes

- The "Calendar" menu and the Toolbox icon come from a design-time part inside the package. With the
  `CalendarUI.Wpf` package 1.4.0 or later there is nothing more to install.
- With the Visual Studio option "New WPF XAML Designer for .NET Framework" switched on, the "Calendar" menu does not
  appear. The categories, descriptions and value lists of the Properties window work in that designer too.
- The design-time part is used in .NET Framework projects only; see [.NET 10 projects](#net-10-projects).

## .NET 10 projects

Since v1.5 the controls can be used in .NET 10 projects. The properties, their categories and descriptions are the
same, but the designers of Visual Studio offer less there:

- **WinForms**: you can drop the control on a form and set its properties in the property grid. The smart tag and
  the Previous / Next / Today commands are confirmed in .NET Framework projects; in .NET 10 projects they may not
  appear. Set the properties in the property grid instead.
- **WPF**: the control is shown in the XAML designer, and its properties can be set in the Properties window and as
  XAML attributes. The design-time part (`CalendarUI.Wpf.Design.dll`) is included for .NET Framework only, so the
  "Calendar" context menu and the Toolbox entry with the calendar icon are not available. Set `View` and
  `CalendarTheme` in the Properties window or in XAML instead.

The controls themselves behave the same at run time on both frameworks.

## Related pages

- [Options](../options/index.md): what the properties mean, and their defaults
- [View](../reference/view-object.md): the view names
- [Toolbar buttons](../examples/toolbar-buttons.md): how `HeaderToolbar` is written
- [Theming](theming.md)
- [Differences between the UIs](ui-differences.md)
- [Troubleshooting](troubleshooting.md)
