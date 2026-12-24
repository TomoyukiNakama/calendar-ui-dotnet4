---
layout: home

hero:
  name: CalendarUI
  text: Event calendar controls for .NET Framework 4.8 and .NET 10
  tagline: Month, week, day, list, timeline and resource views for Avalonia, WinForms and WPF, with one API.
  actions:
    - theme: brand
      text: Get started
      link: /guide/
    - theme: alt
      text: Tutorial
      link: /tutorial/
    - theme: alt
      text: Examples
      link: /examples/

features:
  - title: Three UIs, one API
    details: Avalonia 11.3, WinForms and WPF controls share the same options, methods and notifications. What you learn for one applies to the others.
  - title: Many views
    details: Day grid (month, week, day), time grid, list and timeline views, plus resource views that split events by room or person.
  - title: Drag, resize and select
    details: Users move events, change their length and select a range to create a new one. Your code confirms or reverts each change.
  - title: Designer support
    details: Set options in the WinForms and WPF Properties window, or as XAML attributes in Avalonia and WPF.
  - title: Themes and languages
    details: Light and dark themes, your own colors, and built-in English and Japanese texts with culture-aware date formats.
  - title: Runs on .NET Framework 4.8 and .NET 10
    details: For existing desktop applications and new ones. The same package serves both frameworks (.NET 10 since v1.5). The examples in this documentation compile with C# 7.3, the default of .NET Framework projects, and with newer C#.
---

## The smallest example

Put the control in a window or form, give it events, and listen for a click.
The only difference between the three UIs here is the name of the property that takes the events.

::: code-group

```csharp [Avalonia]
calendar.View = "timeGridWeek";
calendar.Events = new[]
{
    new EventInput { Title = "Meeting", Start = DateTime.Today.AddHours(10), End = DateTime.Today.AddHours(11) },
};
calendar.EventClick += (sender, e) => System.Diagnostics.Debug.WriteLine("Clicked: " + e.Event.Title);
```

```csharp [WinForms]
calendar.View = "timeGridWeek";
calendar.CalendarEvents = new[]
{
    new EventInput { Title = "Meeting", Start = DateTime.Today.AddHours(10), End = DateTime.Today.AddHours(11) },
};
calendar.EventClick += (sender, e) => System.Diagnostics.Debug.WriteLine("Clicked: " + e.Event.Title);
```

```csharp [WPF]
calendar.View = "timeGridWeek";
calendar.Events = new[]
{
    new EventInput { Title = "Meeting", Start = DateTime.Today.AddHours(10), End = DateTime.Today.AddHours(11) },
};
calendar.EventClick += (sender, e) => System.Diagnostics.Debug.WriteLine("Clicked: " + e.Event.Title);
```

:::

To build this from an empty project, start with [What is CalendarUI](guide/index.md) and [Installation](guide/installation.md),
then follow the quick start for your UI: [Avalonia](guide/avalonia.md), [WinForms](guide/winforms.md) or [WPF](guide/wpf.md).
