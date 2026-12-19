# Duration

`CalendarDuration` (namespace `CalendarUI`) is a length of time. Options use it for two things: a real length, such
as the length of a slot (`SlotDuration`) or the step of the previous and next buttons (`DateIncrement`), and a time
of day counted from midnight, such as the first displayed time (`SlotMinTime`).

It exists next to .NET's `TimeSpan` because a `TimeSpan` cannot say "one month" or "one year". For plain hours and
minutes you can keep using `TimeSpan`: it converts by itself.

```csharp
calendar.Engine.SetOptions(o =>
{
    o.SlotDuration = TimeSpan.FromMinutes(15);            // a TimeSpan is accepted as it is
    o.SlotMinTime = CalendarDuration.Parse("08:00");      // "hh:mm" or "hh:mm:ss"
    o.SlotMaxTime = CalendarDuration.Parse("26:00");      // more than 24 hours: until 2:00 the next day
    o.DateIncrement = CalendarDuration.FromDays(1);       // days, weeks, months, years: From...
});
```

## Creating a duration

| How | Result |
|---|---|
| Assign a `TimeSpan`, or `CalendarDuration.FromTimeSpan(t)` | A time, kept as whole seconds |
| `CalendarDuration.Parse("hh:mm:ss")` | A time. `"hh"` and `"hh:mm"` work too; the hours may be 24 or more |
| `CalendarDuration.FromSeconds(n)` | Seconds. For a time of day: `FromSeconds(6 * 3600)` is 6:00 |
| `CalendarDuration.FromDays(n)` | Days |
| `CalendarDuration.FromWeeks(n)` | Weeks |
| `CalendarDuration.FromMonths(n)` | Months |
| `CalendarDuration.FromYears(n)` | Years |
| `CalendarDuration.Create(years, months, weeks, days, hours, minutes, seconds)` | A combination. All parameters are optional: name the ones you need |
| `CalendarDuration.Zero` | No length |

```csharp
CalendarDuration quarterHour = TimeSpan.FromMinutes(15);            // implicit conversion
CalendarDuration eight = CalendarDuration.Parse("08:00");
CalendarDuration twoWeeks = CalendarDuration.FromWeeks(2);
CalendarDuration oneMonth = CalendarDuration.FromMonths(1);
CalendarDuration dayAndHalf = CalendarDuration.Create(days: 1, hours: 12);
```

### From a TimeSpan

A `TimeSpan` converts to a `CalendarDuration` implicitly, so you can assign one wherever a duration is expected.
The whole `TimeSpan`, days included, becomes seconds; fractions of a second are dropped. Months and years cannot be
written as a `TimeSpan`: use `FromMonths` and `FromYears`.

### From text

`CalendarDuration.Parse` reads `hh`, `hh:mm` or `hh:mm:ss`. The hours are not limited to 23, so `"24:00"` and
`"36:00:00"` are valid. Text in another form throws `FormatException`; `null` throws `ArgumentNullException`.

### In XAML and in the designer

The time options that are properties of the controls — `SlotDuration`, `SlotMinTime`, `SlotMaxTime` and
`ScrollTime` — have the type `TimeSpan` there, not `CalendarDuration`. In XAML and in the property grid you write
them as `TimeSpan` text, `hours:minutes:seconds`:

::: code-group

```xml [Avalonia (.axaml)]
<cal:EventCalendar View="timeGridWeek"
                   SlotDuration="00:15:00" SlotMinTime="08:00:00" SlotMaxTime="20:00:00" ScrollTime="09:00:00" />
```

```xml [WPF (.xaml)]
<cal:EventCalendar View="timeGridWeek"
                   SlotDuration="00:15:00" SlotMinTime="08:00:00" SlotMaxTime="20:00:00" ScrollTime="09:00:00" />
```

:::

```csharp
// The same from code, in all three UIs
calendar.SlotDuration = TimeSpan.FromMinutes(15);
calendar.SlotMinTime = TimeSpan.FromHours(8);
calendar.SlotMaxTime = TimeSpan.FromHours(20);
calendar.ScrollTime = TimeSpan.FromHours(9);
```

`TimeSpan` text does not accept hours above 23 (`"26:00:00"` is not valid). For a `SlotMaxTime` past midnight, set
it from code: `calendar.SlotMaxTime = TimeSpan.FromHours(26);`.

## Properties

A duration is stored in four parts. Hours and minutes become seconds, weeks become days.

| Property | Type | Meaning |
|---|---|---|
| `Years` | `int` | The years |
| `Months` | `int` | The months |
| `Days` | `int` | The days. Weeks are kept here as 7 days each |
| `Seconds` | `long` | The time part in seconds. Hours and minutes are kept here |
| `InWeeks` | `bool` | `true` when the duration was given in weeks |
| `IsZero` | `bool` | `true` when every part is zero |

```csharp
CalendarDuration d = CalendarDuration.Create(weeks: 1, hours: 2, minutes: 30);
// d.Days == 7, d.Seconds == 9000, d.InWeeks == true

TimeSpan time = TimeSpan.FromSeconds(d.Seconds);   // 02:30:00
```

A `CalendarDuration` is a value and cannot be changed after it is created. Two durations are equal when all parts
are equal, so `FromDays(7)` and `FromWeeks(1)` are **not** equal (`InWeeks` differs), and neither are
`FromDays(1)` and `FromSeconds(86400)`.

To add a duration to a date, use `DateMath.AddDuration`:

```csharp
DateTime nextMonth = DateMath.AddDuration(new DateTime(2026, 12, 10), CalendarDuration.FromMonths(1));   // 2027-01-10
```

## Where durations are used

| Where | Type | Notes |
|---|---|---|
| Options `SlotDuration`, `SlotMinTime`, `SlotMaxTime`, `ScrollTime` | `CalendarDuration` | Times. On the controls these are `TimeSpan` properties |
| Options `SlotLabelInterval`, `SnapDuration`, `DateIncrement` | `CalendarDuration?` | `null` means "decide automatically" |
| Option `Duration` and `ViewOptions.Duration` | `CalendarDuration` | How much a view shows. Used when you define a view of your own |
| `Delta`, `StartDelta`, `EndDelta` of `EventDrop` / `EventResize` | `CalendarDuration` | How far an event was moved |

Two details are worth knowing:

- **The deltas of `EventDrop` and `EventResize` are always in `Seconds`.** An event moved one day later has
  `Delta.Seconds == 86400` and `Delta.Days == 0`. Moving back gives a negative number. Convert with
  `TimeSpan.FromSeconds(e.Delta.Seconds)`.
- **For the `Duration` of a view, the unit decides where the period starts.** A duration in weeks starts on the
  first day of the week (`FirstDay`), one in months on the first of the month, one in years on January 1. A
  duration in days starts on the current date. So `FromWeeks(2)` and `FromDays(14)` show different periods.

A `SlotDuration` of zero or less is treated as 30 minutes.

## Related pages

- [Options](../options/index.md)
- [Options: Time grid](../options/time-grid.md)
- [Notifications](notifications.md): `EventDrop`, `EventResize`
- [Custom view](../examples/custom-view.md)
