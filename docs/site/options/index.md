# Setting options

Everything the calendar shows and does is controlled by **options**: which view is shown, where the week starts, whether events can be dragged, how dates are written. This page explains how to set an option, how the calendar decides which value to use, and lists every option.

The option types (`CalendarOptionKeys`, `CalendarDuration`, `DateFormat` ...) are in the namespace `CalendarUI`. Put `using CalendarUI;` at the top of your file. In the examples of this section, `calendar` is the control (`EventCalendar` in Avalonia and WPF, `EventCalendarControl` in WinForms) and `engine` is `calendar.Engine`.

## Three ways to set an option

| Way | Use it for |
|---|---|
| A property of the control, or a XAML attribute | The options used most often. Works in XAML and in the designer |
| `Engine.SetOption` / `Engine.SetOptions` | Every option, from code |
| Per-view options (`Views`) | A value that applies to one view only |

Whichever way you use, the display is updated at once.

### Control properties and XAML attributes

About half of the options are also properties of the control, with the same name in all three UIs. Each option's section says whether it has one.

::: code-group

```csharp [Avalonia]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.Editable = true;
calendar.EventColor = "#0984E3";
```

```csharp [WinForms]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.Editable = true;
calendar.EventColor = Color.FromArgb(0x09, 0x84, 0xE3);   // System.Drawing.Color
```

```csharp [WPF]
calendar.View = BuiltInViews.TimeGridWeek;
calendar.FirstDay = DayOfWeek.Monday;
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.Editable = true;
calendar.EventColor = "#0984E3";
```

:::

In Avalonia and WPF the same properties can be written as XAML attributes. In WinForms they appear in the property grid of the designer (see [Designer support](../more/designer.md)).

::: code-group

```xml [Avalonia (.axaml)]
<!-- xmlns:cal="clr-namespace:CalendarUI.Avalonia;assembly=CalendarUI.Avalonia" -->
<cal:EventCalendar x:Name="Calendar"
                   View="timeGridWeek" FirstDay="Monday"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00"
                   Editable="True" EventColor="#0984E3" />
```

```xml [WPF (.xaml)]
<!-- xmlns:cal="urn:calendarui-wpf" -->
<cal:EventCalendar x:Name="Calendar"
                   View="timeGridWeek" FirstDay="Monday"
                   SlotMinTime="08:00:00" SlotMaxTime="20:00:00"
                   Editable="True" EventColor="#0984E3" />
```

:::

The type of a control property is sometimes simpler than the type of the option:

| Option type | Type of the control property |
|---|---|
| `CalendarDuration` (`SlotDuration`, `SlotMinTime`, `SlotMaxTime`, `ScrollTime`) | `TimeSpan`. In XAML: `"08:00:00"` |
| A color as `string` (`EventColor`, `EventTextColor`, `SelectBackgroundColor`) | Avalonia and WPF: `string` (`"#0984E3"`). WinForms: `System.Drawing.Color` (`Color.Empty` means "not set") |
| A text as `string` (`AllDayContent`, `NoEventsContent`) | `string`. An empty string means the built-in text |
| `HeaderToolbar` | `HeaderToolbar`. In XAML and the designer: the text `"start \| center \| end"` |
| `CultureInfo` (`Culture`) | `CultureInfo`. In XAML and the designer: a culture name such as `"ja-JP"` |
| `Events`, `Resources` | `Events` (Avalonia, WPF) / `CalendarEvents` (WinForms), and `CalendarResources` (all three): any `IEnumerable<T>`; an `ObservableCollection<T>` is followed when it changes |

All differences in names and types between the UIs are listed in [Differences between the UIs](../more/ui-differences.md).

### Engine.SetOption and Engine.SetOptions

`calendar.Engine` (a `CalendarEngine`) is the part that all three UIs share. Every option can be set through it, and the code is the same for all three UIs.

`SetOption` sets one option. The option is named with a field of `CalendarOptionKeys`, so a value of the wrong type does not compile.

```csharp
CalendarEngine engine = calendar.Engine;

engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.NowIndicator, true);
engine.SetOption(CalendarOptionKeys.HiddenDays, new[] { DayOfWeek.Saturday, DayOfWeek.Sunday });
```

`SetOptions` sets several options together. The display is updated once, at the end.

