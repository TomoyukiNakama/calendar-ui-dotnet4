# Differences between the UIs

CalendarUI has three controls — for Avalonia, WinForms and WPF. Options, events and the arguments of notifications
use the shared types of `CalendarUI.Core`, so most code is the same in all three. A few names and types differ.
This page collects those differences, for when you move code to another UI or read an example written for a
different one.

Members that are not mentioned here (`View`, `Editable`, `GotoDate`, `AddEvent`, `DateClick`, `EventDrop` ...) have
the same name and type in all three UIs.

## The same setup in each UI

Three places differ: the type of the control, the name of the property that takes the events, and the name of the
notification for a selection.

::: code-group

```csharp [Avalonia]
using CalendarUI;
using CalendarUI.Avalonia;

var calendar = new EventCalendar();
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.Events = new[]
{
    new EventInput { Id = 1, Title = "Meeting", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.Select += (sender, e) => Console.WriteLine(e.Start + " - " + e.End);
```

```csharp [WinForms]
using CalendarUI;
using CalendarUI.WinForms;

var calendar = new EventCalendarControl();          // another type name
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.CalendarEvents = new[]                     // CalendarEvents, not Events
{
    new EventInput { Id = 1, Title = "Meeting", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.DatesSelected += (sender, e) => Console.WriteLine(e.Start + " - " + e.End);   // DatesSelected, not Select
```

```csharp [WPF]
using CalendarUI;
using CalendarUI.Wpf;

var calendar = new EventCalendar();
calendar.View = BuiltInViews.TimeGridWeek;
calendar.Selectable = true;
calendar.Events = new[]
{
    new EventInput { Id = 1, Title = "Meeting", Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 0, 0) },
};
calendar.Select += (sender, e) => Console.WriteLine(e.Start + " - " + e.End);
```

:::

## Packages, namespaces and types

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| Package | `CalendarUI.Avalonia` | `CalendarUI.WinForms` | `CalendarUI.Wpf` (since v1.2) |
| Namespace | `CalendarUI.Avalonia` | `CalendarUI.WinForms` | `CalendarUI.Wpf` |
| Control type | `EventCalendar` | `EventCalendarControl` | `EventCalendar` |
| Base class | `Avalonia.Controls.Primitives.TemplatedControl` | `System.Windows.Forms.Control` | `System.Windows.Controls.Control` |
| Namespace of the shared types (`EventInput`, `CalendarTheme` ...) | `CalendarUI` | `CalendarUI` | `CalendarUI` |
| XAML namespace | `clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia` | (no XAML) | `urn:calendarui-wpf` (covers `CalendarUI.Wpf` and the shared types) |
| Argument type of custom drawing | `CalendarUI.Avalonia.EventDrawingEventArgs` | `CalendarUI.WinForms.EventDrawingEventArgs` | `CalendarUI.Wpf.EventDrawingEventArgs` |

The Avalonia and WPF controls have the same type name, `EventCalendar`. For code that should work with any UI, take
`calendar.Engine` as the parameter instead of the control: it is the same `CalendarEngine` type everywhere.

## Members with different names

| What | Avalonia | WinForms | WPF | Why |
|---|---|---|---|---|
| The list of events | `Events` | `CalendarEvents` | `Events` | A WinForms control already has an `Events` property, for its event handlers |
| The notification for a selection | `Select` | `DatesSelected` | `Select` | A WinForms control already has a `Select()` method, which moves the focus |
| The list of resources (since v1.4) | `CalendarResources` | `CalendarResources` | `CalendarResources` | The same in all three. It is not `Resources`, because Avalonia and WPF controls have a resource dictionary of that name |
| The theme | `CalendarTheme` | `CalendarTheme` | `CalendarTheme` | The same in all three. (`Theme` in Avalonia is another property: the control theme) |

On `Engine` the names are the same in every UI: the notification `Engine.Select`, the options `Events` and
`Resources`.

## Properties with different types

| Property | Avalonia | WinForms | WPF |
|---|---|---|---|
| `EventColor` / `EventTextColor` / `SelectBackgroundColor` | `string` (`"#RRGGBB"` or a color name; empty or `null` for "not set") | `System.Drawing.Color` (`Color.Empty` for "not set"; the alpha is not used) | `string` (as in Avalonia) |
| `CalendarTheme` set to `null` | Treated as `CalendarTheme.Light` | `ArgumentNullException` | Treated as `CalendarTheme.Light` |
| Kind of property | Styled properties (`StyledProperty<T>` such as `ViewProperty`). Can be bound | Plain properties. Shown in the Properties window | Dependency properties (`DependencyProperty` such as `ViewProperty`). Can be bound |
| Binding `View` | One-way by default | (no binding) | Two-way by default: switching the view with the toolbar writes back to the source |

