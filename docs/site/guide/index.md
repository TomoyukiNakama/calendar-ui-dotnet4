# What is CalendarUI

CalendarUI is a set of controls that show an event calendar (a schedule) in a .NET Framework 4.8 or .NET 10 desktop
application.
There is one control for each of three UI frameworks: Avalonia, WinForms and WPF. They share the same options,
methods and data types, so most code is the same whichever UI you use.

![The month view with events](/images/en/month-view.png)

## The packages

| Your UI | Package to add | Control | Namespace |
|---|---|---|---|
| Avalonia | `CalendarUI.Avalonia` | `EventCalendar` | `CalendarUI.Avalonia` |
| WinForms | `CalendarUI.WinForms` | `EventCalendarControl` | `CalendarUI.WinForms` |
| WPF | `CalendarUI.Wpf` (since v1.2) | `EventCalendar` | `CalendarUI.Wpf` |

Choose the package that matches the UI framework of your application. You add only that one package to your project.

All three depend on a fourth package, `CalendarUI.Core`, which comes in automatically. It holds everything that does
not depend on a UI: the event and option types (`EventInput`, `HeaderToolbar`, `CalendarTheme` ...) in the namespace
`CalendarUI`, the date calculations and the logic of dragging and selecting.

## Requirements

- A **.NET Framework 4.8** or **.NET 10** project on Windows (.NET 10 since v1.5). The same packages serve both;
  [Installation](installation.md#which-framework) shows which project to create. .NET 8 and .NET 9 are not supported.
- For the Avalonia package: **Avalonia 11.3.x**, also on .NET 10. Avalonia 12 and later do not support .NET Framework,
  and CalendarUI does not support them on .NET 10 yet.
- The WinForms and WPF packages need nothing else.

The packages are on [nuget.org](https://www.nuget.org/packages?q=CalendarUI). [Installation](installation.md) shows
how to add them to your project.

## What it can do

**Views**

| Kind | View names | Shows |
|---|---|---|
| Day grid | `dayGridMonth`, `dayGridWeek`, `dayGridDay` | One cell per day; events are stacked inside the cell |
| Time grid | `timeGridWeek`, `timeGridDay` | One column per day with the time running down, and an all-day row on top |
| List | `listDay`, `listWeek`, `listMonth`, `listYear` | The events of the period as a list under day headings |
| Timeline (since v1.4) | `timelineDay`, `timelineWeek`, `timelineMonth`, `timelineYear` | Time running from left to right; events are horizontal bars |
| Resource time grid (since v1.4) | `resourceTimeGridDay`, `resourceTimeGridWeek` | A time grid with one column per resource (room, person ...) |
| Resource timeline (since v1.4) | `resourceTimelineDay`, `resourceTimelineWeek`, `resourceTimelineMonth`, `resourceTimelineYear` | A timeline with one row per resource |

You can also define your own view from a built-in one, for example a time grid of four days.

**Features**

- A toolbar with a title, navigation buttons, view buttons and your own buttons. You decide what goes where.
- Events from an array, a list or an `ObservableCollection`, or loaded on demand for the period on screen.
- All-day events, timed events and background events; a color per event.
- Notifications for clicks on events and dates.
- Moving events by dragging, changing their length, and selecting a range of dates or times, with rules that
  restrict where this is allowed and a way to revert a change.
- Resources: events split by room, person or anything else, with nested resources in the resource timeline (since v1.4).
- "+N more" for days with too many events, a line for the current time, week numbers, highlighted dates, a range of
  dates the user cannot leave.
- Light and dark themes and your own colors; texts in English and Japanese built in; date formats that follow the culture.
- Drawing an event yourself.
- Designer support: the Properties window in WinForms and WPF, XAML attributes in Avalonia and WPF.

## Relation to the JavaScript EventCalendar

CalendarUI is a port of the JavaScript library [EventCalendar](https://github.com/vkurko/calendar) to .NET.
Its API is modelled on that library: the same views, the same options and the same callbacks, with names written
in the .NET way.

| EventCalendar (JavaScript) | CalendarUI |
|---|---|
| Option `slotDuration` | Property `SlotDuration` |
| Method `getEventById()` | Method `GetEventById()` |
| Callback `eventClick` | Notification (.NET event) `EventClick` |
| View name `'timeGridWeek'` | The same string, `"timeGridWeek"`, or the constant `BuiltInViews.TimeGridWeek` |

You do not need to know the JavaScript library to use CalendarUI. If you do know it, most of what you know carries
over. Not everything of the JavaScript library exists here; this documentation describes only what CalendarUI has.

## How this documentation is organised

| Section | What it is for |
|---|---|
| Getting started | Installing the package and showing a first calendar |
| Tutorial | Eight short steps that build on each other, from showing events to themes |
| Examples | One page per task ("Select to create", "Dark and custom themes" ...), each with complete code |
| Options, Methods and notifications, Objects | The reference: every setting, method, notification and type |
| More | Theming, the designer, differences between the UIs, troubleshooting, changelog |

### Suggested reading order

1. [Installation](installation.md) — get the packages and add one to a project.
2. The quick start for your UI — [Avalonia](avalonia.md), [WinForms](winforms.md) or [WPF](wpf.md): from an empty
   project to a calendar that shows events and reacts to a click.
3. The [tutorial](../tutorial/index.md) — it continues with the project you made in the quick start.
4. The [examples](../examples/index.md) — look up the task you have in front of you.
5. The [options reference](../options/index.md) — when you need the exact name, type or default value of a setting.

## Conventions

**Event and notification.** In this documentation an *event* is always an item on the calendar: a meeting, a trip
(`EventInput` when you pass it in, `CalendarEvent` when you get it back). The .NET events of the controls, such as
`EventClick` or `DatesSet`, are called *notifications* to keep the two apart.

**Dates are wall-clock times.** A `DateTime` is shown with exactly the year, month, day, hour and minute it holds.
Nothing is converted between time zones. The exception: values with `Kind=Utc`, and ISO strings ending in `Z` or
an offset, are converted to the local time of the PC.

**Three UIs.** When the code is the same for the three UIs it is shown once, with a variable named `calendar` that
stands for your control. When it differs, the three variants are shown in tabs, in the order Avalonia, WinForms, WPF.
A few names differ, for example the property that takes the events: `Events` in Avalonia and WPF, `CalendarEvents`
in WinForms. [Differences between the UIs](../more/ui-differences.md) lists them all.

**C# 7.3.** .NET Framework projects use C# 7.3 by default, so every C# example compiles with C# 7.3. They compile in
.NET 10 projects too, which use a newer C#.
Where a newer C# offers a shorter way, it is mentioned in one line.

**Version notes.** A feature added after version 1.0 carries a note such as "since v1.4". Without a note, the
feature exists since v1.0. The [changelog](../more/changelog.md) lists the versions.

**IntelliSense.** Every public type and member has a description (in English) that Visual Studio shows as you type.