```csharp
engine.SetOptions(o =>
{
    o.Editable = true;
    o.Selectable = true;
    o.SnapDuration = TimeSpan.FromMinutes(15);
    o.DayMaxEvents = true;
});
```

`o` is a `CalendarOptions`. It has one property per option, with the same name as the field of `CalendarOptionKeys`.

### Per-view options (Views)

To use a value in one view only — "15-minute slots, but only in the week time grid" — set it on `Views[view name]`.

```csharp
engine.SetOptions(o =>
{
    // 15-minute slots in the week time grid only
    o.Views[BuiltInViews.TimeGridWeek].Set(CalendarOptionKeys.SlotDuration, CalendarDuration.Parse("00:15"));
    // "+N more" in the month view only
    o.Views[BuiltInViews.DayGridMonth].Set(CalendarOptionKeys.DayMaxEvents, true);
});
```

`Clear` removes a per-view value again.

```csharp
engine.Options.Views[BuiltInViews.DayGridMonth].Clear(CalendarOptionKeys.DayMaxEvents);
```

A name that is not a built-in view defines a view of your own; see [`Duration`](date-navigation.md#duration) and the [Custom view](../examples/custom-view.md) example.

## How a value is decided

For each option the calendar looks in this order and uses the first value it finds:

1. The per-view value of the current view (set on `Views[view name]`).
2. The global value (set with a control property, `SetOption` or `SetOptions`).
3. The default of the current view (the options whose section lists view-specific defaults).
4. The default of the option.

Three things are worth knowing:

- **`SetOption` and the control properties remove the per-view values of that option.** They mean "use this value in every view". Set per-view values after the global value. An assignment inside `SetOptions` (`o.Editable = true`) keeps the per-view values.
- When you set an option that has view-specific defaults (`TitleFormat`, `DayHeaderFormat`, `DisplayEventEnd`, `Duration`, `SlotDuration`) globally, **every view uses your value**. To change one view, set the value per view.
- `View` itself cannot be set per view.

## Reading a value and resetting it

`GetOption` returns the value the current view really uses.

```csharp
// The value the current view really uses
CalendarDuration slot = engine.GetOption(CalendarOptionKeys.SlotDuration);
bool editable = engine.GetOption(CalendarOptionKeys.Editable);

// Back to the default (per-view values of the option are removed too)
engine.ResetOption(CalendarOptionKeys.SlotDuration);
```

- A property of `engine.Options` (`engine.Options.SlotDuration`) returns the global value, or the default of the option when none is set. Per-view values and view defaults are not included. Use `GetOption` to learn what is displayed.
- In Avalonia and WPF, a value set through `Engine` does not appear in the control property of the same name (`View` is the exception: it follows). Read such options with `GetOption`. The WinForms properties always return the current value.

## Value types

### Durations

Times of day (`SlotMinTime`) and lengths (`SlotDuration`, `DateIncrement`) are `CalendarDuration` values. A `TimeSpan` converts by itself; months and years, which a `TimeSpan` cannot express, are made with `CalendarDuration.FromMonths` / `FromYears`. See [Duration](../reference/duration-object.md).

### Date formats

The format options are `DateFormat` values. A .NET format string converts by itself, and a format can also be a function. The built-in formats follow [`Culture`](locale-formats.md#culture). See [Date format](../reference/date-format-object.md).

### Colors

A color is text: `"#RRGGBB"` or a color name such as `"red"`. `null` means "not set", so the next source in line (in the end, the theme) decides. Text that cannot be read as a color is treated the same way. The WinForms control properties use `System.Drawing.Color` instead, and its transparency (alpha) is not used.

```csharp
engine.SetOptions(o =>
{
    o.SlotDuration = TimeSpan.FromMinutes(15);        // a TimeSpan converts by itself
    o.SlotMaxTime = CalendarDuration.Parse("26:00");   // "hh:mm"; may exceed 24 hours
    o.DateIncrement = CalendarDuration.FromDays(1);    // days, weeks, months, years: From...
    o.EventTimeFormat = "H:mm";                        // a .NET format string converts by itself
    o.EventColor = "#0984E3";                          // a color is text
});
```

### Dates

Dates are wall-clock times (`DateTime` with `Kind=Unspecified`); the calendar does not convert between time zones. The exception: a `DateTime` with `Kind=Utc`, and an ISO string with `Z` or an offset, are converted to the local time of the PC.

## All options

The 72 options in alphabetical order. The name is the name of the `CalendarOptionKeys` field and of the `CalendarOptions` property.

| Option | Group | Description |
|---|---|---|
| [`AllDayContent`](time-grid.md#alldaycontent) | Time grid | The label of the all-day row |
| [`AllDaySlot`](time-grid.md#alldayslot) | Time grid | Whether the all-day row is shown |
| [`ButtonText`](view-toolbar.md#buttontext) | View and toolbar | The texts of the toolbar buttons |
| [`Culture`](locale-formats.md#culture) | Locale and formats | The culture of the texts and the date formats |
| [`CustomButtons`](view-toolbar.md#custombuttons) | View and toolbar | Your own toolbar buttons |
| [`Date`](date-navigation.md#date) | Date and navigation | The date the displayed period is built around |
| [`DateIncrement`](date-navigation.md#dateincrement) | Date and navigation | How far prev and next move |
| [`DatesAboveResources`](resources.md#datesaboveresources) | Resources | Dates above the resources in resource time grids |
| [`DayCellFormat`](locale-formats.md#daycellformat) | Locale and formats | The date in a day cell |
| [`DayHeaderFormat`](locale-formats.md#dayheaderformat) | Locale and formats | The day headers |
| [`DayMaxEvents`](day-grid.md#daymaxevents) | Day grid | Limit a day cell to the events that fit, with "+N more" |
| [`DayPopoverFormat`](locale-formats.md#daypopoverformat) | Locale and formats | The title of the "+N more" popup |
| [`DisplayEventEnd`](events.md#displayeventend) | Events | Whether the end time of an event is shown |
| [`DragConstraint`](interaction.md#dragconstraint) | Interaction | A function that refuses positions while dragging |
| [`DragScroll`](interaction.md#dragscroll) | Interaction | Scroll while dragging near an edge |
| [`Duration`](date-navigation.md#duration) | Date and navigation | The length of the displayed period |
| [`Editable`](interaction.md#editable) | Interaction | Events can be dragged and resized |
| [`EventBackgroundColor`](events.md#eventbackgroundcolor) | Events | The default background color of events |
| [`EventColor`](events.md#eventcolor) | Events | The default color of events |
| [`EventContent`](events.md#eventcontent) | Events | A function that returns the text of an event |
| [`EventDragMinDistance`](interaction.md#eventdragmindistance) | Interaction | How far the pointer moves before a drag starts |
| [`EventDurationEditable`](interaction.md#eventdurationeditable) | Interaction | Events can be resized |
| [`EventFilter`](events.md#eventfilter) | Events | A function that hides events |
| [`EventGap`](day-grid.md#eventgap) | Day grid | The vertical gap between stacked events |
| [`EventOrder`](events.md#eventorder) | Events | The order of events |
| [`EventResizableFromStart`](interaction.md#eventresizablefromstart) | Interaction | Events can be resized from their start too |
| [`Events`](events.md#events) | Events | The events to show |
| [`EventSources`](events.md#eventsources) | Events | Sources that load the events of the shown period |
| [`EventStartEditable`](interaction.md#eventstarteditable) | Interaction | Events can be dragged |
| [`EventTextColor`](events.md#eventtextcolor) | Events | The default text color of events |
| [`EventTimeFormat`](locale-formats.md#eventtimeformat) | Locale and formats | The time of an event |
| [`FilterEventsWithResources`](resources.md#filtereventswithresources) | Resources | Hide the events that belong to no resource |
| [`FilterResourcesWithEvents`](resources.md#filterresourceswithevents) | Resources | Hide the resources without events |
| [`FirstDay`](date-navigation.md#firstday) | Date and navigation | The first day of the week |
| [`FlexibleSlotTimeLimits`](time-grid.md#flexibleslottimelimits) | Time grid | Widen the shown hours to the events |
| [`HeaderToolbar`](view-toolbar.md#headertoolbar) | View and toolbar | What the toolbar contains |
| [`HiddenDays`](date-navigation.md#hiddendays) | Date and navigation | Days of the week that are not shown |
| [`HighlightedDates`](date-navigation.md#highlighteddates) | Date and navigation | Dates with a highlighted background |
| [`Icons`](view-toolbar.md#icons) | View and toolbar | The symbols on the prev, next, expand and collapse buttons |
| [`LazyFetching`](events.md#lazyfetching) | Events | Do not load again a range that is already loaded |
| [`ListDayFormat`](locale-formats.md#listdayformat) | Locale and formats | The left text of a day heading in list views |
| [`ListDaySideFormat`](locale-formats.md#listdaysideformat) | Locale and formats | The right text of a day heading in list views |
| [`MonthHeaderFormat`](locale-formats.md#monthheaderformat) | Locale and formats | The month row of timeline headers |
| [`MoreLinkContent`](day-grid.md#morelinkcontent) | Day grid | The text of the "+N more" link |
| [`NoEventsClick`](list.md#noeventsclick) | List | Called when the "no events" text is clicked |
| [`NoEventsContent`](list.md#noeventscontent) | List | The text of a list without events |
| [`NowIndicator`](time-grid.md#nowindicator) | Time grid | A line at the current time |
| [`Pointer`](interaction.md#pointer) | Interaction | A marker at the time under the pointer |
| [`ResizeConstraint`](interaction.md#resizeconstraint) | Interaction | A function that refuses sizes while resizing |
| [`ResourceLabelContent`](resources.md#resourcelabelcontent) | Resources | A function that returns the label of a resource |
| [`Resources`](resources.md#resources) | Resources | The resources |
| [`ResourcesInitiallyExpanded`](resources.md#resourcesinitiallyexpanded) | Resources | Resources with children start expanded |
| [`ScrollTime`](time-grid.md#scrolltime) | Time grid | The time a view is scrolled to at first |
| [`Selectable`](interaction.md#selectable) | Interaction | Days and times can be selected by dragging |
| [`SelectBackgroundColor`](interaction.md#selectbackgroundcolor) | Interaction | The color of the selection |
| [`SelectConstraint`](interaction.md#selectconstraint) | Interaction | A function that refuses ranges while selecting |
| [`SelectMinDistance`](interaction.md#selectmindistance) | Interaction | How far the pointer moves before a selection starts |
| [`SlotDuration`](time-grid.md#slotduration) | Time grid | The length of a time slot |
| [`SlotEventOverlap`](time-grid.md#sloteventoverlap) | Time grid | Overlapping events are drawn over each other |
| [`SlotHeight`](time-grid.md#slotheight) | Time grid | The height of a time slot |
| [`SlotLabelFormat`](locale-formats.md#slotlabelformat) | Locale and formats | The time labels |
| [`SlotLabelInterval`](time-grid.md#slotlabelinterval) | Time grid | How often a time label is shown |
| [`SlotMaxTime`](time-grid.md#slotmaxtime) | Time grid | The last time of day shown |
| [`SlotMinTime`](time-grid.md#slotmintime) | Time grid | The first time of day shown |
| [`SlotWidth`](timeline.md#slotwidth) | Timeline | The width of a time slot in timelines |
| [`SnapDuration`](interaction.md#snapduration) | Interaction | The time step of drags, resizes and selections |
| [`TitleFormat`](locale-formats.md#titleformat) | Locale and formats | The title of the toolbar |
| [`UnselectAuto`](interaction.md#unselectauto) | Interaction | A click elsewhere clears the selection |
| [`ValidRange`](date-navigation.md#validrange) | Date and navigation | The dates the user can go to and work with |
| [`View`](view-toolbar.md#view) | View and toolbar | The view shown |
| [`WeekNumberContent`](day-grid.md#weeknumbercontent) | Day grid | A function that returns the text of a week number |
| [`WeekNumbers`](day-grid.md#weeknumbers) | Day grid | Show week numbers |

Each section also gives the name of the corresponding option of EventCalendar, the JavaScript library this one is modelled on, for readers who come from it.

## What is not an option

- **Notifications.** What the JavaScript library takes as callback options (`eventClick`, `dateClick`, `datesSet`, `select`, `eventDrop` ...) are .NET events of the control and of `Engine` here. This documentation calls them notifications; see [Notifications](../reference/notifications.md).
- **Methods.** Moving between dates, adding and changing events, and so on: see [Methods](../reference/methods.md).
- **The theme.** The colors of the calendar itself are set with the `CalendarTheme` property of the control, which is not an option; see [Theming](../more/theming.md). Drawing events yourself (`CustomDrawEvent`) is described there too.
- **The size.** The height and width of the calendar are decided by the layout of your UI framework (`Height`, `Dock` ...), like for any other control.
- **Fonts.** Use the font properties of the control (`FontFamily` / `FontSize` in Avalonia and WPF, `Font` in WinForms).
