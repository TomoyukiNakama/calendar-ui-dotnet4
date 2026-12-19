# Methods

This page lists the methods you call on the calendar from code: moving between dates, changing events, setting
options, clearing the selection, opening and closing resources, and a few helpers for the toolbar and for drawing.

## Where the methods are

There are two objects to call:

- **The control** — `EventCalendar` in Avalonia and WPF, `EventCalendarControl` in WinForms. It has the methods
  you need most often (navigation and events).
- **`calendar.Engine`** — a `CalendarEngine` (namespace `CalendarUI`). It is the same type in all three UIs and has
  every method, including the ones the controls do not repeat (options, selection, resources, refetching).

A method that exists on both does the same thing: the control passes the call on to its `Engine`. In the examples,
`calendar` is the control and `engine` is `calendar.Engine`.

Dates are wall-clock times (`DateTime` with `Kind=Unspecified`). They are not converted between time zones. The only
exception is a `DateTime` with `Kind=Utc`, which is converted to local time.

## All methods

"yes" means the method exists on that object; "—" means it does not.

| Method | What it does | Avalonia | WinForms | WPF | `Engine` |
|---|---|---|---|---|---|
| [`Next`](#next) | Go to the next period | yes | yes | yes | yes |
| [`Prev`](#prev) | Go to the previous period | yes | yes | yes | yes |
| [`GotoDate`](#gotodate) | Go to the period that contains a date | yes | yes | yes | yes |
| [`GotoToday`](#gototoday) | Go to today | yes | yes | yes | yes |
| [`View`](#view) (property) | Switch the view | yes | yes | yes | option `View` |
| [`AddEvent`](#addevent) | Add one event | yes | yes | yes | yes |
| [`UpdateEvent`](#updateevent) | Replace the event with the same id | yes | yes | yes | yes |
| [`RemoveEventById`](#removeeventbyid) | Remove an event | yes | yes | yes | yes |
| [`GetEvents`](#getevents) | All events the calendar holds | yes | yes | yes | yes |
| [`GetEventById`](#geteventbyid) | One event by its id | yes | yes | yes | yes |
| [`RefetchEventsAsync`](#refetcheventsasync) | Load the events from the event sources again | — | — | — | yes |
| [`SetOption`](#setoption) | Set one option | — | — | — | yes |
| [`SetOptions`](#setoptions) | Set several options at once | — | — | — | yes |
| [`GetOption`](#getoption) | Read the value an option has in the current view | — | — | — | yes |
| [`ResetOption`](#resetoption) | Put an option back to its default | — | — | — | yes |
| [`Batch`](#batch) | Make several changes with one update | — | — | — | yes |
| [`Unselect`](#unselect) | Clear the selection | — | — | — | yes |
| [`GetResourceById`](#getresourcebyid) | One resource by its id (since v1.4) | — | — | — | yes |
| [`SetResourceExpanded`](#setresourceexpanded) | Expand or collapse a resource (since v1.4) | — | — | — | yes |
| [`IsResourceExpanded`](#isresourceexpanded) | Whether a resource is expanded (since v1.4) | — | — | — | yes |
| [`OpenPopup`](#openpopup) | Open the "+N more" popup of a day | yes | yes | yes | — |
| [`ClosePopup`](#closepopup) | Close the "+N more" popup | yes | yes | yes | — |
| [`ClickToolbarItem`](#clicktoolbaritem) | Press a toolbar button by name | — | yes | yes | — |
| [`Redraw`](#redraw) | Draw the view again | — | — (`Invalidate`) | yes | — |
| [`PerformCalendarLayout`](#performcalendarlayout) | Calculate the layout now | — | yes | — | — |
| [`ToolbarItemAt`](#toolbaritemat) | The toolbar item at a point | — | yes | — | — |

More members of `Engine` (read-only state and helpers) are listed [at the end of the page](#engine).

## Next

```csharp
public void Next()
```

Moves forward by one step. The step is the option `DateIncrement`; when that is not set, it is the duration of the
view (one month in `dayGridMonth`, one week in `timeGridWeek`). Days hidden with `HiddenDays` are skipped.

On: the three controls and `Engine`.

```csharp
calendar.Next();
```

`Next` and `Prev` called from code are not limited by `ValidRange`. Only the toolbar buttons are disabled at the
edge of the range. Check the date yourself if you need the limit.

## Prev

```csharp
public void Prev()
```

Moves back by one step. The step is decided the same way as for [`Next`](#next).

On: the three controls and `Engine`.

```csharp
calendar.Prev();
```

## GotoDate

```csharp
public void GotoDate(DateTime? date = null)
```

Shows the period that contains `date`: the month in a month view, the week in a week view, and so on. The time of
day is ignored. With `null`, or without an argument, it goes to today. The method sets the option `Date`.

On: the three controls and `Engine`.

```csharp
calendar.GotoDate(new DateTime(2027, 4, 1));

DateTime current = calendar.Engine.Date;   // the date the calendar is on now (at midnight)
```

## GotoToday

```csharp
public void GotoToday()
```

Shows the period that contains today. It is the same as `GotoDate()` without an argument.

On: the three controls and `Engine`.

```csharp
calendar.GotoToday();
```

## View

There is no method for switching the view. Set the `View` property of the control to a view name. The names of the
built-in views are constants of `BuiltInViews`; the list is in [View](view-object.md).

```csharp
calendar.View = BuiltInViews.TimeGridWeek;   // the same as "timeGridWeek"
```

On `Engine`, the view is the option `View`:

```csharp
calendar.Engine.SetOption(CalendarOptionKeys.View, BuiltInViews.ListWeek);
```

An unknown name throws `InvalidOperationException`. Switching the view does not change the date the calendar is on.

## AddEvent

```csharp
public CalendarEvent AddEvent(EventInput input)
```

Adds one event and returns it as a `CalendarEvent` (the event as the calendar keeps it). Returns `null`, and adds
nothing, when `input.Start` is not set.

On: the three controls and `Engine`.

```csharp
CalendarEvent added = calendar.AddEvent(new EventInput
{
    Id = "42", Title = "Interview",
    Start = new DateTime(2026, 12, 11, 15, 0, 0), End = new DateTime(2026, 12, 11, 16, 0, 0),
});
```

`AddEvent`, `UpdateEvent` and `RemoveEventById` change the events inside the calendar. They do not change the list
you gave to `Events` (Avalonia, WPF) / `CalendarEvents` (WinForms). When you assign a new list, or the
`ObservableCollection` you gave changes, the calendar builds all events again from that list and the changes made
with these methods are lost. Use either your list or the methods, not both. The properties of `EventInput` and
`CalendarEvent` are described in [Event](event-object.md).

## UpdateEvent

```csharp
public CalendarEvent UpdateEvent(EventInput input)

// Engine only
public CalendarEvent UpdateEvent(CalendarEvent @event)
```

Replaces the event that has the same `Id` with the given one, and returns the new event. Returns `null` when
`input.Id` is not set, when there is no event with that id, or when `input.Start` is not set.

This is a replacement, not a merge: a property you leave out of the `EventInput` goes back to its default. To change
only some properties, take the current event, turn it into an `EventInput` with `ToInput()`, change it and pass it
back.

On: the three controls and `Engine`. The overload that takes a `CalendarEvent` is on `Engine` only.

```csharp
CalendarEvent current = calendar.GetEventById("42");
if (current != null)
{
    EventInput input = current.ToInput();
    input.Title = "Interview (extended)";
    input.End = current.End.AddMinutes(30);
    calendar.UpdateEvent(input);
}
```

## RemoveEventById

```csharp
public void RemoveEventById(string id)
```

Removes the event with this id. Does nothing when there is none. The id is a string: an event created with
`Id = 42` has the id `"42"`.

On: the three controls and `Engine`.

```csharp
calendar.RemoveEventById("42");
```

## GetEvents

```csharp
public IReadOnlyList<CalendarEvent> GetEvents()
```

Returns a copy of the list of all events the calendar holds, in the order they were added or loaded. The list is
not filtered by `EventFilter` and not limited to the dates on screen.

On: the three controls and `Engine`.

```csharp
foreach (CalendarEvent ev in calendar.GetEvents())
{
    Debug.WriteLine(ev.Id + ": " + ev.Title + " " + ev.Start + " - " + ev.End);
}
```

## GetEventById

```csharp
public CalendarEvent GetEventById(string id)
```

Returns the event with this id, or `null` when there is none.

On: the three controls and `Engine`.

```csharp
CalendarEvent ev = calendar.GetEventById("42");
```

## RefetchEventsAsync

```csharp
public Task RefetchEventsAsync()
```

Asks the event sources (option `EventSources`) for the events of the displayed range again, even when that range
was already loaded. The returned task completes when all sources have answered. Without event sources it does
nothing.

On: `Engine` only.

```csharp
await calendar.Engine.RefetchEventsAsync();
```

The loaded events replace the events the calendar holds, so changes made with `AddEvent` and the results of drags
that you did not save are gone afterwards. Loading on demand is explained in
[tutorial step 6](../tutorial/06-loading.md).

## SetOption

```csharp
public void SetOption<T>(CalendarOption<T> option, T value)
```

Sets one option. `option` is one of the fields of `CalendarOptionKeys`; a value of the wrong type does not compile.
The display is updated right away.

On: `Engine` only. Options that are also properties of the control (`Editable`, `SlotDuration` and others) can be
set there instead.

```csharp
CalendarEngine engine = calendar.Engine;

engine.SetOption(CalendarOptionKeys.NowIndicator, true);
engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

- `SetOption` means "use this value in every view": values set for single views (`Views[name]`) for that option
  are removed.
- Setting `Date` to `null` means today.
- In Avalonia and WPF, a value set through `Engine` does not show up in the property of the control (only `View`
  does). Read it back with [`GetOption`](#getoption).

All options are listed in [Options](../options/index.md).

## SetOptions

```csharp
public void SetOptions(Action<CalendarOptions> configure)
```

Sets several options and updates the display once at the end. The argument of your function is a `CalendarOptions`
with one property per option.

On: `Engine` only.

```csharp
calendar.Engine.SetOptions(o =>
{
    o.Editable = true;
    o.Selectable = true;
    o.SnapDuration = TimeSpan.FromMinutes(15);
    o.DayMaxEvents = true;
});
```

Unlike `SetOption`, assigning a property here keeps values that were set for single views. `o.Views[name]` gives
the options of one view:

```csharp
calendar.Engine.SetOptions(o =>
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.DayMaxEvents, true));
```

## GetOption

```csharp
public T GetOption<T>(CalendarOption<T> option)
```

Returns the value the option has in the current view, after everything is taken into account: the value set for
the view, the value set for all views, the default of the view, the default of the option.

On: `Engine` only.

```csharp
CalendarDuration slot = calendar.Engine.GetOption(CalendarOptionKeys.SlotDuration);
bool editable = calendar.Engine.GetOption(CalendarOptionKeys.Editable);
```

Reading a property of `Engine.Options` (for example `engine.Options.SlotDuration`) gives only the value set for all
views, or the default of the option. Use `GetOption` when you want what is actually displayed.

## ResetOption

```csharp
public void ResetOption(CalendarOption option)
```

Puts the option back to its default, in every view. Resetting `Date` goes to today.

On: `Engine` only.

```csharp
calendar.Engine.ResetOption(CalendarOptionKeys.SlotDuration);
```

## Batch

```csharp
public void Batch(Action action)
```

Runs your action and recalculates the calendar once at the end, however many options and dates the action changed.
`DatesSet` is raised once, for the final range. [`SetOptions`](#setoptions) is the same thing with the options
passed in.

On: `Engine` only.

```csharp
CalendarEngine engine = calendar.Engine;
engine.Batch(() =>
{
    engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridDay);
    engine.GotoDate(new DateTime(2026, 12, 10));
});
```

## Unselect

```csharp
public void Unselect()
```

Clears the selection the user made by dragging (option `Selectable`) and raises `Unselected`. Does nothing when
nothing is selected.

On: `Engine` only.

```csharp
calendar.Engine.Unselect();
```

## GetResourceById

```csharp
public CalendarResource GetResourceById(string id)
```

Returns the resource with this id, or `null` when there is none. Children of nested resources are found too.
Since v1.4.

On: `Engine` only. `Engine.Resources` gives all resources, each one followed by its children.

```csharp
CalendarResource room = calendar.Engine.GetResourceById("a");
```

## SetResourceExpanded

```csharp
public void SetResourceExpanded(CalendarResource resource, bool expanded)
```

Shows (`true`) or hides (`false`) the children of a resource in resource timeline views, as the button in its row
does. Raises `ResourceExpandChanged` when the state changes. Throws `ArgumentNullException` when `resource` is
`null`. Since v1.4.

On: `Engine` only.

```csharp
CalendarEngine engine = calendar.Engine;
CalendarResource building = engine.GetResourceById("main");
if (building != null)
{
    engine.SetResourceExpanded(building, false);            // collapse
    bool expanded = engine.IsResourceExpanded(building);    // false
}
```

Giving the calendar a new list of resources puts every resource back to its initial state.

## IsResourceExpanded

```csharp
public bool IsResourceExpanded(CalendarResource resource)
```

Returns whether the children of the resource are shown in resource timeline views. Before anyone opens or closes
the resource, this is its `Expanded` value, or the option `ResourcesInitiallyExpanded` when that is `null`.
Since v1.4.

On: `Engine` only. The example is under [`SetResourceExpanded`](#setresourceexpanded).

## OpenPopup

```csharp
public void OpenPopup(DateTime date)
```

Opens the popup that lists all events of a day, as a click on its "+N more" link does (day grid views with
`DayMaxEvents`). Nothing opens when the day is not on screen.

On: the three controls. The `PopupDate` property of the control gives the day whose popup is open, or `null`.

```csharp
calendar.DayMaxEvents = true;

calendar.OpenPopup(new DateTime(2026, 12, 17));
DateTime? open = calendar.PopupDate;
calendar.ClosePopup();
```

## ClosePopup

```csharp
public void ClosePopup()
```

Closes the "+N more" popup. Does nothing when none is open.

On: the three controls.

## ClickToolbarItem

```csharp
public bool ClickToolbarItem(string name)
```

Does what a click on a toolbar button does. `name` is the name used in `HeaderToolbar`: `prev`, `next`, `today`, a
view name, or the name of a custom button. Returns `false` when the toolbar has no such button or the button is
disabled.

On: the WinForms and WPF controls. The Avalonia control does not have it.

::: code-group

```csharp [Avalonia]
// No ClickToolbarItem: call the methods the buttons call
calendar.Next();
calendar.GotoToday();
calendar.View = BuiltInViews.TimeGridWeek;
```

```csharp [WinForms]
bool clicked = calendar.ClickToolbarItem("next");
```

```csharp [WPF]
bool clicked = calendar.ClickToolbarItem("next");
```

:::

## Redraw

```csharp
public void Redraw()
```

Draws the view again. You need it after changing data that your `CustomDrawEvent` handler uses; changes to events
and options redraw the calendar on their own.

On: the WPF control. The other two do it differently:

::: code-group

```csharp [Avalonia]
// No method for it. Keep what the drawing depends on in the event (ExtendedProps)
// and update the event: the calendar draws again.
CalendarEvent current = calendar.GetEventById("review");
if (current != null)
{
    EventInput input = current.ToInput();
    input.ExtendedProps["important"] = true;
    calendar.UpdateEvent(input);
}
```

```csharp [WinForms]
calendar.Invalidate();   // the method every WinForms control has
```

```csharp [WPF]
calendar.Redraw();
```

:::

## PerformCalendarLayout

```csharp
public void PerformCalendarLayout()
```

Calculates the positions of the toolbar and the view for the current size right now. The control does this by itself
before it paints, so you only need the method when you read the layout (`DayGridLayout`, `TimeGridLayout`,
`ListLayout`, `TimelineLayout`, `BodyBounds`) straight after a change.

On: the WinForms control only.

## ToolbarItemAt

```csharp
public ToolbarItem ToolbarItemAt(Point point)
```

Returns the toolbar item at a point in client coordinates of the control, or `null` when there is none. A
`ToolbarItem` has `Name`, `Kind`, `Text`, `ToolTip`, `IsEnabled` and `IsActive`.

On: the WinForms control only.

## Engine

`Engine` has more members than the methods above. These are the ones useful in an application.

| Member | Type | What it gives |
|---|---|---|
| `Options` | `CalendarOptions` | The options that were set. The controls have the same object as `calendar.Options` |
| `Date` | `DateTime` | The date the calendar is on (at midnight) |
| `View` | `CalendarView` | The current view: name, title and ranges. See [View](view-object.md) |
| `CurrentRange` / `ActiveRange` | `DateRange` | The period of the view / the range that is displayed. `Start` and `End`; the end is not included |
| `ViewDates` | `IReadOnlyList<DateTime>` | The displayed days, without hidden days |
| `Today` / `Now` | `DateTime` | Today at midnight / the current date and time |
| `Culture` | `CultureInfo` | The culture used for texts and formats |
| `FilteredEvents` | `IReadOnlyList<CalendarEvent>` | The events after `EventFilter`, in display order |
| `Selection` | `CalendarEvent` | The selected range as a temporary event (`Start`, `End`, `AllDay`), or `null` |
| `IsLoading` | `bool` | Whether event sources are being fetched |
| `Resources` | `IReadOnlyList<CalendarResource>` | All resources, each followed by its children (since v1.4) |
| `ViewResources` | `IReadOnlyList<CalendarResource>` | The resources the current resource view shows (since v1.4) |
| `Toolbar` | `ToolbarModel` | The toolbar items with their texts and states |
| `InvokeToolbarItem(item)` | method | Runs the action of a toolbar item |
| `GetButtonText(name)` | method, `string` | The text of a toolbar button, after `ButtonText` and the culture |
| `FormatEventTime(event, start, end)` | method, `string` | The time text of an event, formatted with `EventTimeFormat` |
| `EventContentText(event, start, end)` | method, `string` | The text the option `EventContent` gives for an event, or `null` |
| `FirstResourceOf(event)` | method, `CalendarResource` | The first resource an event belongs to, or `null` (since v1.4) |
| `ResourceLabelText(resource, date)` | method, `string` | The label of a resource, after `ResourceLabelContent` (since v1.4) |
| `Initialize()` | method | Raises the first `DatesSet` and starts loading. The controls call it; you do not need to |

`Engine` also has members that the controls use to draw and to pass on mouse input (`Interaction`,
`InteractionPreview`, `GhostEventId`, `PointerEvent`, `InteractionEvents`, `ViewDefinition`). An application does
not need them.

## Related pages

- [Notifications](notifications.md): what the calendar tells you
- [Event](event-object.md), [Resource](resource-object.md), [View](view-object.md)
- [Options](../options/index.md)
- [Differences between the UIs](../more/ui-differences.md)
