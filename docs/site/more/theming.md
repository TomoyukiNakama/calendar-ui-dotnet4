# Theming

This page is the reference for how the calendar looks: the theme and its colors, themes of your own, the brushes
and styles of the toolbar, fonts, slot sizes, high DPI, and drawing events yourself.

Three related subjects have their own pages: the colors of single events
([Event colors](../examples/event-colors.md)), the language and the texts ([Locale](../examples/locale.md)) and the
way dates are written ([Date format](../reference/date-format-object.md)).

## The theme

The colors of the whole calendar come from a `CalendarTheme` (namespace `CalendarUI`). Two are built in:
`CalendarTheme.Light`, the default, and `CalendarTheme.Dark`. The theme is applied to the toolbar, the views and the
"+N more" popup.

The property is called `CalendarTheme` in all three UIs:

```csharp
calendar.CalendarTheme = CalendarTheme.Dark;
```

In Avalonia and WPF it can be set in XAML, by name:

```xml
<cal:EventCalendar CalendarTheme="Dark" />
```

![The dark theme](/images/en/dark-theme.png)

The theme paints only the inside of the calendar. The surroundings — your window or form — are yours to match:

::: code-group

```csharp [Avalonia]
calendar.CalendarTheme = CalendarTheme.Dark;
// The light or dark look of the window and of other controls is Avalonia's own setting
Application.Current.RequestedThemeVariant = ThemeVariant.Dark;
```

```csharp [WinForms]
calendar.CalendarTheme = CalendarTheme.Dark;
// Match the form around the calendar yourself
form.BackColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Background);
form.ForeColor = ColorTranslator.FromHtml(calendar.CalendarTheme.Text);
```

```csharp [WPF]
calendar.CalendarTheme = CalendarTheme.Dark;
// Match the window around the calendar yourself
window.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(calendar.CalendarTheme.Background));
```

:::

- In Avalonia, the calendar's theme and Avalonia's theme variant are independent. Set both.
- In WinForms, the scroll bars are standard Windows controls and keep the Windows colors in the dark theme.
- Setting `CalendarTheme` to `null` means the light theme in Avalonia and WPF, and throws `ArgumentNullException` in
  WinForms.

## Theme colors

A theme has 16 values: 14 colors, written as `"#RRGGBB"` text, and 2 opacities from 0 to 1.

| Property | What it colors | Light | Dark |
|---|---|---|---|
| `Background` | The background of the calendar | `#FFFFFF` | `#171717` |
| `Text` | Texts | `#171717` | `#F5F5F5` |
| `Border` | Borders and grid lines | `#D4D4D4` | `#404040` |
| `ButtonBackground` | The background of toolbar buttons | `#FFFFFF` | `#171717` |
| `ButtonBorder` | The border of toolbar buttons | `#D4D4D4` | `#404040` |
| `ButtonActiveBackground` | The background of an active button, such as the one of the current view | `#E5E5E5` | `#262626` |
| `ButtonActiveBorder` | The border of an active button | `#A1A1A1` | `#525252` |
| `TodayBackground` | The background of today | `#FEFCE8` | `#262626` |
| `HighlightBackground` | The background of highlighted dates (option `HighlightedDates`) | `#ECFEFF` | `#053345` |
| `EventBackground` | The background of events without a color of their own | `#51A2FF` | `#51A2FF` |
| `EventText` | The text of events without a text color of their own | `#FFFFFF` | `#FFFFFF` |
| `BackgroundEvent` | The fill of background events without a color of their own | `#D4D4D4` | `#404040` |
| `BackgroundEventOpacity` | The opacity of background events (a number from 0 to 1) | `0.3` | `0.5` |
| `NowIndicator` | The line at the current time (option `NowIndicator`) | `#FB2C36` | `#FB2C36` |
| `PopupBackground` | The background of the "+N more" popup | `#FFFFFF` | `#171717` |
| `OtherMonthOpacity` | The opacity of the day numbers of other months in the month view (0 to 1) | `0.3` | `0.3` |

## A theme of your own

Start from `Light` or `Dark` and change the colors you want with the `With...` methods. There is one for every
property in the table — `WithBackground`, `WithEventBackground`, `WithTodayBackground` and so on — and each returns
a new theme, so the calls can be chained.

```csharp
calendar.CalendarTheme = CalendarTheme.Light
    .WithEventBackground("#2E7D32")    // the default color of events
    .WithTodayBackground("#E8F5E9");   // the background of today
```

![A custom theme with green events](/images/en/custom-theme.png)

- The `With...` methods are available since v1.4. They work in every version of C#, including C# 7.3, the default of
  .NET Framework projects.
- In a project that uses C# 9 or later, `CalendarTheme.Light with { EventBackground = "#2E7D32" }` does the same.
- A theme cannot be changed after it is created. To change a color later, make a new theme and assign it to
  `CalendarTheme` again.
- A `With...` method for a color throws `ArgumentNullException` when given `null`.
- A theme of your own is set from code. In XAML and in the designers only `Light` and `Dark` can be chosen.

A complete dark variant with a different accent:

