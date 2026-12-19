# Notifications

The calendar tells your application what happened through .NET events: the user clicked a date, dropped an event,
selected a range, the displayed dates changed. Because "event" already means an item on the calendar in this
documentation, these .NET events are called **notifications**.

You subscribe to them like to any .NET event:

```csharp
calendar.EventClick += (sender, e) => Debug.WriteLine(e.Event.Title);
```

## Where the notifications are

- **The control** (`EventCalendar` in Avalonia and WPF, `EventCalendarControl` in WinForms) has the eight
  notifications that are used most.
- **`calendar.Engine`** (`CalendarEngine`, the same in all three UIs) has seven of those (all but
  `CustomDrawEvent`) and more. The notifications of the control simply pass on the ones of `Engine`, so it does not
  matter where you subscribe.

One name differs: the notification for a finished selection is `Select` in Avalonia and WPF and `DatesSelected` in
WinForms, because every WinForms control already has a `Select()` method. On `Engine` it is `Select` in all UIs.

In Avalonia and WPF the notifications are plain .NET events too, not routed events. All dates in the arguments are
wall-clock times (`DateTime` with `Kind=Unspecified`), and an end is always exclusive.

## All notifications

"JavaScript" is the name of the matching callback in EventCalendar, the JavaScript library this one is modelled on.

