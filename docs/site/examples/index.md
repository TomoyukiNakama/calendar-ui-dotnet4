# All examples

Each example is a short recipe for one task: what it shows, the code, how it works, and what to try next.
The examples do not build on each other, so you can read them in any order.

## How to use the examples

- Start from the project of a quick start ([Avalonia](../guide/avalonia.md), [WinForms](../guide/winforms.md),
  [WPF](../guide/wpf.md)). Paste the code into the constructor of the window or form, after the calendar has been created.
- In the code, `calendar` is the calendar control: `EventCalendar` in Avalonia and WPF, `EventCalendarControl` in WinForms.
- The code needs `using System;` and `using CalendarUI;`. An example says so when it needs more.
- When the code is the same for the three UIs, it is shown once. When it differs, there is one tab per UI.
- Most examples add their events with `AddEvent`, because it has the same name in the three UIs.

## Views

| Example | What it shows |
|---|---|
| [Month view](month-view.md) | A month of day cells, with "+N more" for busy days |
| [Week view](week-view.md) | A week as a time grid, limited to the working hours |
| [Day view](day-view.md) | One day in 15-minute slots, with the current time marked |
| [List view](list-view.md) | The events of a period as a list, and a text for empty periods |
| [Timeline](timeline.md) | Time running from left to right, without resources (since v1.4) |
| [Custom view](custom-view.md) | Your own view: a built-in view with another duration and other options |
| [Toolbar buttons](toolbar-buttons.md) | Arranging the toolbar, renaming buttons and adding your own |
| [Valid range](valid-range.md) | Limiting the dates the user can go to |
| [Week numbers](week-numbers.md) | Showing week numbers and changing their text |
| [Highlighted dates](highlighted-dates.md) | Marking holidays and other special days |

## Events

| Example | What it shows |
|---|---|
| [Event colors](event-colors.md) | Colors per event and the default color |
| [Background events](background-events.md) | Events drawn as a colored background |
| [Event sources](event-sources.md) | Loading the events of the period that is shown |
| [Filter and order events](event-filter.md) | Hiding events and changing their order |
| [Custom event content](custom-event-content.md) | Changing the text of events, or drawing them yourself |

## Interaction

| Example | What it shows |
|---|---|
| [Click events](click-events.md) | Reacting to clicks on events and dates |
| [Select to create](select-to-create.md) | Selecting a range to create an event |
| [Drag and resize](drag-and-resize.md) | Moving events and changing their length with the mouse |
| [Drag constraints](drag-constraints.md) | Limiting where events can be moved |
| [Confirm and revert](confirm-and-revert.md) | Asking the user and undoing a change |

## Resources

Resources (rooms, people, machines ...) are available since v1.4.

| Example | What it shows |
|---|---|
| [Resource columns](resource-columns.md) | A time grid with one column per resource |
| [Resource timeline](resource-timeline.md) | A timeline with one row per resource |
| [Nested resources](nested-resources.md) | Resources with children that can be expanded and collapsed |
| [Drag between resources](drag-between-resources.md) | Moving an event to another resource |
| [Filter resources](filter-resources.md) | Hiding resources without events, and events without resources |

## Appearance

| Example | What it shows |
|---|---|
| [Dark and custom themes](dark-theme.md) | The dark theme, your own colors, and matching the window |
| [Locale](locale.md) | Japanese and English texts, other languages, the first day of the week |
| [Date formats](date-formats.md) | Changing how the title, headings and times are written |

## See also

- [Tutorial](../tutorial/index.md): the same topics, step by step in one application
- [Setting options](../options/index.md): the ways to set an option, and all options
