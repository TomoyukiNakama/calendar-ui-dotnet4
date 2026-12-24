# Quick start: Avalonia

Starting from an empty folder, you create a .NET Framework 4.8 Avalonia application whose window shows a calendar in
month view with three events, and that reacts when an event is clicked. A .NET 10 application (since v1.5) is
made the same way; the note marked ".NET 10" shows what differs.

![The calendar of this quick start: month view with three events](/images/en/quick-start.png)

## Before you start

- Windows with the .NET SDK and the .NET Framework 4.8 development tools. The ".NET desktop development" workload
  of Visual Studio 2022 installs both.
- For a .NET 10 application (since v1.5): the .NET 10 SDK instead of the .NET Framework 4.8 development tools.
- An internet connection, to get the packages from nuget.org. [Installation](installation.md) has the details.

Use Avalonia **11.3.x**, on .NET Framework and on .NET 10. Avalonia 12 and later do not support .NET Framework, and
CalendarUI does not support them on .NET 10 yet.

## 1. Create the project

1. Create an empty folder named `CalendarSample`.
2. In it, create `CalendarSample.csproj` with this content.

   ```xml
   <!-- CalendarSample.csproj -->
   <Project Sdk="Microsoft.NET.Sdk">
     <PropertyGroup>
       <OutputType>WinExe</OutputType>
       <TargetFramework>net48</TargetFramework>
       <RootNamespace>CalendarSample</RootNamespace>
     </PropertyGroup>
     <ItemGroup>
       <PackageReference Include="Avalonia" Version="11.3.23" />
       <PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
       <PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
     </ItemGroup>
   </Project>
   ```

   The three Avalonia packages must have the same version (11.3.23 or a later 11.3.x).

::: tip .NET 10
For a .NET 10 application, write `net10.0` as the target framework. Avalonia stays 11.3.x on .NET 10 too. The rest
of this page is the same.

```xml
<!-- CalendarSample.csproj (.NET 10) -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <RootNamespace>CalendarSample</RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Avalonia" Version="11.3.23" />
    <PackageReference Include="Avalonia.Desktop" Version="11.3.23" />
    <PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.23" />
  </ItemGroup>
</Project>
```
:::

## 2. Add the package

1. Open a command prompt or PowerShell in the `CalendarSample` folder.
2. Run this command.

   ```powershell
   dotnet add package CalendarUI.Avalonia
   ```

   A line `<PackageReference Include="CalendarUI.Avalonia" Version="..." />` is added to `CalendarSample.csproj`.
   `CalendarUI.Core` comes in automatically.

## 3. Write the application startup

Create the three files every Avalonia application has. The only line that concerns the calendar is the
`StyleInclude` in `App.axaml`.

1. Create `Program.cs`.

   ```csharp
   // Program.cs
   using System;
   using Avalonia;

   namespace CalendarSample
   {
       internal static class Program
       {
           [STAThread]
           public static void Main(string[] args)
           {
               BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
           }

           public static AppBuilder BuildAvaloniaApp()
           {
               return AppBuilder.Configure<App>()
                   .UsePlatformDetect()
                   .LogToTrace();
           }
       }
   }
   ```

2. Create `App.axaml`.

   ```xml
   <!-- App.axaml -->
   <Application xmlns="https://github.com/avaloniaui"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                x:Class="CalendarSample.App"
                RequestedThemeVariant="Light">
     <Application.Styles>
       <FluentTheme />
       <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
     </Application.Styles>
   </Application>
   ```

   **The `StyleInclude` line is required.** It loads the look (the template) of the calendar.
   Without it there is no error, but the calendar shows nothing.

3. Create `App.axaml.cs`.

   ```csharp
   // App.axaml.cs
   using Avalonia;
   using Avalonia.Controls.ApplicationLifetimes;
   using Avalonia.Markup.Xaml;

   namespace CalendarSample
   {
       public partial class App : Application
       {
           public override void Initialize()
           {
               AvaloniaXamlLoader.Load(this);
           }

           public override void OnFrameworkInitializationCompleted()
           {
               if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
               {
                   desktop.MainWindow = new MainWindow();
               }
               base.OnFrameworkInitializationCompleted();
           }
       }
   }
   ```

## 4. Put the calendar in the window

1. Create `MainWindow.axaml`. The window contains one control: the calendar, named `calendar`.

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

2. Create `MainWindow.axaml.cs`.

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

You now have six files: `CalendarSample.csproj`, `Program.cs`, `App.axaml`, `App.axaml.cs`, `MainWindow.axaml` and
`MainWindow.axaml.cs`.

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

If the window stays empty, see [Troubleshooting](../more/troubleshooting.md).

## What the code does

### The control

```xml
<cal:EventCalendar x:Name="calendar" Margin="16" View="dayGridMonth"
                   HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek,timeGridDay" />
```

- `xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"` makes the control available as
  `cal:EventCalendar`.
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

## Where you are now

Your project has a window that contains one calendar control named `calendar`, and your code is in the constructor
of the window, after `InitializeComponent()`. The tutorial starts from exactly this state.

## Next: the tutorial

Continue with the [tutorial](../tutorial/index.md). It adds views, editing, your own data, resources and themes to
this project, one step at a time.

Other places to go:

- [Options](../options/index.md) — every setting, and the ways to set it
- [Designer support](../more/designer.md) — XAML attributes and the previewer
- [Troubleshooting](../more/troubleshooting.md) — when the calendar does not appear, and other problems
