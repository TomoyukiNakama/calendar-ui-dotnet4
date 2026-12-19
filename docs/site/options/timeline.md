# Timeline

Options of the timeline views (`timelineDay`, `timelineWeek`, `timelineMonth`, `timelineYear` and the `resourceTimeline...` views; since v1.4), where time runs from left to right and events are horizontal bars.

Only one option belongs to timelines alone. Most of what shapes a timeline is shared with other views:

| What | Option |
|---|---|
| The length of a slot, the hours shown, the first scroll position, the line at the current time (day and week timelines) | [`SlotDuration`](time-grid.md#slotduration), [`SlotLabelInterval`](time-grid.md#slotlabelinterval), [`SlotMinTime`](time-grid.md#slotmintime), [`SlotMaxTime`](time-grid.md#slotmaxtime), [`FlexibleSlotTimeLimits`](time-grid.md#flexibleslottimelimits), [`ScrollTime`](time-grid.md#scrolltime), [`NowIndicator`](time-grid.md#nowindicator) |
| A row of weeks in the header | [`WeekNumbers`](day-grid.md#weeknumbers), [`WeekNumberContent`](day-grid.md#weeknumbercontent) |
| The gap between stacked events | [`EventGap`](day-grid.md#eventgap) |
| The texts of the header | [`DayHeaderFormat`](locale-formats.md#dayheaderformat), [`SlotLabelFormat`](locale-formats.md#slotlabelformat), [`MonthHeaderFormat`](locale-formats.md#monthheaderformat) |
| The rows of resource timelines | [Resources](resources.md) |

In the examples, `calendar` is the control and `engine` is `calendar.Engine`. How to set an option is explained in [Setting options](index.md).

| Option | Default | Description |
|---|---|---|
| [`SlotWidth`](#slotwidth) | `32` | The width of a time slot in timelines |

See also the [Timeline](../examples/timeline.md) example.

## SlotWidth

The width of one time slot in the day and week timelines.

- **Type**: `double`
- **Default**: `32`
- **Control property**: Avalonia `SlotWidth`, WinForms `SlotWidth`, WPF `SlotWidth`
- **Since**: v1.4
- **EventCalendar (JavaScript) name**: `slotWidth`

A value that is zero or negative is replaced by 32.

- In `timelineDay`, `timelineWeek` and their resource variants, each slot ([`SlotDuration`](time-grid.md#slotduration), 30 minutes by default) is this wide. What does not fit is reached by scrolling horizontally; in WinForms, turn the mouse wheel while holding Shift.
- In the month and year timelines, a column is one day, and the columns widen to fill the control (the view scrolls horizontally when there is not enough room).

The unit is the pixel at 96 DPI. In Avalonia and WPF the slots grow with the display scale. In WinForms the value is used as real pixels and is not scaled; on a high-DPI display, multiply it by `calendar.DeviceDpi / 96.0`.

```csharp
calendar.SlotWidth = 48;
```

```csharp
engine.SetOption(CalendarOptionKeys.SlotWidth, 48.0);
```
