# Quick start: WinForms

Starting from an empty folder, you create a .NET Framework 4.8 Windows Forms application whose form shows a calendar
in month view with three events, and that reacts when an event is clicked. A .NET 10 application (since v1.5) is
made the same way; the notes marked ".NET 10" show what differs.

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
       <RootNamespace>CalendarSample</RootNamespace>
     </PropertyGroup>
     <ItemGroup>
       <Reference Include="System.Drawing" />
       <Reference Include="System.Windows.Forms" />
     </ItemGroup>
   </Project>
   ```

::: tip .NET 10
For a .NET 10 application, write the project file like this instead. `UseWindowsForms` takes the place of the two
`Reference` lines. The rest of this page is the same.

```xml
<!-- CalendarSample.csproj (.NET 10) -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <RootNamespace>CalendarSample</RootNamespace>
  </PropertyGroup>
</Project>
```
:::

## 2. Add the package

1. Open a command prompt or PowerShell in the `CalendarSample` folder.
2. Run this command.

   ```powershell
   dotnet add package CalendarUI.WinForms
   ```

   A line `<PackageReference Include="CalendarUI.WinForms" Version="..." />` is added to `CalendarSample.csproj`.
   `CalendarUI.Core` comes in automatically.

## 3. Write the application startup

Create `Program.cs`. It is the same as in any Windows Forms application; nothing in it concerns the calendar.

```csharp
// Program.cs
using System;
using System.Windows.Forms;

namespace CalendarSample
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
```

The WinForms control needs no preparation such as loading styles.

## 4. Put the calendar on the form

Create `MainForm.cs`. The form contains one control: the calendar, in a field named `calendar`.
`InitializeComponent()` creates it, as the Windows Forms designer would; your own code follows in the constructor.

```csharp
// MainForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;
using CalendarUI;
using CalendarUI.WinForms;

namespace CalendarSample
{
    public class MainForm : Form
    {
        private EventCalendarControl calendar;

        public MainForm()
        {
            InitializeComponent();

            calendar.CalendarEvents = CreateEvents();

            calendar.EventClick += (sender, e) =>
            {
                Text = $"Clicked: {e.Event.Title} (starts {e.Event.Start:yyyy-MM-dd HH:mm})";
            };
        }

        // Creates the controls. In a Visual Studio project the designer writes this method.
        private void InitializeComponent()
        {
            calendar = new EventCalendarControl();
            calendar.Dock = DockStyle.Fill;
            calendar.View = "dayGridMonth";
            calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");

            Text = "CalendarSample";
            ClientSize = new Size(1000, 700);
            Controls.Add(calendar);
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

You now have three files: `CalendarSample.csproj`, `Program.cs` and `MainForm.cs`.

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

::: info .NET 10: the default font
In a .NET 10 application the default font of forms is Segoe UI 9pt. A .NET Framework application on a Japanese PC
uses an older default font (MS UI Gothic). The calendar draws its text with the `Font` of the control, so the same
code looks slightly different on the two frameworks. To get the same look, set `Font` on the form or on the control,
for example `Font = new Font("Segoe UI", 9f);` in the constructor of the form.
:::

If something else happens, see [Troubleshooting](../more/troubleshooting.md).

## What the code does

### The control

```csharp
calendar = new EventCalendarControl();
calendar.Dock = DockStyle.Fill;
calendar.View = "dayGridMonth";
calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
```

- The control is `EventCalendarControl` in the namespace `CalendarUI.WinForms`. It draws the toolbar itself.
- `View` is the view shown first. `dayGridMonth` is the month view; it is also the default.
- `HeaderToolbar` takes what goes on the left, in the center and on the right. `title` is the period on screen,
  `prev` / `next` / `today` are navigation buttons, and a view name is a button that switches to that view.
  Items separated by a space stand apart; items separated by a comma form one group of joined buttons.

### The events

`CalendarEvents` takes a sequence of `EventInput`. Types that do not depend on the UI, such as `EventInput` and
`HeaderToolbar`, are in the namespace `CalendarUI`.

::: info The name differs in WinForms
In the Avalonia and WPF controls this property is named `Events`. A WinForms `Control` already has a member named
`Events` for another purpose, so here it is `CalendarEvents`. The few names that differ are listed in
[Differences between the UIs](../more/ui-differences.md).
:::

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

1. In Visual Studio choose "Create a new project" and select the Windows Forms template with "(.NET Framework)" in
   its name. Choose ".NET Framework 4.8" as the framework.
2. Install `CalendarUI.WinForms` with the Visual Studio steps of [Installation](installation.md).
3. Open `Form1.cs` as code. Add `using CalendarUI;` and `using CalendarUI.WinForms;`, add the field, and create the
   control in the constructor, after `InitializeComponent()`:

   ```csharp
   private EventCalendarControl calendar;

   public Form1()
   {
       InitializeComponent();

       calendar = new EventCalendarControl { Dock = DockStyle.Fill, View = "dayGridMonth" };
       calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay");
       Controls.Add(calendar);
   }
   ```

4. Below these lines, copy the rest of the `MainForm` constructor of step 4 above (from `calendar.CalendarEvents = ...`
   on), and copy the `CreateEvents` method into `Form1`.
5. Run with "Debug" → "Start Debugging".

::: tip .NET 10
In step 1, select the template "Windows Forms App" (without "(.NET Framework)") and choose .NET 10 as the
framework. From the command line, `dotnet new winforms -f net10.0` creates the same project, and
`dotnet add package CalendarUI.WinForms` adds the package. The other steps are the same. Leave `Program.cs` as the
template made it (it calls `ApplicationConfiguration.Initialize()`, which exists only in .NET, not in .NET Framework).
:::

Instead of creating the control in code you can drop it from the Toolbox onto the form and name it `calendar`;
see [Designer support](../more/designer.md). The events (`CalendarEvents`) are set in code in that case too.

## Where you are now

Your project has a form that contains one calendar control named `calendar`, and your code is in the constructor of
the form, after `InitializeComponent()`. The tutorial starts from exactly this state.

## Next: the tutorial

Continue with the [tutorial](../tutorial/index.md). It adds views, editing, your own data, resources and themes to
this project, one step at a time.

Other places to go:

- [Options](../options/index.md) — every setting, and the ways to set it
- [Designer support](../more/designer.md) — the Toolbox, the Properties window and the smart tag
- [Troubleshooting](../more/troubleshooting.md) — when the control is missing from the Toolbox, and other problems
