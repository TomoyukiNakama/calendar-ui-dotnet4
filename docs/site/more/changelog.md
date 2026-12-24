# Changelog

What changed in each version of CalendarUI, newest first.

Packages are on [nuget.org](https://www.nuget.org/packages?q=CalendarUI) since 1.4.1. The earlier ones are on
[GitHub Releases](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/releases). Not every version was published as
packages:

| Version | Packages | Date | Main content |
|---|---|---|---|
| 1.5.0 | 1.5.0 | Not released yet | .NET 10 support |
| 1.4.4 | 1.4.4 | 2026-12-19 | A README for each package |
| 1.4.3 | 1.4.3 | 2026-12-19 | Screenshots in the README |
| 1.4.2 | 1.4.2 | 2026-12-19 | README in English |
| 1.4.1 | 1.4.1 | 2026-12-19 | First version on nuget.org |
| 1.4 | 1.4.0 | 2026-12-19 | Resources, timelines, resource timelines, `With...` methods for themes |
| 1.3 | — (included in 1.4.0) | — | Designer support for WPF |
| 1.2 | 1.2.0 | 2026-12-18 | The WPF control |
| 1.1 | 1.1.0 | 2026-12-10 | First packages. Designer support for WinForms and Avalonia |
| 1.0 | — (included in 1.1.0) | — | The basic views, interaction, themes |

All packages of one version belong together: use `CalendarUI.Core` and the UI package with the same version
number. How to install or update is in [Installation](../guide/installation.md).

## 1.5.0

Not released yet.

- .NET 10 support. `CalendarUI.Avalonia`, `CalendarUI.WinForms` and `CalendarUI.Wpf` contain a build for .NET 10
  next to the one for .NET Framework 4.8, and NuGet picks the one that fits the project. The package names and the
  install command are unchanged; `CalendarUI.Core` stays `netstandard2.0`. Applications on .NET 11 use the .NET 10
  build. .NET 8 and .NET 9 are not supported.
- The API and the drawing are the same on .NET Framework 4.8 and .NET 10.
- Avalonia stays 11.3.x, also on .NET 10.
- Designers: the extras of the WPF designer (the "Calendar" menu, the Toolbox icon) are for .NET Framework projects
  only. In .NET 10 projects the WinForms smart tag may not appear.

**Fixes**

- Internal: text widths are measured in the same way on .NET Framework 4.8 and .NET 10, so the layout is the same on
  both.

See [Installation](../guide/installation.md#which-framework) and [Designer support](designer.md#net-10-projects).

## 1.4.4

- Each package has a README of its own. The one of `CalendarUI.Core` says that it contains no control and which package to
  install.
- The controls are the same as in 1.4.3.

## 1.4.3

- The README in the packages shows screenshots of six views. The controls are the same as in 1.4.2.

## 1.4.2

- The README in the packages, which nuget.org shows, is in English. The Japanese one is
  [on GitHub](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/README.ja.md).
- The controls are the same as in 1.4.1.

## 1.4.1

The first version on nuget.org (`CalendarUI.Core`, `CalendarUI.Avalonia`, `CalendarUI.WinForms`, `CalendarUI.Wpf`).
The controls behave as in 1.4.0.

- This documentation site, in English and Japanese, replaces the guide that was in `docs/guide` of the repository.
- Corrected the IntelliSense description of `SlotLabelInterval`: when it is not set and a slot is shorter than an
  hour, every second slot gets a label.

## 1.4

Published as packages 1.4.0 (`CalendarUI.Core`, `CalendarUI.Avalonia`, `CalendarUI.WinForms`, `CalendarUI.Wpf`).

**Resources**

- Events can belong to resources (`EventInput.ResourceIds`), and the controls take a list of resources
  (`CalendarResources`, with `ResourceInput`).
- New views `resourceTimeGridDay` and `resourceTimeGridWeek`: a time grid with a column per resource.
- New options, also as properties of the controls: `DatesAboveResources`, `FilterEventsWithResources`,
  `FilterResourcesWithEvents`.
- A resource can give its events a color (`EventBackgroundColor`, `EventTextColor`).
- Events can be dragged from one resource to another.

**Timelines**

- New views `timelineDay`, `timelineWeek`, `timelineMonth` and `timelineYear`: the time runs from left to right.
- New option `SlotWidth` (a property of the controls) and new format option `MonthHeaderFormat`.

**Resource timelines**

- New views `resourceTimelineDay`, `resourceTimelineWeek`, `resourceTimelineMonth` and `resourceTimelineYear`: a
  timeline with a row per resource.
- Resources can be nested (`ResourceInput.Children`). Rows with children can be expanded and collapsed; the new
  option `ResourcesInitiallyExpanded` and the new notification `ResourceExpandChanged` belong to this.

**Themes**

- `CalendarTheme` has a `With...` method for every color (`WithEventBackground`, `WithTodayBackground` ...), so a
  theme of your own can be made in any version of C#, including C# 7.3.

**Documentation**

- A user guide, and XML documentation comments for the whole public API. The descriptions show up in IntelliSense.

**Fixes**

- WinForms: disposing the control also stops it from following changes of the resource collection.
- Avalonia: setting `CalendarTheme` to `null` now means the light theme.
- A `SlotDuration` of zero or less is treated as 30 minutes.
- With `LazyFetching` off, event sources are asked again only when the displayed range or the list of sources
  changes.
- WPF designer: the timeline view is known to the designer.

See [Tutorial: Resources](../tutorial/07-resources.md), [Timeline](../examples/timeline.md),
[Resource timeline](../examples/resource-timeline.md) and [Theming](theming.md).

## 1.3

Not published on its own. It is part of the packages 1.4.0.

- WPF designer support: a "Calendar" menu in the context menu of the design surface (view, theme, preview
  navigation), an entry with an icon in the Toolbox, and categories and descriptions for the properties in the
  Properties window.

See [Designer support](designer.md).

## 1.2

Published as packages 1.2.0.

- New package `CalendarUI.Wpf`: the calendar as a WPF control (`CalendarUI.Wpf.EventCalendar`, XAML namespace
  `urn:calendarui-wpf`), with the same views, options and notifications as the Avalonia and WinForms controls.

See [Quick start: WPF](../guide/wpf.md).

## 1.1

Published as packages 1.1.0, the first release (`CalendarUI.Core`, `CalendarUI.Avalonia`, `CalendarUI.WinForms`).
It contains everything of 1.0.

- WinForms designer support: the control in the Toolbox, the options in the property grid, a smart tag, and a
  toolbar that can be clicked on the design surface.
- Avalonia: all options of the control can be written as XAML attributes, and the previewer shows them.
- The license is MIT.

See [Designer support](designer.md).

## 1.0

Not published on its own. It is part of the packages 1.1.0.

- Controls for Avalonia 11.3 and WinForms on .NET Framework 4.8, on a shared core.
- Views: `dayGridMonth`, `dayGridWeek`, `dayGridDay`, `timeGridWeek`, `timeGridDay`, `listDay`, `listWeek`,
  `listMonth`, `listYear`, and views of your own with another period.
- A toolbar with the title, navigation and view buttons, and buttons of your own.
- Events from a list, from functions and from several sources; background events; all-day and timed events.
- Interaction: clicking dates and events, moving and resizing events by dragging, selecting a range, with
  constraints and the possibility to revert.
- A light and a dark theme, and themes of your own.
- Texts and date formats for Japanese and English, following the culture.
- The text of events can be replaced (`EventContent`), and events can be drawn by your own code
  (`CustomDrawEvent`).

## Related pages

- [Installation](../guide/installation.md)
- [View](../reference/view-object.md): which view exists since which version
- [Differences between the UIs](ui-differences.md)
