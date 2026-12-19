# Event sources

An event source is a function that receives a date range and returns the events of that range. The calendar calls it whenever the shown range changes, so you only load what is visible. Use it when the events live in a database or behind a web API.

## Code

Event sources are set through the engine of the control, so the code is the same for all three UIs. It needs `using System.Collections.Generic;`, `System.Diagnostics`, `System.Threading` and `System.Threading.Tasks`.

```csharp
CalendarEngine engine = calendar.Engine;

engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[]
{
    // Source 1: asynchronous, for a database or a web API
    new DelegateEventSource(async (info, cancellationToken) =>
    {
        // Load the events from info.Start (included) to info.End (not included)
        IReadOnlyList<EventInput> rows = await LoadMeetingsAsync(info.Start, info.End, cancellationToken);
        return rows;
    }),
    // Source 2: synchronous, computed from the range
    new DelegateEventSource(info => ClosedDays(info.Start, info.End)),
});

// Show progress and errors
engine.Loading += (sender, e) => Debug.WriteLine(e.IsLoading ? "Loading..." : "Done");
engine.EventSourceFailed += (sender, e) => Debug.WriteLine("Failed: " + e.Exception.Message);
```

The two functions that produce the events belong to your app. Here they are stand-ins:

```csharp
private static async Task<IReadOnlyList<EventInput>> LoadMeetingsAsync(
    DateTime start, DateTime end, CancellationToken cancellationToken)
{
    await Task.Delay(300, cancellationToken);   // stands for the query
    DateTime day = start.AddDays(3);
    return new[]
    {
        new EventInput { Id = "m" + day.ToString("yyyyMMdd"), Title = "Meeting", Start = day.AddHours(10), End = day.AddHours(11) },
    };
}

private static IEnumerable<EventInput> ClosedDays(DateTime start, DateTime end)
{
    for (DateTime day = start; day < end; day = day.AddDays(1))
    {
        if (day.DayOfWeek != DayOfWeek.Sunday) continue;
        yield return new EventInput
        {
            Id = "closed" + day.ToString("yyyyMMdd"), Start = day, AllDay = true,
            Display = EventDisplay.Background,
        };
    }
}
```

To load again after your data has changed, for example from a "Reload" button:

```csharp
await calendar.Engine.RefetchEventsAsync();
```

## How it works

- [`EventSources`](../options/events.md#eventsources) is the list of sources. It has no control property; set it with `Engine.SetOption` or `Engine.SetOptions`.
- `DelegateEventSource` wraps a function. The asynchronous form receives a `FetchInfo` and a `CancellationToken` and returns a `Task<IEnumerable<EventInput>>`; the synchronous form receives a `FetchInfo` and returns an `IEnumerable<EventInput>`. You can also implement `IEventSource` (one method, `FetchAsync`) in your own class.
- `FetchInfo.Start` and `FetchInfo.End` are the range to load. `End` is exclusive. The range is what is actually shown: in the month view it covers whole weeks, including days of the neighboring months. The dates are wall-clock times (`Kind=Unspecified`); no time zone conversion takes place.
- With several sources, the results are shown together. When one source throws, the others are still shown, and the engine raises `EventSourceFailed` with the source and the exception.
- `Loading` is raised with `IsLoading = true` when loading starts and with `false` when all sources have finished. `Engine.IsLoading` holds the current state.
- [`RefetchEventsAsync`](../reference/methods.md) loads the current range again.

## Notes

- When there is at least one event source, the list in `Events` (Avalonia, WPF) / `CalendarEvents` (WinForms) is **not used**.
- [`LazyFetching`](../options/events.md#lazyfetching) is `true` by default: when the new range lies inside the range that was already loaded (for example after switching from the month view to a week of that month), the sources are not called again. Set it to `false` to load on every change of the range: `engine.SetOptions(o => o.LazyFetching = false);`
- When the range changes while a load is running, the `CancellationToken` of the old load is canceled and its result is discarded. Pass the token on to your query.
- The functions are called on the UI thread. Use `await` for anything slow; waiting inside the synchronous form freezes the window.
- Loading replaces the events the calendar holds. Changes made with `AddEvent` or by dragging do not survive a reload, so save them to your own data in `EventDrop` / `EventResize` (see [Confirm and revert](./confirm-and-revert.md)).

## See also

- [Tutorial 6: Load events on demand](../tutorial/06-loading.md)
- [Filter and order events](./event-filter.md)
- [Methods](../reference/methods.md)
- [Events options](../options/events.md)