The other properties of the controls have the same type in all three: `View` is a `string`, `SlotDuration`,
`ScrollTime` and the other times are `TimeSpan`, `FirstDay` is a `DayOfWeek`, `Culture` a `CultureInfo`,
`HeaderToolbar` a `HeaderToolbar`, `SlotHeight` and `SlotWidth` are `double`.

::: code-group

```csharp [Avalonia]
calendar.EventColor = "#00897B";
```

```csharp [WinForms]
calendar.EventColor = Color.FromArgb(0x00, 0x89, 0x7B);
```

```csharp [WPF]
calendar.EventColor = "#00897B";
```

:::

## Members that only some UIs have

| Member | Avalonia | WinForms | WPF | What it is |
|---|---|---|---|---|
| `ClickToolbarItem(name)` | — | yes | yes | Presses a toolbar button by name (`"next"`, `"today"`, a view name ...). `true` when it was pressed |
| `Redraw()` | — | — (use `Invalidate()`) | yes | Draws the view again, for example after changing what your custom drawing shows |
| `CurrentView` | — | — | yes | The element of the view on screen (`FrameworkElement`) |
| `ScrollOffset` / `ScrollOffsetX` | — (on the view elements) | yes (`int`, pixels) | — (on the view elements) | The scroll position. `ScrollOffsetX` is the horizontal one of timelines (since v1.4) |
| `BodyBounds` | — | yes | — | The area of the view that scrolls |
| `DayGridLayout` / `TimeGridLayout` / `ListLayout` / `TimelineLayout` | — (`Layout` of the view elements) | yes | — (`Layout` of the view elements) | The calculated layout of the view on screen (`null` when another kind of view is shown) |
| `PerformCalendarLayout()` | — | yes | — | Calculates the layout right now |
| `ToolbarItemAt(point)` | — | yes | — | The toolbar item at a position |
| `XxxProperty` (`ViewProperty` ...) | yes | — | yes | The identifiers of the properties, for bindings and styles |
| The `CalendarToolbar` class | yes | — (the control paints the toolbar itself) | yes | The toolbar element. A target for styles |
| The `ToolbarButton` / `ToolbarStyles` classes | — | — | yes | The type of the toolbar buttons, and the key of the title style |
| The views in the `Views` namespace (`DayGridView`, `TimeGridView`, `ListView`, `TimelineView`) | yes | — | yes | The elements that draw the views. They have `Layout` and `ScrollOffset` |

::: code-group

```csharp [Avalonia]
// No ClickToolbarItem and no Redraw. To do from code what the toolbar does:
calendar.Next();
calendar.Prev();
calendar.GotoToday();
calendar.View = BuiltInViews.TimeGridWeek;
```

```csharp [WinForms]
bool clicked = calendar.ClickToolbarItem("next");    // the same as pressing "next" in the toolbar
int y = calendar.ScrollOffset;                       // vertical scroll position (pixels)
int x = calendar.ScrollOffsetX;                      // horizontal scroll position of timelines (pixels, since v1.4)
Rectangle body = calendar.BodyBounds;                // the area that scrolls
```

```csharp [WPF]
bool clicked = calendar.ClickToolbarItem("next");    // the same as pressing "next" in the toolbar
FrameworkElement view = calendar.CurrentView;        // the element of the view on screen
calendar.Redraw();                                   // draw the view again
```

:::

The methods are described in [Methods](../reference/methods.md).

## Notifications

The controls have these eight notifications. Only the one for a selection has different names. The argument types
are shared, except for custom drawing.

