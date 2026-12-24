# Quick start: WPF

Starting from an empty folder, you create a .NET Framework 4.8 WPF application whose window shows a calendar in
month view with three events, and that reacts when an event is clicked. The WPF package (`CalendarUI.Wpf`) exists
since v1.2. A .NET 10 application (since v1.5) is made the same way; the notes marked ".NET 10" show what differs.

Here you write every file by hand, so that nothing is hidden. If you prefer a Visual Studio template, see
"Starting from a Visual Studio template" near the end of this page.

![The calendar of this quick start: month view with three events](/images/en/quick-start.png)

## Before you start

- Windows with the .NET SDK and the .NET Framework 4.8 development tools. The ".NET desktop development" workload
  of Visual Studio 2022 installs both.
- For a .NET 10 application (since v1.5): the .NET 10 SDK instead of the .NET Framework 4.8 development tools.
- An internet connection, to get the packages from nuget.org. [Installation](installation.md) has the details.

## 1. Create the project

1. Create an empty folder named `CalendarSample`.
2. In it, create `CalendarSample.csproj` with this content.

   ```xml
   <!-- CalendarSample.csproj -->
   <Project Sdk="Microsoft.NET.Sdk">
     <PropertyGroup>
       <OutputType>WinExe</OutputType>
       <TargetFramework>net48</TargetFramework>
       <UseWPF>true</UseWPF>
       <RootNamespace>CalendarSample</RootNamespace>
     </PropertyGroup>
   </Project>
   ```

::: tip .NET 10
For a .NET 10 application, write `net10.0-windows` as the target framework. The rest of this page is the same.

```xml
<!-- CalendarSample.csproj (.NET 10) -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
    <RootNamespace>CalendarSample</RootNamespace>
  </PropertyGroup>
</Project>
```
:::

## 2. Add the package

1. Open a command prompt or PowerShell in the `CalendarSample` folder.
2. Run this command.

   ```powershell
   dotnet add package CalendarUI.Wpf
   ```

   A line `<PackageReference Include="CalendarUI.Wpf" Version="..." />` is added to `CalendarSample.csproj`.
   `CalendarUI.Core` comes in automatically.

## 3. Write the application startup

Create the two files every WPF application has. Nothing in them concerns the calendar.

1. Create `App.xaml`.

   ```xml
   <!-- App.xaml -->
   <Application x:Class="CalendarSample.App"
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                StartupUri="MainWindow.xaml" />
   ```

2. Create `App.xaml.cs`.

   ```csharp
   // App.xaml.cs
   using System.Windows;

   namespace CalendarSample
   {
       public partial class App : Application
       {
       }
   }
   ```

The styles of the WPF control are inside the library and are loaded automatically. Unlike with Avalonia, you do
not load anything in `App.xaml`.

## 4. Put the calendar in the window

1. Create `MainWindow.xaml`. The window contains one control: the calendar, named `calendar`.

   ```xml
   <!-- MainWindow.xaml -->
   <Window x:Class="CalendarSample.MainWindow"
           xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           xmlns:cal="urn:calendarui-wpf"
           Title="CalendarSample" Width="1000" Height="700">
     <cal:EventCalendar x:Name="calendar" Margin="16" View="dayGridMonth"
                        HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
   </Window>
   ```

2. Create `MainWindow.xaml.cs`.

   ```csharp
   // MainWindow.xaml.cs
   using System;
   using System.Windows;
   using CalendarUI;

   namespace CalendarSample
   {
       public partial class MainWindow : Window
       {
           public MainWindow()
           {
               InitializeComponent();

               calendar.Events = CreateEvents();

               calendar.EventClick += (sender, e) =>
               {
                   Title = $"Clicked: {e.Event.Title} (starts {e.Event.Start:yyyy-MM-dd HH:mm})";
               };
           }

           private static EventInput[] CreateEvents()
           {
               DateTime today = DateTime.Today;
               return new[]
               {
                   new EventInput
                   {
                       Id = "1", Title = "Meeting",
                       Start = today.AddHours(10), End = today.AddHours(11),
                   },
                   new EventInput
                   {
                       Id = "2", Title = "Lunch",
                       Start = today.AddDays(1).AddHours(12), End = today.AddDays(1).AddHours(13),
                       Color = "#E17055",
                   },
                   new EventInput
                   {
                       Id = "3", Title = "Business trip",
                       Start = today.AddDays(2), End = today.AddDays(4), AllDay = true,
                   },
               };
           }
       }
   }
   ```

