# About the tutorial

This tutorial teaches CalendarUI step by step. You start with a window that shows three events and finish with a small
team schedule: several views, appointments you can create, drag and resize, your own data behind the calendar, loading
on demand, one column per person, and your own colors and texts.

Every step adds a few lines to the code of the step before it. You can stop after any step and have a working
application.

## What you will build

| Step | You add | You learn |
|---|---|---|
| [1. Show events](01-events.md) | Three events in a month view | `EventInput`, timed and all-day events, colors |
| [2. Views and the toolbar](02-views.md) | A week view and buttons to switch views | `View`, `HeaderToolbar`, moving between dates, a few view options |
| [3. React to clicks](03-clicks.md) | Details of the clicked event, a new event on the clicked date | The `EventClick` and `DateClick` notifications, `AddEvent` |
| [4. Drag, resize and select](04-editing.md) | Moving and resizing with the mouse, creating an event from a selection | `Editable`, `Selectable`, `EventDrop`, `EventResize`, `Revert()` |
| [5. Keep your data in sync](05-data.md) | Your own `Appointment` class behind the calendar | `Id`, `ExtendedProps`, `ObservableCollection`, writing changes back |
| [6. Load events on demand](06-loading.md) | Loading only the visible range | Event sources, `LazyFetching`, refetching, `DatesSet` |
| [7. Resources](07-resources.md) | One column or row per person | `ResourceInput`, `ResourceIds`, resource views, dragging between resources |
| [8. Theme and language](08-appearance.md) | Your own colors, language and texts | `CalendarTheme`, `Culture`, `ButtonText`, date formats |

Steps 1 to 4 need about ten minutes each. Steps 5 and 6 are the ones to read carefully: they show how the calendar and
your own data fit together.

## What you need

You need the project from the quick start of your UI: [Avalonia](../guide/avalonia.md), [WinForms](../guide/winforms.md)
or [WPF](../guide/wpf.md). Any project works that has:

- the CalendarUI package of your UI installed ([Installation](../guide/installation.md)),
- one window or form with one calendar control named `calendar`,
- a constructor that calls `InitializeComponent()`.

The tutorial starts from this window. If you bring the project from the quick start, remove the events and the other
settings of the quick start so that it looks like this:

::: code-group

```xml [Avalonia (.axaml)]
<!-- MainWindow.axaml -->
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
        x:Class="CalendarSample.MainWindow"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="calendar" Margin="16" />
</Window>
```

```xml [WPF (.xaml)]
<!-- MainWindow.xaml -->
<Window x:Class="CalendarSample.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="urn:calendarui-wpf"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="calendar" Margin="16" />
</Window>
```

:::

In WinForms, put an `EventCalendarControl` on the form with the designer, name it `calendar` and set `Dock` to `Fill`.

The code file of the window is the same for the three UIs, except for the base class:

::: code-group

```csharp [Avalonia]
using System;
using Avalonia.Controls;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // The code of the tutorial goes here
    }
}
```

```csharp [WinForms]
using System;
using System.Windows.Forms;
using CalendarUI;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();

        // The code of the tutorial goes here
    }
}
```

```csharp [WPF]
using System;
using System.Windows;
using CalendarUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // The code of the tutorial goes here
    }
}
```

:::

::: tip WinForms without the designer
If you wrote the form by hand, as the quick start does, there is no `InitializeComponent()`. Create the control in the
constructor instead, and write the code of the tutorial below these lines:

```csharp
using System.Windows.Forms;
using CalendarUI;
using CalendarUI.WinForms;

public class MainForm : Form
{
    private readonly EventCalendarControl calendar;

    public MainForm()
    {
        calendar = new EventCalendarControl { Dock = DockStyle.Fill };
        Controls.Add(calendar);

        // The code of the tutorial goes here
    }
}
```
:::

## How the steps are organised

Every step has the same parts:

1. **What you add** and why.
2. **The changes**, one at a time, each with a short explanation. A change starts from the code at the end of the
   previous step.
3. **Try it**: small variations to see what an option does. They are not part of the application. Undo them before you
   go on.
4. **The complete code so far**, so that you can compare your code or catch up when something went wrong.
5. **What you learned**, and a link to the next step.

## How to read the code

**Three UIs.** The code is the same for Avalonia, WinForms and WPF almost everywhere. Where it differs, you see three
tabs. Choose the tab of your UI:

::: code-group

```csharp [Avalonia]
calendar.Events = events;
```

```csharp [WinForms]
calendar.CalendarEvents = events;
```

```csharp [WPF]
calendar.Events = events;
```

:::

A block without tabs is the same for the three UIs. The tutorial uses only three names that differ:

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| The control | `EventCalendar` | `EventCalendarControl` | `EventCalendar` |
| The list of events | `Events` | `CalendarEvents` | `Events` |
| The notification of a selection | `Select` | `DatesSelected` | `Select` |

All differences are listed in [Differences between the UIs](../more/ui-differences.md).

**Namespaces.** The complete code at the end of a step shows the `using` lines and the class, but not the namespace
around it. Keep the namespace of your project. Types that do not depend on the UI (`EventInput`, `HeaderToolbar`,
`BuiltInViews` ...) are in the namespace `CalendarUI`.

**C# version.** All code compiles with C# 7.3, the default of .NET Framework projects, and with the newer C# of
.NET 10 projects.

**Two words.** An *event* is always an item on the calendar (a meeting, a trip). What .NET calls an event of a
control, such as `EventClick`, is called a *notification* in this documentation, to keep the two apart.

## Start

Go to [1. Show events](01-events.md).
