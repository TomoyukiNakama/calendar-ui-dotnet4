# CalendarUI.Avalonia

**日本語の説明: [クイック スタート](https://tomoyukinakama.github.io/calendar-ui-dotnet4/ja/guide/avalonia)、[ドキュメント](https://tomoyukinakama.github.io/calendar-ui-dotnet4/ja/guide/)、[README](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/README.ja.md)**

An event calendar (scheduler) control for **Avalonia UI 11.3** on **.NET Framework 4.8** and **.NET 10**. The control is `EventCalendar`. The same calendar exists for [WinForms](https://www.nuget.org/packages/CalendarUI.WinForms) and [WPF](https://www.nuget.org/packages/CalendarUI.Wpf).

- Month, week, day, list and timeline views, and views with a column or a row per resource (meeting room, person ...)
- Moving and resizing events by dragging, and selecting a range of days or times
- A light and a dark theme, and colors of your own
- English and Japanese built in

| Month (`dayGridMonth`) | Week (`timeGridWeek`) |
|---|---|
| ![Month](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/month-view.png) | ![Week](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/week-view.png) |
| **A column per resource** (`resourceTimeGridDay`) | **List** (`listWeek`) |
| ![A column per resource](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/resource-columns.png) | ![List](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/list-view.png) |
| **A row per resource** (`resourceTimelineDay`) | **Timeline** (`timelineDay`) |
| ![A row per resource](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/resource-timeline.png) | ![Timeline](https://raw.githubusercontent.com/TomoyukiNakama/calendar-ui-dotnet4/master/docs/site/public/images/en/timeline.png) |

The pictures show the WinForms control; the Avalonia control has the same views.

## Installation

```
dotnet add package CalendarUI.Avalonia
```

Or search for `CalendarUI.Avalonia` in "Manage NuGet Packages" in Visual Studio.

- The project must target .NET Framework 4.8 or .NET 10 (`net10.0`), and use Avalonia **11.3.x** on both. Avalonia 12 and later
  are not supported. .NET 8 and 9 are not supported.
- `CalendarUI.Core` comes in automatically.

## Getting started

Load the style of the calendar in `App.axaml`. **Without this line the calendar shows nothing.**

```xml
<!-- App.axaml -->
<Application.Styles>
  <FluentTheme />
  <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
</Application.Styles>
```

Put the calendar in a window:

```xml
<!-- MainWindow.axaml -->
<Window xmlns="https://github.com/avaloniaui"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
        x:Class="CalendarSample.MainWindow"
        Title="CalendarSample" Width="1000" Height="700">
  <cal:EventCalendar x:Name="calendar" Margin="16" View="dayGridMonth"
                     HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
</Window>
```

```csharp
// MainWindow.axaml.cs
using System;
using Avalonia.Controls;
using CalendarUI;

namespace CalendarSample
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DateTime today = DateTime.Today;
            calendar.Events = new[]
            {
                new EventInput { Id = "1", Title = "Meeting", Start = today.AddHours(10), End = today.AddHours(11) },
                new EventInput { Id = "2", Title = "Business trip", Start = today.AddDays(2), End = today.AddDays(4), AllDay = true },
            };
            calendar.EventClick += (sender, e) => Title = "Clicked: " + e.Event.Title;
        }
    }
}
```

Set `Events` to an `ObservableCollection<EventInput>`, and the calendar follows the changes of the collection.

The [quick start](https://tomoyukinakama.github.io/calendar-ui-dotnet4/guide/avalonia) builds a complete application step by step.

## Common settings

| Property | Meaning |
|---|---|
| `View` | The view shown, such as `dayGridMonth`, `timeGridWeek`, `listWeek` or `timelineDay` |
| `Editable` | Events can be moved and resized by dragging (`EventDrop`, `EventResize`) |
| `Selectable` | A range can be selected by dragging (`Select`) |
| `CalendarTheme` | The colors: `CalendarTheme.Light`, `CalendarTheme.Dark` or a theme of your own |
| `CalendarResources` | The rooms, people ... of the resource views |

All settings are in [Options](https://tomoyukinakama.github.io/calendar-ui-dotnet4/options/).

## Designer

The options can be written as XAML attributes, and the previewer shows the calendar with them. See [Designer support](https://tomoyukinakama.github.io/calendar-ui-dotnet4/more/designer).

## Documentation

[Tutorial](https://tomoyukinakama.github.io/calendar-ui-dotnet4/tutorial/), [Examples](https://tomoyukinakama.github.io/calendar-ui-dotnet4/examples/), [Options](https://tomoyukinakama.github.io/calendar-ui-dotnet4/options/), [Troubleshooting](https://tomoyukinakama.github.io/calendar-ui-dotnet4/more/troubleshooting),
[Changelog](https://tomoyukinakama.github.io/calendar-ui-dotnet4/more/changelog)

## License

[MIT](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/LICENSE). The API and the look are modeled on [EventCalendar](https://github.com/vkurko/calendar) (MIT); its
license notice is in [THIRD-PARTY-NOTICES.md](https://github.com/TomoyukiNakama/calendar-ui-dotnet4/blob/master/THIRD-PARTY-NOTICES.md), which is included in the package.