You now have five files: `CalendarSample.csproj`, `App.xaml`, `App.xaml.cs`, `MainWindow.xaml` and `MainWindow.xaml.cs`.

## 5. Run it

1. Run this command in the `CalendarSample` folder.

   ```powershell
   dotnet run
   ```

2. A window opens and shows:
   - a toolbar on top: on the left the previous and next buttons and a "Today" button, in the middle the month and
     year, on the right the buttons "Month", "Week" and "Day" (in Japanese when the regional format of Windows is Japanese);
   - the calendar of this month below it: "Meeting" in today's cell, "Lunch" (orange) on the next day, and
     "Business trip" across the two days after that.
3. Click "Meeting". The title of the window changes to "Clicked: Meeting (starts … 10:00)".
4. Press "Week". The view changes to a week with a time axis. "Meeting" sits at 10:00–11:00 and "Business trip" is
   in the all-day row on top.
5. The previous and next buttons move the period; "Today" returns to the period that contains today.

If something else happens, see [Troubleshooting](../more/troubleshooting.md).

## What the code does

### The control

```xml
<cal:EventCalendar x:Name="calendar" Margin="16" View="dayGridMonth"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
```

- `xmlns:cal="urn:calendarui-wpf"` makes the control available as `cal:EventCalendar`.
  `xmlns:cal="clr-namespace:CalendarUI.Wpf;assembly=CalendarUI.Wpf"` does the same.
- `View` is the view shown first. `dayGridMonth` is the month view; it is also the default.
- `HeaderToolbar` has the form "left | center | right". `title` is the period on screen, `prev` / `next` / `today`
  are navigation buttons, and a view name is a button that switches to that view. Items separated by a space stand
  apart; items separated by a comma form one group of joined buttons.

### The events

`Events` takes a sequence of `EventInput`. Types that do not depend on the UI, such as `EventInput`, are in the
namespace `CalendarUI`.

- `Start` and `End` are `DateTime` values. They are **wall-clock times**: shown exactly as they are, without any
  time zone conversion.
- `AllDay = true` makes an all-day event. The `End` of an all-day event is exclusive: "Business trip" covers the
  second and third day from today, not the fourth.
- `Color` is the color of that event. Events without it get the default color.
- `Id` identifies the event when you look it up or change it later.

### The click

`EventClick` is raised when the user clicks an event. `e.Event` is the clicked event (`Title`, `Start`, `End`, `Id` ...).
This documentation calls the .NET events of the control *notifications*, so that "event" can always mean an item
on the calendar.

## Starting from a Visual Studio template

1. In Visual Studio choose "Create a new project" and select the WPF App template with "(.NET Framework)" in its
   name. Choose ".NET Framework 4.8" as the framework.
2. Install `CalendarUI.Wpf` with the Visual Studio steps of [Installation](installation.md).
3. In `MainWindow.xaml`, add `xmlns:cal="urn:calendarui-wpf"` to `<Window>` and replace its content
   (`<Grid>` … `</Grid>`) with the `<cal:EventCalendar ... />` element of step 4 above. Leave `x:Class` as the
   template made it.
4. In `MainWindow.xaml.cs`, add `using CalendarUI;`, copy the rest of the constructor of step 4 above after
   `InitializeComponent();`, and copy the `CreateEvents` method.
5. Run with "Debug" → "Start Debugging".

::: tip .NET 10
In step 1, select the template "WPF Application" (without "(.NET Framework)") and choose .NET 10 as the framework.
From the command line, `dotnet new wpf -f net10.0` creates the same project, and `dotnet add package CalendarUI.Wpf`
adds the package. The other steps are the same.
:::

## Where you are now

Your project has a window that contains one calendar control named `calendar`, and your code is in the constructor
of the window, after `InitializeComponent()`. The tutorial starts from exactly this state.

## Next: the tutorial

Continue with the [tutorial](../tutorial/index.md). It adds views, editing, your own data, resources and themes to
this project, one step at a time.

Other places to go:

- [Options](../options/index.md) — every setting, and the ways to set it
- [Designer support](../more/designer.md) — the XAML designer, the Properties window and the context menu
- [Troubleshooting](../more/troubleshooting.md) — when events do not appear, and other problems