```csharp
CalendarTheme midnight = CalendarTheme.Dark
    .WithBackground("#0B1220")
    .WithPopupBackground("#0B1220")
    .WithButtonBackground("#0B1220")
    .WithBorder("#24304A")
    .WithButtonBorder("#24304A")
    .WithTodayBackground("#16213A")
    .WithEventBackground("#7C4DFF")
    .WithBackgroundEventOpacity(0.4);

calendar.CalendarTheme = midnight;
```

## Event colors

The theme gives the color of events that have none of their own. Between the event and the theme there are more
places where a color can come from; the first one found wins:

1. The event's `BackgroundColor` (or `Color`)
2. `EventBackgroundColor` of the resource the event belongs to (since v1.4)
3. The option `EventBackgroundColor`
4. The option `EventColor`
5. The theme's `EventBackground`

The text color is found the same way (`TextColor`, the resource's `EventTextColor`, the option `EventTextColor`,
the theme's `EventText`).

`EventColor`, `EventTextColor` and `SelectBackgroundColor` are properties of the controls. Their type differs:

::: code-group

```csharp [Avalonia]
calendar.EventColor = "#00897B";          // CSS color text
calendar.EventTextColor = "white";
calendar.SelectBackgroundColor = "#FFB300";
calendar.EventColor = null;               // back to the theme
```

```csharp [WinForms]
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);   // System.Drawing.Color
calendar.EventTextColor = Color.White;
calendar.SelectBackgroundColor = Color.Orange;
calendar.EventColor = Color.Empty;                        // back to the theme
```

```csharp [WPF]
calendar.EventColor = "#00897B";          // CSS color text
calendar.EventTextColor = "white";
calendar.SelectBackgroundColor = "#FFB300";
calendar.EventColor = null;               // back to the theme
```

:::

- The alpha of a WinForms `Color` is not used.
- `SelectBackgroundColor` is the color of the selected range (drawn translucent). Without it the theme's
  `EventBackground` is used.
- In every UI the same options can be set as text through `calendar.Engine.SetOptions(o => o.EventColor = "#00897B")`.
  The option `EventBackgroundColor` can only be set this way.

## Brush resources

In Avalonia and WPF, the theme colors used for the toolbar and the frame are also in the resources of the control,
as brushes. They are replaced when the theme changes. Styles for elements inside the calendar can refer to them with
`DynamicResource`. WinForms has no such resources.

| Resource key | Theme color |
|---|---|
| `EcBackgroundBrush` | `Background` |
| `EcTextBrush` | `Text` |
| `EcBorderBrush` | `Border` |
| `EcButtonBackgroundBrush` | `ButtonBackground` |
| `EcButtonBorderBrush` | `ButtonBorder` |
| `EcButtonActiveBackgroundBrush` | `ButtonActiveBackground` |
| `EcButtonActiveBorderBrush` | `ButtonActiveBorder` |

## Styling the toolbar

The example makes the title of the toolbar smaller.

::: code-group

```xml [Avalonia (.axaml)]
<!-- App.axaml: put the style after the StyleInclude of the calendar -->
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia"
             x:Class="MyApp.App">
  <Application.Styles>
    <FluentTheme />
    <StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />
    <Style Selector="cal|CalendarToolbar TextBlock.ec-title">
      <Setter Property="FontSize" Value="18" />
      <Setter Property="Foreground" Value="{DynamicResource EcTextBrush}" />
    </Style>
  </Application.Styles>
</Application>
```

```csharp [WinForms]
// No styles: the control paints everything itself.
// Colors come from the theme, the text from the Font of the control.
calendar.Font = new Font("Segoe UI", 9f);
```

```xml [WPF (.xaml)]
<!-- MainWindow.xaml, with xmlns:cal="urn:calendarui-wpf": in the Window.Resources of the window with the calendar -->
<Window.Resources>
  <Style x:Key="{x:Static cal:ToolbarStyles.TitleStyleKey}" TargetType="TextBlock">
    <Setter Property="FontSize" Value="18" />
    <Setter Property="Foreground" Value="{DynamicResource EcTextBrush}" />
  </Style>
</Window.Resources>
```

:::

**Avalonia.** The toolbar is a `CalendarToolbar` with ordinary Avalonia buttons. Its elements carry these classes:

| Element | Classes |
|---|---|
| The title (`TextBlock`) | `ec-title` |
| A button (`Button`) | `ec-button` and `ec-<name>` (`ec-today`, `ec-prev`, `ec-timeGridWeek` ...) |
| The position of a button in its group | `first` / `middle` / `last` |
| An active button | `active` |

**WPF.** The title is shown with the style whose key is `ToolbarStyles.TitleStyleKey`; the buttons are of the type
`ToolbarButton`, which you can target with a style.

**WinForms.** There is nothing to style. The size of the toolbar follows the `Font` of the control.

To change what the toolbar contains, or to hide it, see [Toolbar buttons](../examples/toolbar-buttons.md).

## Fonts

Set the font the usual way of your UI. The heights of rows and cells follow the font size.

::: code-group

```csharp [Avalonia]
calendar.FontFamily = new FontFamily("Segoe UI");
calendar.FontSize = 13;
```

```csharp [WinForms]
calendar.Font = new Font("Segoe UI", 10f);
```

```csharp [WPF]
calendar.FontFamily = new FontFamily("Segoe UI");
calendar.FontSize = 13;
```

:::

- Avalonia: without a setting, the font of the parent (the window) is inherited. In XAML:
  `<cal:EventCalendar FontFamily="Segoe UI" FontSize="13" />`.
- WinForms: without a setting, the `Font` of the parent (the form) is inherited.
- WPF: the default `FontSize` of the control is 14. `FontFamily` is inherited from the parent.

| Text | Avalonia, WPF | WinForms |
|---|---|---|
| Headers, dates, time labels | `FontSize` of the control | `Font` of the control |
| Event texts, week numbers | 0.85 × `FontSize` | 0.85 × `Font` |
| The toolbar title | 22 (change it with a style, see above) | 1.57 × `Font`, bold |

## Slot sizes

`SlotHeight` is the height of one slot (30 minutes by default) in time grids; `SlotWidth` is the width of one slot in
day and week timelines (since v1.4). Both are properties of the control in all three UIs.

```csharp
calendar.SlotHeight = 32;   // height of a time grid slot (default 24)
calendar.SlotWidth = 48;    // width of a timeline slot (default 32, since v1.4)
```

The unit is the DIP in Avalonia and WPF (one pixel at 96 DPI; it grows with the scaling of the screen). In WinForms
it is the plain pixel and does not grow by itself: on a high-DPI screen multiply by `calendar.DeviceDpi / 96.0`.

## High DPI

- **Avalonia, WPF**: everything is laid out in DIPs. Nothing to set up.
- **WinForms**: the font, and the row heights and paddings that follow from it, scale with the DPI of the control
  (`DeviceDpi`), and the layout is redone when the DPI changes (for example when the window moves to another
  monitor). For this, your application itself must declare that it is DPI aware. The sample application
  (`samples/CalendarUI.Samples.WinForms`) does it with this setting in `App.config`, and declares Windows 10
  compatibility in its `app.manifest`:

  ```xml
  <!-- App.config, inside <configuration> -->
  <System.Windows.Forms.ApplicationConfigurationSection>
    <add key="DpiAwareness" value="PerMonitorV2" />
  </System.Windows.Forms.ApplicationConfigurationSection>
  ```

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| Coordinates and sizes (`Bounds`, scroll positions) | DIP, `double` | Pixels, `int` | DIP, `double` |
| `SlotHeight` / `SlotWidth` | DIP | Pixels | DIP |
| `EventDragMinDistance` / `SelectMinDistance` | DIP | Pixels | DIP |

## Changing the text of events

To change only the text of events — not their shape or color — use the option `EventContent`. Your function returns
one text that replaces the time and the title; returning `null` keeps the default for that event.

```csharp
calendar.Engine.SetOptions(o => o.EventContent = info =>
    info.Event.ExtendedProps.ContainsKey("room")
        ? info.TimeText + " " + info.Event.Title + " @" + info.Event.ExtendedProps["room"]
        : null);
```

The argument (`EventContentInfo`) has `Event`, `TimeText` (the formatted time, empty for all-day events) and `View`.
The option works in every view, list views included.

## Drawing events yourself

When changing the text is not enough, draw the event yourself in the `CustomDrawEvent` notification. It is raised
just before each event is drawn: draw inside `e.Bounds` and set `e.Handled = true`. Events you do not handle are
drawn as usual.

The argument is an `EventDrawingEventArgs` of your UI, so the drawing code is different in each UI: Avalonia gives
you a `DrawingContext` and brushes, WinForms a `Graphics` and colors, WPF a `DrawingContext` and brushes. The
members, and an example for each UI, are in [Notifications](../reference/notifications.md#customdrawevent).

- It is raised for events in day cells, the time grid (all-day row and time slots), the "+N more" popup and
  timelines. Rows of list views and background events are not included.
- An event that is split into several parts, for example across weeks, raises it once per part.
- It is also raised for the preview while dragging and for the faded event at the old place. In Avalonia and WPF
  what you draw is faded automatically; in WinForms `Background` and `Foreground` already hold the faded colors.
- The handler runs on every paint. Do nothing slow in it.

When data that your handler uses changes, the calendar has to be drawn again:

| UI | How |
|---|---|
| Avalonia | There is no method for it. Keep the value in the event (`ExtendedProps`) and update the event with `UpdateEvent` |
| WinForms | `calendar.Invalidate();` |
| WPF | `calendar.Redraw();` |

## Related pages

- [Tutorial: Theme and language](../tutorial/08-appearance.md)
- [Dark and custom themes](../examples/dark-theme.md), [Event colors](../examples/event-colors.md),
  [Custom event content](../examples/custom-event-content.md)
- [Options: Locale and formats](../options/locale-formats.md)
- [Designer support](designer.md): setting the theme and colors in a designer
- [Differences between the UIs](ui-differences.md)
