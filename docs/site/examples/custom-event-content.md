# Custom event content

This example changes what an event shows. `EventContent` replaces the text of an event and keeps the usual box and colors. `CustomDrawEvent` lets you draw the whole event yourself. Use the first for extra information such as a room name, and the second when the shape itself has to change.

## Change the text (EventContent)

`EventContent` is set through the engine, so the code is the same for all three UIs.

```csharp
calendar.Engine.SetOptions(o => o.EventContent = info =>
    info.Event.ExtendedProps.ContainsKey("room")
        ? $"{info.TimeText} {info.Event.Title} @{info.Event.ExtendedProps["room"]}"
        : null);   // null: this event keeps the default text (time and title)
```

The example uses the key `room` of `ExtendedProps`. An event like this one shows "… Design review @Room A" (needs `using System.Collections.Generic;`):

```csharp
calendar.AddEvent(new EventInput
{
    Id = "review", Title = "Design review",
    Start = new DateTime(2026, 12, 10, 10, 0, 0), End = new DateTime(2026, 12, 10, 11, 30, 0),
    ExtendedProps = new Dictionary<string, object> { ["room"] = "Room A" },
});
```

## Draw the event yourself (CustomDrawEvent)

The control raises the `CustomDrawEvent` notification (a .NET event) just before it draws an event. Draw inside `e.Bounds` and set `e.Handled = true`. The example draws only the events that have the key `important` in `ExtendedProps`, on a gold background with a star. The drawing API is that of each UI.

::: code-group

```csharp [Avalonia]
// using System.Globalization; using Avalonia; using Avalonia.Media;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // other events: default drawing

    e.Context.FillRectangle(Brushes.Gold, e.Bounds);
    var text = new FormattedText("★ " + e.Title, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(calendar.FontFamily, FontStyle.Normal, FontWeight.Normal, FontStretch.Normal),
        calendar.FontSize * 0.85, Brushes.Black);
    using (e.Context.PushClip(e.Bounds))
    {
        e.Context.DrawText(text, new Point(e.Bounds.X + 4, e.Bounds.Y + 1));
    }
    e.Handled = true;   // skip the default drawing
};
```

```csharp [WinForms]
// using System.Drawing; using System.Windows.Forms;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // other events: default drawing

    e.Graphics.FillRectangle(Brushes.Gold, e.Bounds);
    TextRenderer.DrawText(e.Graphics, "★ " + e.Title, calendar.Font, e.Bounds, Color.Black,
        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    e.Handled = true;   // skip the default drawing
};
```

```csharp [WPF]
// using System; using System.Globalization; using System.Windows; using System.Windows.Media;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // other events: default drawing

    e.Context.DrawRectangle(Brushes.Gold, null, e.Bounds);
    var text = new FormattedText("★ " + e.Title, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(calendar.FontFamily, calendar.FontStyle, calendar.FontWeight, calendar.FontStretch),
        calendar.FontSize * 0.85, Brushes.Black, VisualTreeHelper.GetDpi(calendar).PixelsPerDip)
    {
        MaxTextWidth = Math.Max(1, e.Bounds.Width - 8),
        MaxLineCount = 1,
        Trimming = TextTrimming.CharacterEllipsis,
    };
    e.Context.DrawText(text, new Point(e.Bounds.X + 4, e.Bounds.Y + 1));
    e.Handled = true;   // skip the default drawing
};
```

:::

## How it works

- [`EventContent`](../options/events.md#eventcontent) is a function that returns the text of an event. Its argument (`EventContentInfo`) has `Event`, `TimeText` (the time formatted with [`EventTimeFormat`](../options/locale-formats.md#eventtimeformat); empty for all-day events) and `View`. The returned string replaces both the time and the title, so put `info.TimeText` into it when you want the time. It applies to every view, including the list views.
- [`CustomDrawEvent`](../reference/notifications.md) passes an `EventDrawingEventArgs`. Each UI has its own type with this name:

  | Member | Avalonia | WinForms | WPF |
  |---|---|---|---|
  | Drawing target | `Context` (`Avalonia.Media.DrawingContext`) | `Graphics` (`System.Drawing.Graphics`) | `Context` (`System.Windows.Media.DrawingContext`) |
  | `Bounds` | `Avalonia.Rect` | `System.Drawing.Rectangle` | `System.Windows.Rect` |
  | `Background` / `Foreground` | `IBrush` | `Color` | `Brush` |

  In all three, `Event` is the event, `Title` is its title (or the string from `EventContent`), `TimeText` is the formatted time, `IsTimed` is `true` for the tall boxes in the time slots of a time grid, and `Handled` tells the control to skip its own drawing.

## Notes

- `CustomDrawEvent` is raised for events in day grids, time grids, timelines and the "+N more" popup. It is not raised for the rows of list views or for background events.
- An event that is split into several parts (for example over two weeks) raises the notification once per part. It is also raised for the preview while dragging; Avalonia and WPF fade your drawing automatically, WinForms passes the faded colors in `Background` and `Foreground`.
- The handler runs on every repaint. Keep it fast.
- When data used by your handler changes, repaint the calendar: `calendar.Invalidate();` in WinForms, `calendar.Redraw();` in WPF. Avalonia has no such method; keep the data in `ExtendedProps` and call `UpdateEvent`, which repaints.

## See also

- [Event colors](./event-colors.md)
- [Date formats](./date-formats.md)
- [Differences between the UIs](../more/ui-differences.md)
- [Theming](../more/theming.md)
