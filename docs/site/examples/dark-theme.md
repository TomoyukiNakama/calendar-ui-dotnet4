# Dark and custom themes

Switches the calendar to the dark theme, gives the window the same colors, and then builds a theme of your own from the
dark one. Use it when your application has a dark mode or its own color scheme.

![The week view in the dark theme](/images/en/dark-theme.png)

## Code

### The dark theme

The theme colors only the calendar. The window or form around it is yours to color, and that differs between the UIs.

::: code-group

```csharp [Avalonia]
// using Avalonia.Styling;
calendar.CalendarTheme = CalendarTheme.Dark;
RequestedThemeVariant = ThemeVariant.Dark;   // the window and the other Avalonia controls
```

```csharp [WinForms]
// using System.Drawing;
calendar.CalendarTheme = CalendarTheme.Dark;
BackColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Background);   // the form
ForeColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Text);
```

```csharp [WPF]
// using System.Windows.Media;
calendar.CalendarTheme = CalendarTheme.Dark;
Background = new SolidColorBrush(                                          // the window
    (Color)ColorConverter.ConvertFromString(calendar.CalendarTheme.Background));
```

:::

In Avalonia and WPF you can choose the theme in XAML: `<cal:EventCalendar CalendarTheme="Dark" />`.
In WinForms, `CalendarTheme` is in the property grid of the designer.

### A theme of your own

Start from `CalendarTheme.Light` or `CalendarTheme.Dark` and replace the colors you want with the `With...` methods.
This code is the same for the three UIs.

```csharp
calendar.CalendarTheme = CalendarTheme.Dark
    .WithBackground("#1E1E2E")
    .WithPopupBackground("#1E1E2E")
    .WithButtonBackground("#1E1E2E")
    .WithButtonActiveBackground("#313244")
    .WithBorder("#45475A")
    .WithTodayBackground("#313244")
    .WithEventBackground("#89B4FA")    // events without a color of their own
    .WithEventText("#1E1E2E");
```

## How it works

- `CalendarTheme` is a property of the control, not an option. `CalendarTheme.Light` (the default) and `CalendarTheme.Dark` are built in.
  A theme colors the toolbar, the views and the "+N more" popup.
- A theme is a set of colors written as `"#RRGGBB"` texts: `Background`, `Text`, `Border`, `EventBackground` and so on. That is why the
  window code above can read `calendar.CalendarTheme.Background`.
- There is a `With...` method for each color (`WithBackground`, `WithEventBackground` ...). Each returns a new theme, so the calls can be
  chained. A theme cannot be changed after it has been created: to change a color later, create a new theme and assign it.
- The list of all colors with their light and dark values is on the [Theming](../more/theming.md) page.

## Notes

- The `With...` methods exist since v1.4 and work with every version of C#, including C# 7.3, the default of .NET Framework
  projects. With C# 9 or later you can also write `CalendarTheme.Dark with { EventBackground = "#89B4FA" }`.
- A theme of your own is set from code. XAML and the designers offer `Light` and `Dark` only.
- **Avalonia**: the calendar theme and Avalonia's own light/dark setting (`RequestedThemeVariant`) are independent. Set both.
- **WinForms**: the scroll bars are standard Windows parts and keep the Windows colors in the dark theme.
- **Switching at run time**: assign `CalendarTheme` again, and update the window colors in the same place.

## See also

- [Event colors](event-colors.md): colors of single events, which win over the theme
- [Highlighted dates](highlighted-dates.md)
- [Theming](../more/theming.md): all theme colors, brush resources, fonts