| Notification | Avalonia | WinForms | WPF | Arguments |
|---|---|---|---|---|
| The displayed dates changed | `DatesSet` | `DatesSet` | `DatesSet` | `DatesSetEventArgs` |
| A date was clicked | `DateClick` | `DateClick` | `DateClick` | `DateClickEventArgs` |
| An event was clicked | `EventClick` | `EventClick` | `EventClick` | `CalendarEventEventArgs` |
| An event was moved | `EventDrop` | `EventDrop` | `EventDrop` | `EventChangeEventArgs` |
| An event was resized | `EventResize` | `EventResize` | `EventResize` | `EventChangeEventArgs` |
| A range was selected | `Select` | `DatesSelected` | `Select` | `SelectEventArgs` |
| A resource was expanded or collapsed (since v1.4) | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandEventArgs` |
| Custom drawing | `CustomDrawEvent` | `CustomDrawEvent` | `CustomDrawEvent` | `EventDrawingEventArgs` of the UI |

All other notifications (`EventDragStart`, `EventPointerEnter`, `Unselected`, `Loading` ...) are received from
`calendar.Engine`, in every UI. In Avalonia and WPF, too, the notifications are plain .NET events, not routed
events. The full list is in [Notifications](../reference/notifications.md).

The first `DatesSet` is raised at a different moment in each UI. Subscribe before it, for example in the
constructor.

| UI | First `DatesSet` |
|---|---|
| Avalonia | When the control is attached to the visual tree |
| WinForms | When the handle of the control is created |
| WPF | When the control is loaded (`Loaded`) |

## Arguments of custom drawing

The argument of `CustomDrawEvent`, `EventDrawingEventArgs`, uses the drawing types of each UI. `Event`, `Title`,
`TimeText`, `IsTimed` and `Handled` are the same.

| Member | Avalonia | WinForms | WPF |
|---|---|---|---|
| Drawing target | `Context` (`Avalonia.Media.DrawingContext`) | `Graphics` (`System.Drawing.Graphics`) | `Context` (`System.Windows.Media.DrawingContext`) |
| `Bounds` | `Avalonia.Rect` | `System.Drawing.Rectangle` | `System.Windows.Rect` |
| `Background` / `Foreground` | `Avalonia.Media.IBrush` | `System.Drawing.Color` | `System.Windows.Media.Brush` |
| Drawing again | No method (update the event with `UpdateEvent`) | `Invalidate()` | `Redraw()` |

Examples for the three UIs are in [Notifications](../reference/notifications.md#customdrawevent).

## Styles and looks

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| Loading the style | **Required.** Put `<StyleInclude Source="avares://CalendarUI.Avalonia/Themes/Generic.axaml" />` into `Application.Styles` of `App.axaml`. Without it nothing is shown | Not needed | Not needed (loaded automatically) |
| How it is drawn | A template (the toolbar uses Avalonia buttons) and views that draw themselves | Everything is drawn by the control (no child controls; only the scroll bars are standard Windows ones) | A template (the toolbar uses WPF buttons) and views that draw themselves |
| Colors | `CalendarTheme` | `CalendarTheme` | `CalendarTheme` |
| Brushes of the theme colors (`EcBorderBrush` ...) | In the resources of the control | — | In the resources of the control |
| Styling the toolbar | Selectors (`Button.ec-button`, `TextBlock.ec-title` ...) | — (colors from the theme, text from `Font`) | A style for `ToolbarButton`, and the style with the key `ToolbarStyles.TitleStyleKey` |
| Font | `FontFamily`, `FontSize` (inherited from the parent) | `Font` (inherited from the parent) | `FontFamily`, `FontSize` (the default `FontSize` is 14) |
| The toolbar as a XAML attribute | yes | — | yes |

In a XAML attribute the toolbar is one text, with the start, center and end separated by vertical bars:

```xml
<cal:EventCalendar HeaderToolbar="prev,next today | title | dayGridMonth,timeGridWeek" />
```

In code it is `new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek")` in every UI. Details
are in [Theming](theming.md).

## Units

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| Coordinates and sizes (`Bounds`, scroll positions, layouts) | DIP (one pixel at 96 DPI), `double` | Pixels, `int` | DIP, `double` |
| `SlotHeight` / `SlotWidth` | DIP (grows with the scaling of the screen) | Pixels (does not change with the scaling) | DIP |
| `EventDragMinDistance` / `SelectMinDistance` | DIP | Pixels | DIP |
| High DPI | Nothing to set up | Sizes that follow the font scale, if the application declares DPI awareness | Nothing to set up |

## Input

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| Click, drag, resize, select | yes | yes | yes |
| Esc cancels the action | yes | yes | yes |
| Automatic scrolling while dragging (`DragScroll`) | yes | yes | yes |
| Horizontal scrolling of timelines (since v1.4) | Horizontal scroll bar | Horizontal scroll bar, Shift + wheel | Horizontal scroll bar |

## Designers

| | Avalonia | WinForms | WPF |
|---|---|---|---|
| Since | v1.1 | v1.1 | v1.3 |
| Where you set things | XAML attributes (shown in the previewer) | Properties window, smart tag | Properties window, XAML attributes, context menu |
| Switching the view at design time | The `View` attribute | Click the toolbar on the design surface, smart tag | The `View` attribute, Properties window |

The steps are in [Designer support](designer.md).

## Related pages

- [Quick start: Avalonia](../guide/avalonia.md), [Quick start: WinForms](../guide/winforms.md),
  [Quick start: WPF](../guide/wpf.md)
- [Methods](../reference/methods.md) and [Notifications](../reference/notifications.md)
- [Theming](theming.md)
- [Designer support](designer.md)
- [Troubleshooting](troubleshooting.md)