| Notification | Raised when | Avalonia | WinForms | WPF | `Engine` | Arguments | JavaScript |
|---|---|---|---|---|---|---|---|
| [`DatesSet`](#datesset) | The displayed range changed | `DatesSet` | `DatesSet` | `DatesSet` | `DatesSet` | `DatesSetEventArgs` | `datesSet` |
| [`DateClick`](#dateclick) | A day or a time was clicked | `DateClick` | `DateClick` | `DateClick` | `DateClick` | `DateClickEventArgs` | `dateClick` |
| [`EventClick`](#eventclick) | An event was clicked | `EventClick` | `EventClick` | `EventClick` | `EventClick` | `CalendarEventEventArgs` | `eventClick` |
| [`EventDrop`](#eventdrop) | An event was dragged to a new place | `EventDrop` | `EventDrop` | `EventDrop` | `EventDrop` | `EventChangeEventArgs` | `eventDrop` |
| [`EventResize`](#eventresize) | An event was resized | `EventResize` | `EventResize` | `EventResize` | `EventResize` | `EventChangeEventArgs` | `eventResize` |
| [`Select`](#select) | A range was selected | `Select` | `DatesSelected` | `Select` | `Select` | `SelectEventArgs` | `select` |
| [`ResourceExpandChanged`](#resourceexpandchanged) | A resource was expanded or collapsed (since v1.4) | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandChanged` | `ResourceExpandEventArgs` | `resourceExpand` |
| [`CustomDrawEvent`](#customdrawevent) | An event is about to be drawn | `CustomDrawEvent` | `CustomDrawEvent` | `CustomDrawEvent` | — | `EventDrawingEventArgs` of the UI | — |
| [`EventDragStart`](#eventdragstart) | A drag started | — | — | — | `EventDragStart` | `CalendarEventEventArgs` | `eventDragStart` |
| [`EventDragStop`](#eventdragstop) | A drag ended or was cancelled | — | — | — | `EventDragStop` | `CalendarEventEventArgs` | `eventDragStop` |
| [`EventResizeStart`](#eventresizestart) | A resize started | — | — | — | `EventResizeStart` | `CalendarEventEventArgs` | `eventResizeStart` |
| [`EventResizeStop`](#eventresizestop) | A resize ended or was cancelled | — | — | — | `EventResizeStop` | `CalendarEventEventArgs` | `eventResizeStop` |
| [`EventPointerEnter`](#eventpointerenter) | The pointer moved onto an event | — | — | — | `EventPointerEnter` | `CalendarEventEventArgs` | `eventMouseEnter` |
| [`EventPointerLeave`](#eventpointerleave) | The pointer left an event | — | — | — | `EventPointerLeave` | `CalendarEventEventArgs` | `eventMouseLeave` |
| [`Unselected`](#unselected) | The selection was cleared | — | — | — | `Unselected` | `EventArgs` | `unselect` |
| [`Loading`](#loading) | Loading from event sources started or finished | — | — | — | `Loading` | `LoadingEventArgs` | `loading` |
| [`EventSourceFailed`](#eventsourcefailed) | An event source threw an exception | — | — | — | `EventSourceFailed` | `EventSourceFailedEventArgs` | — |
| [`StateChanged`](#statechanged) | Anything the calendar displays changed | — | — | — | `StateChanged` | `EventArgs` | — |

All argument types except `EventDrawingEventArgs` are in the namespace `CalendarUI` and are the same in the three
UIs.

## DatesSet

Raised when the range of dates on screen changes: after `Next`, `Prev`, `GotoDate`, a toolbar button, or a change of
view that shows other dates. It is not raised when the range stays the same — switching from `timeGridWeek` to
`listWeek` within one week raises nothing.

On: the three controls and `Engine`. JavaScript: `datesSet`.

| Member of `DatesSetEventArgs` | Type | Meaning |
|---|---|---|
| `Start` | `DateTime` | The first displayed day |
| `End` | `DateTime` | The day after the last displayed day (exclusive) |
| `StartStr` / `EndStr` | `string` | `Start` / `End` as text, like `2026-11-29T00:00:00` |
| `View` | `CalendarView` | The view after the change. See [View](view-object.md) |

```csharp
calendar.DatesSet += (sender, e) =>
{
    // The days from e.Start up to, but not including, e.End are displayed
    Debug.WriteLine(e.View.Type + ": " + e.Start + " - " + e.End + " / " + e.View.Title);
};
```

In the month view, `Start` and `End` include the days of the neighbouring months that are shown (December 2026 with
weeks starting on Sunday gives November 29 and January 3). The month itself is `e.View.CurrentStart` and
`e.View.CurrentEnd`.

The first `DatesSet` comes when the control appears. Subscribe before that, for example in the constructor of your
window or form.

| UI | First `DatesSet` |
|---|---|
| Avalonia | When the control is attached to the visual tree |
| WinForms | When the handle of the control is created |
| WPF | When the control is loaded (`Loaded`) |

## DateClick

Raised when the user clicks an empty place: a day cell, the all-day row, a time slot, or a place in a timeline.
Nothing needs to be switched on for it.

On: the three controls and `Engine`. JavaScript: `dateClick`.

| Member of `DateClickEventArgs` | Type | Meaning |
|---|---|---|
| `Date` | `DateTime` | The clicked day at midnight. In time slots, the clicked time rounded down to the step of `SnapDuration` |
| `DateStr` | `string` | `Date` as text in the form `yyyy-MM-ddTHH:mm:ss` |
| `AllDay` | `bool` | `true` when a day was clicked (day cell, all-day row, timeline with a column per day), `false` for a time |
| `View` | `CalendarView` | The current view |
| `Resource` | `CalendarResource` | In resource views, the resource of the clicked column or row (since v1.4); otherwise `null` |

```csharp
calendar.DateClick += (sender, e) =>
{
    Debug.WriteLine(e.DateStr + " allDay=" + e.AllDay + " view=" + e.View.Type);
};
```

- With `Selectable` on, a click without movement is still a `DateClick`; moving `SelectMinDistance` or more starts a
  selection.
- A click on a day outside `ValidRange` raises nothing.
- List views have no date clicks.

## EventClick

Raised when the user clicks an event. A press that moves less than `EventDragMinDistance` counts as a click, also
on an event that can be dragged. Rows of list views and the events in the "+N more" popup can be clicked too.

On: the three controls and `Engine`. JavaScript: `eventClick`.

| Member of `CalendarEventEventArgs` | Type | Meaning |
|---|---|---|
| `Event` | `CalendarEvent` | The clicked event. See [Event](event-object.md) |
| `View` | `CalendarView` | The current view |

```csharp
calendar.EventClick += (sender, e) =>
{
    Debug.WriteLine(e.Event.Id + ": " + e.Event.Title + " " + e.Event.Start + " - " + e.Event.End);
};
```

## EventDrop

Raised after the user dragged an event to another day, time or resource and released it (option `Editable`). When
your handler runs, the event inside the calendar already has its new dates. The list you gave to the calendar is
not changed: save the change here.

On: the three controls and `Engine`. JavaScript: `eventDrop`.

| Member of `EventChangeEventArgs` | Type | Meaning |
|---|---|---|
| `Event` | `CalendarEvent` | The event after the change |
| `OldEvent` | `CalendarEvent` | The event before the change |
| `Delta` | `CalendarDuration` | How far the event was moved. Zero in `EventResize` |
| `StartDelta` | `CalendarDuration` | How far the start moved in a resize from the start; otherwise zero |
| `EndDelta` | `CalendarDuration` | How far the end moved in a resize from the end; otherwise zero |
| `OldResource` / `NewResource` | `CalendarResource` | The resource the event was dragged from / to, when it was dragged to another one (since v1.4). Both `null` otherwise |
| `View` | `CalendarView` | The current view |
| `Revert()` | method | Undoes the change: the event gets its old dates (and resource) back |

The deltas hold the amount in `Seconds` (one day later is `Seconds == 86400`, `Days` stays 0); moving back gives a
negative value. See [Duration](duration-object.md).

```csharp
calendar.EventDrop += (sender, e) =>
{
    TimeSpan movedBy = TimeSpan.FromSeconds(e.Delta.Seconds);
    Debug.WriteLine(e.Event.Title + ": " + e.OldEvent.Start + " -> " + e.Event.Start + " (" + movedBy + ")");
    if (e.NewResource != null)
    {
        Debug.WriteLine("  " + e.OldResource.Title + " -> " + e.NewResource.Title);
    }
};
```

- `Revert()` may be called later, for example after a confirmation dialog was closed.
- The notification is also raised when the event was dragged and released at its old place; `e.Delta.IsZero` (and
  `e.NewResource`) tell you whether it moved.
- It is not raised when the user presses Esc or releases at a place a constraint refused.

A complete example with a confirmation is in [Confirm and revert](../examples/confirm-and-revert.md).

## EventResize

Raised after the user changed the length of an event by dragging one of its ends (option `Editable`). The arguments
are an `EventChangeEventArgs`, the same type as for [`EventDrop`](#eventdrop): `EndDelta` says how far the end
moved, `StartDelta` how far the start moved (with `EventResizableFromStart`), and `Delta` is zero.

On: the three controls and `Engine`. JavaScript: `eventResize`.

```csharp
calendar.EventResize += (sender, e) =>
{
    TimeSpan endBy = TimeSpan.FromSeconds(e.EndDelta.Seconds);
    Debug.WriteLine(e.Event.Title + ": ends " + e.Event.End + " (" + endBy.TotalMinutes + " min)");
};
```

## Select

Raised when the user finished selecting days or times by dragging over an empty place (option `Selectable`). The
name of the notification on the control differs between the UIs:

::: code-group

```csharp [Avalonia]
calendar.Selectable = true;
calendar.Select += (sender, e) => Debug.WriteLine(e.Start + " - " + e.End);
```

```csharp [WinForms]
calendar.Selectable = true;
calendar.DatesSelected += (sender, e) => Debug.WriteLine(e.Start + " - " + e.End);
```

```csharp [WPF]
calendar.Selectable = true;
calendar.Select += (sender, e) => Debug.WriteLine(e.Start + " - " + e.End);
```

:::

On: the three controls (`Select` in Avalonia and WPF, `DatesSelected` in WinForms) and `Engine` (`Select` in every
UI). JavaScript: `select`.

| Member of `SelectEventArgs` | Type | Meaning |
|---|---|---|
| `Start` | `DateTime` | The start of the selection |
| `End` | `DateTime` | The end of the selection, exclusive. For days: midnight after the last selected day |
| `StartStr` / `EndStr` | `string` | `Start` / `End` as text in the form `yyyy-MM-ddTHH:mm:ss` |
| `AllDay` | `bool` | `true` when days were selected, `false` when times were selected |
| `View` | `CalendarView` | The current view |
| `Resource` | `CalendarResource` | In resource views, the resource the selection was made in (since v1.4); otherwise `null` |

The selection stays highlighted until it is cleared. To create an event from it and clear it, the same code works
in all UIs when you subscribe on `Engine`:

```csharp
CalendarEngine engine = calendar.Engine;
engine.Select += (sender, e) =>
{
    engine.AddEvent(new EventInput
    {
        Id = Guid.NewGuid().ToString(),
        Title = "New event",
        Start = e.Start,
        End = e.End,
        AllDay = e.AllDay,
        ResourceIds = e.Resource != null ? new object[] { e.Resource.Id } : null,
    });
    engine.Unselect();
};
```

## ResourceExpandChanged

Raised when a resource with children is expanded or collapsed in a resource timeline view, by its button or by
`Engine.SetResourceExpanded`. Since v1.4.

On: the three controls and `Engine`. JavaScript: `resourceExpand`.

| Member of `ResourceExpandEventArgs` | Type | Meaning |
|---|---|---|
| `Resource` | `CalendarResource` | The resource that was expanded or collapsed. See [Resource](resource-object.md) |
| `Expanded` | `bool` | `true` when its children are now shown |
| `View` | `CalendarView` | The current view |

```csharp
calendar.ResourceExpandChanged += (sender, e) =>
    Debug.WriteLine(e.Resource.Title + ": " + (e.Expanded ? "expanded" : "collapsed"));
```

## CustomDrawEvent

Raised just before an event is drawn. Draw the event yourself inside `e.Bounds` and set `e.Handled = true`; events
you do not handle are drawn as usual. It is raised for every part of an event in day cells, the time grid, the
"+N more" popup and timelines, but not for rows of list views and not for background events.

On: the three controls. Not on `Engine`. No counterpart in JavaScript.

The argument type has the same name, `EventDrawingEventArgs`, in the three UIs, but each UI has its own type with
its own drawing types:

| Member | Avalonia | WinForms | WPF | Meaning |
|---|---|---|---|---|
| Drawing target | `Context` (`DrawingContext`) | `Graphics` (`System.Drawing.Graphics`) | `Context` (`DrawingContext`) | Draw here |
| `Bounds` | `Avalonia.Rect` | `System.Drawing.Rectangle` | `System.Windows.Rect` | The area of the event |
| `Event` | `CalendarEvent` | `CalendarEvent` | `CalendarEvent` | The event to draw |
| `Title` | `string` | `string` | `string` | Its title, or the text of the option `EventContent` |
| `TimeText` | `string` | `string` | `string` | Its formatted time; empty for all-day events and when `EventContent` gave the text |
| `Background` / `Foreground` | `IBrush` | `Color` | `Brush` | The colors the built-in drawing would use |
| `IsTimed` | `bool` | `bool` | `bool` | `true` for the tall box in the time slots of a time grid, `false` for horizontal bars |
| `Handled` | `bool` | `bool` | `bool` | Set to `true` to skip the built-in drawing |

::: code-group

```csharp [Avalonia]
// using System.Globalization; using Avalonia; using Avalonia.Media;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // other events: built-in drawing

    e.Context.FillRectangle(Brushes.Gold, e.Bounds);
    var text = new FormattedText("★ " + e.Title, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(calendar.FontFamily, FontStyle.Normal, FontWeight.Normal, FontStretch.Normal),
        calendar.FontSize * 0.85, Brushes.Black);
    using (e.Context.PushClip(e.Bounds))
    {
        e.Context.DrawText(text, new Point(e.Bounds.X + 4, e.Bounds.Y + 1));
    }
    e.Handled = true;
};
```

```csharp [WinForms]
// using System.Drawing; using System.Windows.Forms;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // other events: built-in drawing

    e.Graphics.FillRectangle(Brushes.Gold, e.Bounds);
    TextRenderer.DrawText(e.Graphics, "★ " + e.Title, calendar.Font, e.Bounds, Color.Black,
        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    e.Handled = true;
};
```

```csharp [WPF]
// using System; using System.Globalization; using System.Windows; using System.Windows.Media;
calendar.CustomDrawEvent += (sender, e) =>
{
    if (!e.Event.ExtendedProps.ContainsKey("important")) return;   // other events: built-in drawing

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
    e.Handled = true;
};
```

:::

The handler runs on every paint, so keep it fast. More about custom drawing is in
[Theming](../more/theming.md) and [Custom event content](../examples/custom-event-content.md).

## EventDragStart

Raised when a drag of an event really starts, that is, once the pointer moved `EventDragMinDistance` with the
button down. `e.Event` is the event being dragged.

On: `Engine` only. JavaScript: `eventDragStart`. Arguments: `CalendarEventEventArgs` (`Event`, `View`).

```csharp
calendar.Engine.EventDragStart += (sender, e) => Debug.WriteLine("drag start: " + e.Event.Title);
```

A drag raises the notifications in this order: `EventDragStart`, `EventDragStop`, then the event changes, then
`EventDrop`.

## EventDragStop

Raised when a drag ends: the user released the event, pressed Esc, or the drag was refused. It comes before the
event is changed and before `EventDrop`, so `e.Event` still has the old dates. After a cancelled drag this is the
last notification.

On: `Engine` only. JavaScript: `eventDragStop`. Arguments: `CalendarEventEventArgs`.

```csharp
calendar.Engine.EventDragStop += (sender, e) => Debug.WriteLine("drag stop: " + e.Event.Title);
```

## EventResizeStart

Raised when a resize of an event starts, once the pointer moved `EventDragMinDistance`.

On: `Engine` only. JavaScript: `eventResizeStart`. Arguments: `CalendarEventEventArgs`.

```csharp
calendar.Engine.EventResizeStart += (sender, e) => Debug.WriteLine("resize start: " + e.Event.Title);
```

## EventResizeStop

Raised when a resize ends or is cancelled, before the event is changed and before `EventResize`. `e.Event` still
has the old dates.

On: `Engine` only. JavaScript: `eventResizeStop`. Arguments: `CalendarEventEventArgs`.

```csharp
calendar.Engine.EventResizeStop += (sender, e) => Debug.WriteLine("resize stop: " + e.Event.Title);
```

## EventPointerEnter

Raised when the pointer moves onto an event. Use it, for example, to show details in a status bar.

On: `Engine` only. JavaScript: `eventMouseEnter`. Arguments: `CalendarEventEventArgs`.

```csharp
calendar.Engine.EventPointerEnter += (sender, e) => Debug.WriteLine("over: " + e.Event.Title);
```

## EventPointerLeave

Raised when the pointer leaves an event. When the pointer goes straight from one event to another, you get
`EventPointerLeave` for the first and then `EventPointerEnter` for the second.

On: `Engine` only. JavaScript: `eventMouseLeave`. Arguments: `CalendarEventEventArgs`.

```csharp
calendar.Engine.EventPointerLeave += (sender, e) => Debug.WriteLine("left: " + e.Event.Title);
```

## Unselected

Raised when the selection is cleared:

- by a click somewhere else in the calendar, while `UnselectAuto` is `true` (the default),
- when a new drag, resize or selection starts,
- by `Engine.Unselect()`.

On: `Engine` only. JavaScript: `unselect`. Arguments: `EventArgs` (no data).

```csharp
calendar.Engine.Unselected += (sender, e) => Debug.WriteLine("selection cleared");
```

## Loading

Raised when loading from the event sources (option `EventSources`) starts, with `IsLoading == true`, and again when
all running loads have finished, with `IsLoading == false`. `Engine.IsLoading` gives the current state.

On: `Engine` only. JavaScript: `loading`.

| Member of `LoadingEventArgs` | Type | Meaning |
|---|---|---|
| `IsLoading` | `bool` | `true` when loading started, `false` when everything has finished |

```csharp
calendar.Engine.Loading += (sender, e) => Debug.WriteLine(e.IsLoading ? "loading..." : "done");
```

## EventSourceFailed

Raised when an event source throws an exception while loading. The events of the other sources are still shown.

On: `Engine` only. No counterpart in JavaScript.

| Member of `EventSourceFailedEventArgs` | Type | Meaning |
|---|---|---|
| `Source` | `IEventSource` | The event source that failed |
| `Exception` | `Exception` | What it threw |

```csharp
calendar.Engine.EventSourceFailed += (sender, e) => Debug.WriteLine("loading failed: " + e.Exception.Message);
```

## StateChanged

Raised after anything changed that the calendar displays: an option, the date, the events, the selection, a drag
in progress. The controls redraw on it. It carries no data and is raised often, so an application rarely needs it;
prefer the specific notifications above.

On: `Engine` only. No counterpart in JavaScript. Arguments: `EventArgs`.

## Callbacks that are options

A few things that you might expect here are options that take a function, not notifications. They are set with
`Engine.SetOptions` and described in [Options](../options/index.md):

| Option | Called |
|---|---|
| `DragConstraint` / `ResizeConstraint` / `SelectConstraint` | While dragging, to ask whether a position is allowed |
| `NoEventsClick` | When the "No events" text of a list view is clicked |
| `EventFilter`, `EventOrder` | To decide which events are shown and in which order |
| `EventContent`, `MoreLinkContent`, `WeekNumberContent`, `ResourceLabelContent` | To produce a text |

## Related pages

- [Methods](methods.md)
- [Event](event-object.md), [Resource](resource-object.md), [View](view-object.md), [Duration](duration-object.md)
- [Tutorial: React to clicks](../tutorial/03-clicks.md) and [Drag, resize and select](../tutorial/04-editing.md)
- [Differences between the UIs](../more/ui-differences.md)
