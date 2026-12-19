# Time grid

Options of the time grid views (`timeGridWeek`, `timeGridDay`, `resourceTimeGridWeek`, `resourceTimeGridDay`), where each day is a column and the time runs down: the length and height of a slot, the hours shown, the first scroll position, the line at the current time and the all-day row.

`SlotDuration`, `SlotLabelInterval`, `SlotMinTime`, `SlotMaxTime`, `FlexibleSlotTimeLimits`, `ScrollTime` and `NowIndicator` also apply to the day and week timelines (`timelineDay`, `timelineWeek`, `resourceTimelineDay`, `resourceTimelineWeek`; since v1.4), where the time runs from left to right.

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`SlotDuration`](#slotduration) | 30 minutes | The length of a time slot |
| [`SlotHeight`](#slotheight) | `24` | The height of a time slot |
| [`SlotLabelInterval`](#slotlabelinterval) | `null` (automatic) | How often a time label is shown |
| [`SlotMinTime`](#slotmintime) | `00:00:00` | The first time of day shown |
| [`SlotMaxTime`](#slotmaxtime) | `24:00:00` | The last time of day shown |
| [`FlexibleSlotTimeLimits`](#flexibleslottimelimits) | `false` | Widen the shown hours to the events |
| [`ScrollTime`](#scrolltime) | `06:00:00` | The time a view is scrolled to at first |
| [`NowIndicator`](#nowindicator) | `false` | A line at the current time |
| [`AllDaySlot`](#alldayslot) | `true` | Whether the all-day row is shown |
| [`AllDayContent`](#alldaycontent) | `null` (built-in text) | The label of the all-day row |
| [`SlotEventOverlap`](#sloteventoverlap) | `true` | Overlapping events are drawn over each other |

A typical working-hours setup, with the control properties and with `SetOptions` (which also reaches the options that have no property):

```csharp
calendar.SlotDuration = TimeSpan.FromMinutes(15);
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.ScrollTime = TimeSpan.FromHours(9);
calendar.NowIndicator = true;
calendar.AllDaySlot = false;
```

```csharp
engine.SetOptions(o =>
{
    o.SlotDuration = TimeSpan.FromMinutes(15);        // 15-minute slots
    o.SlotLabelInterval = TimeSpan.FromHours(1);      // a time label every hour
    o.SlotMinTime = TimeSpan.FromHours(8);            // from 8:00
    o.SlotMaxTime = TimeSpan.FromHours(20);           // to 20:00
    o.ScrollTime = TimeSpan.FromHours(9);             // scrolled to 9:00 at first
    o.NowIndicator = true;                            // a line at the current time
    o.AllDaySlot = false;                             // no all-day row
});
```

The time labels are formatted with [`SlotLabelFormat`](locale-formats.md#slotlabelformat), the day headers with [`DayHeaderFormat`](locale-formats.md#dayheaderformat). See also the [Week view](../examples/week-view.md) and [Day view](../examples/day-view.md) examples.

## SlotDuration

The length of one time slot: the distance between two lines of the grid.

- **Type**: `CalendarDuration`
- **Default**: 30 minutes. In `timelineMonth`, `timelineYear`, `resourceTimelineMonth` and `resourceTimelineYear`: 1 day
- **Control property**: Avalonia `SlotDuration`, WinForms `SlotDuration`, WPF `SlotDuration` (`TimeSpan`); since v1.1
- **EventCalendar (JavaScript) name**: `slotDuration`

- A value that is zero or negative is replaced by 30 minutes.
- In time grids, only hours, minutes and seconds count. A duration of whole days makes the slots of a timeline one day wide (this is how the month and year timelines work); a time grid then uses 30 minutes.
- Setting the option globally also replaces the 1-day default of the month and year timelines. If you use those views, set `SlotDuration` per view instead (see [Setting options](index.md)).
- The slot is also the step of drags, resizes and selections unless [`SnapDuration`](interaction.md#snapduration) is set.

```csharp
calendar.SlotDuration = TimeSpan.FromMinutes(15);
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotDuration, TimeSpan.FromMinutes(15));
```

## SlotHeight

The height of one time slot in time grid views.

- **Type**: `double`
- **Default**: `24`
- **Control property**: Avalonia `SlotHeight`, WinForms `SlotHeight`, WPF `SlotHeight`; since v1.1
- **EventCalendar (JavaScript) name**: `slotHeight`

A value that is zero or negative is replaced by 24.

The unit is the pixel at 96 DPI. In Avalonia and WPF that is the device-independent unit of the framework, so the slots grow with the display scale. In WinForms the value is used as real pixels and is not scaled; on a high-DPI display, multiply it by `calendar.DeviceDpi / 96.0`.

The width of a slot in timelines is [`SlotWidth`](timeline.md#slotwidth).

```csharp
calendar.SlotHeight = 32;
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotHeight, 32.0);
```

## SlotLabelInterval

How often a time label is shown next to the slots.

- **Type**: `CalendarDuration?`
- **Default**: `null` (automatic)
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `slotLabelInterval`

With `null`, every second slot is labelled when a slot is shorter than an hour (with the default 30-minute slots: a label every hour), and every slot otherwise.

A value is counted in whole slots and rounded up: with 30-minute slots, an interval of 45 minutes labels every second slot.

```csharp
engine.SetOption(CalendarOptionKeys.SlotLabelInterval, CalendarDuration.Parse("01:00"));
```

## SlotMinTime

The first time of day that is shown.

- **Type**: `CalendarDuration` (a time of day, counted from midnight)
- **Default**: `00:00:00`
- **Control property**: Avalonia `SlotMinTime`, WinForms `SlotMinTime`, WPF `SlotMinTime` (`TimeSpan`; in XAML `"08:00:00"`); since v1.1
- **EventCalendar (JavaScript) name**: `slotMinTime`

Events, or parts of events, before this time are not visible unless [`FlexibleSlotTimeLimits`](#flexibleslottimelimits) is on.

```csharp
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotMinTime, TimeSpan.FromHours(8));
engine.SetOption(CalendarOptionKeys.SlotMaxTime, TimeSpan.FromHours(20));
```

## SlotMaxTime

The last time of day that is shown: the time at which the grid ends.

- **Type**: `CalendarDuration` (a time of day, counted from midnight)
- **Default**: `24:00:00`
- **Control property**: Avalonia `SlotMaxTime`, WinForms `SlotMaxTime`, WPF `SlotMaxTime` (`TimeSpan`; in XAML `"20:00:00"`); since v1.1
- **EventCalendar (JavaScript) name**: `slotMaxTime`

The value may be more than 24 hours. A day column then continues into the next morning: with 26 hours, each column runs until 2:00 of the following day. This suits businesses whose day ends after midnight.

```csharp
calendar.SlotMaxTime = TimeSpan.FromHours(26);
```

```csharp
// Until 2:00 of the next day, in the same column
engine.SetOption(CalendarOptionKeys.SlotMaxTime, CalendarDuration.Parse("26:00"));
```

In XAML, a `TimeSpan` of 26 hours is written `"1.02:00:00"`.

## FlexibleSlotTimeLimits

Whether the shown hours are widened automatically so that every timed event of the displayed period is visible.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: none; set it with `Engine.SetOption`
- **EventCalendar (JavaScript) name**: `flexibleSlotTimeLimits`

With `true`, [`SlotMinTime`](#slotmintime) and [`SlotMaxTime`](#slotmaxtime) are the hours shown at least. When the displayed period has a timed event outside them, the grid starts earlier or ends later to include it, within the 24 hours of a day.

```csharp
engine.SetOption(CalendarOptionKeys.FlexibleSlotTimeLimits, true);
```

## ScrollTime

The time of day a view is scrolled to when it opens.

- **Type**: `CalendarDuration` (a time of day, counted from midnight)
- **Default**: `06:00:00`
- **Control property**: Avalonia `ScrollTime`, WinForms `ScrollTime`, WPF `ScrollTime` (`TimeSpan`); since v1.1
- **EventCalendar (JavaScript) name**: `scrollTime`

The scroll position is applied when the view is switched, when the displayed period changes and when `ScrollTime` itself is set.

Time grids scroll vertically to this time; day and week timelines scroll horizontally to it.

```csharp
calendar.ScrollTime = TimeSpan.FromHours(9);
```

```csharp
engine.SetOption(CalendarOptionKeys.ScrollTime, TimeSpan.FromHours(9));
```

## NowIndicator

Whether a line marks the current time.

- **Type**: `bool`
- **Default**: `false`
- **Control property**: Avalonia `NowIndicator`, WinForms `NowIndicator`, WPF `NowIndicator`; since v1.1
- **EventCalendar (JavaScript) name**: `nowIndicator`

- Time grids draw a horizontal line in the column of today.
- Day and week timelines draw a vertical line.
- Day grids, lists and the month and year timelines have no line.
- The line moves by itself as time passes. The time is the local time of the PC.
- Its color is the `NowIndicator` color of the theme (see [Theming](../more/theming.md)).

```csharp
calendar.NowIndicator = true;
```

## AllDaySlot

Whether time grid views show the all-day row above the time slots.

- **Type**: `bool`
- **Default**: `true`
- **Control property**: Avalonia `AllDaySlot`, WinForms `AllDaySlot`, WPF `AllDaySlot`; since v1.1
- **EventCalendar (JavaScript) name**: `allDaySlot`

The row is where time grid views show all-day events; it grows with the number of events in it. With `false` the row is not shown.

```csharp
calendar.AllDaySlot = false;
```

## AllDayContent

The label of the all-day row.

- **Type**: `string`
- **Default**: `null` — the built-in text: "All-day", or "終日" when the language of [`Culture`](locale-formats.md#culture) is Japanese
- **Control property**: Avalonia `AllDayContent`, WinForms `AllDayContent`, WPF `AllDayContent` (an empty string means the built-in text); since v1.1
- **EventCalendar (JavaScript) name**: `allDayContent`

```csharp
calendar.AllDayContent = "Whole day";
```

```csharp
engine.SetOption(CalendarOptionKeys.AllDayContent, "Whole day");
```

## SlotEventOverlap

How timed events that overlap in time share a column.

- **Type**: `bool`
- **Default**: `true`
- **Control property**: Avalonia `SlotEventOverlap`, WinForms `SlotEventOverlap`, WPF `SlotEventOverlap`; since v1.1
- **EventCalendar (JavaScript) name**: `slotEventOverlap`

With `true`, overlapping events are drawn wider and partly over each other. With `false`, they do not cover each other: they divide the width of the column between them.

```csharp
calendar.SlotEventOverlap = false;
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotEventOverlap, false);
```
