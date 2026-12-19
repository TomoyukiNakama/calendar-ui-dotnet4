# Confirm and revert

When the user drops or resizes an event, the calendar has already changed it. This example asks the user to confirm the move and undoes it with `Revert()` when the answer is no. It also shows where to save the change to your own data.

## Ask the user

WinForms and WPF have a message box. Avalonia has none, so the example builds a small dialog window; `this` is the window that contains the calendar.

::: code-group

```csharp [Avalonia]
// In the constructor of the window.
// using System.Threading.Tasks; using Avalonia; using Avalonia.Controls; using Avalonia.Layout;
calendar.Editable = true;
calendar.EventDrop += async (sender, e) =>
{
    bool ok = await ConfirmAsync(this, $"Move \"{e.Event.Title}\" to {e.Event.Start:g}?");
    if (!ok) e.Revert();
};
```

```csharp [WinForms]
calendar.Editable = true;
calendar.EventDrop += (sender, e) =>
{
    DialogResult answer = MessageBox.Show(
        $"Move \"{e.Event.Title}\" to {e.Event.Start:g}?",
        "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
    if (answer != DialogResult.Yes) e.Revert();
};
```

```csharp [WPF]
calendar.Editable = true;
calendar.EventDrop += (sender, e) =>
{
    MessageBoxResult answer = MessageBox.Show(
        $"Move \"{e.Event.Title}\" to {e.Event.Start:g}?",
        "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
    if (answer != MessageBoxResult.Yes) e.Revert();
};
```

:::

The Avalonia example uses this method of the window:

```csharp
private static Task<bool> ConfirmAsync(Window owner, string message)
{
    var dialog = new Window
    {
        Title = "Confirm",
        SizeToContent = SizeToContent.WidthAndHeight,
        WindowStartupLocation = WindowStartupLocation.CenterOwner,
        CanResize = false,
    };
    var yes = new Button { Content = "Yes", MinWidth = 80 };
    var no = new Button { Content = "No", MinWidth = 80 };
    yes.Click += (s, a) => dialog.Close(true);
    no.Click += (s, a) => dialog.Close(false);

    var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
    buttons.Children.Add(yes);
    buttons.Children.Add(no);
    var panel = new StackPanel { Margin = new Thickness(16), Spacing = 12 };
    panel.Children.Add(new TextBlock { Text = message });
    panel.Children.Add(buttons);
    dialog.Content = panel;

    return dialog.ShowDialog<bool>(owner);   // closing with the title bar button returns false
}
```

Resizing works the same way: call `e.Revert()` in `EventResize`.

## Save the change

Dragging changes the event inside the calendar. The `EventInput` objects you passed and your database do not change, so save the new values in `EventDrop` and `EventResize`. This code is the same for all three UIs; `SaveToDatabase` stands for your own method.

```csharp
void SaveOrRevert(EventChangeEventArgs e)
{
    try
    {
        SaveToDatabase(e.Event);   // write e.Event.Id, Start, End (and ResourceIds)
    }
    catch (Exception)
    {
        e.Revert();                // saving failed: put the calendar back as well
    }
}

calendar.EventDrop += (sender, e) => SaveOrRevert(e);
calendar.EventResize += (sender, e) => SaveOrRevert(e);
```

## How it works

- [`EventDrop` and `EventResize`](../reference/notifications.md) are raised after the change. Their argument (`EventChangeEventArgs`) has:

  | Member | Content |
  |---|---|
  | `Event` | The event after the change |
  | `OldEvent` | The event before the change |
  | `Delta` | How far the event was moved (`EventDrop`); zero for a resize |
  | `StartDelta` / `EndDelta` | How far the start / the end moved in a resize; otherwise zero |
  | `OldResource` / `NewResource` | The resources when the event was moved to another resource (since v1.4); otherwise `null` |
  | `View` | The current view |
  | `Revert()` | Undoes the change: the event gets its old dates (and resources) back |

- `Revert()` may be called after the handler has returned, for example after an `await`, as the Avalonia example does.
- The amounts are a [`CalendarDuration`](../reference/duration-object.md) whose value is in `Seconds` (moving one day later gives `Seconds` = 86400 and `Days` = 0). They are negative for a move to an earlier time. Convert with `TimeSpan.FromSeconds(e.Delta.Seconds)`.

## Notes

- `e.Event.Id` is `EventInput.Id` as a string. Always give your events the key of your own data as `Id`, so that you can find the record to update.
- `End` is exclusive. For an all-day event it is 00:00 of the day after the last day. Dates are wall-clock times (`Kind=Unspecified`).
- `EventDrop` is also raised when the user drags an event and drops it at its original position. Check `e.Delta.IsZero` (and `e.NewResource`) if you want to skip that case.
- If you pass an `ObservableCollection<EventInput>`, also update the matching `EventInput` in the collection. Otherwise the event jumps back the next time the collection changes. [Tutorial 5](../tutorial/05-data.md) shows this.
- To refuse positions while the user is still dragging, use a constraint instead ([Drag constraints](./drag-constraints.md)).

## See also

- [Drag and resize](./drag-and-resize.md)
- [Drag constraints](./drag-constraints.md)
- [Tutorial 5: Keep your data in sync](../tutorial/05-data.md)
- [Notifications](../reference/notifications.md)
