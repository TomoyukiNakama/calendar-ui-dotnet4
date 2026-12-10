using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CalendarUI;

/// <summary>The range events are fetched for (reference FetchInfo).</summary>
public sealed record FetchInfo(DateTime Start, DateTime End, string StartStr, string EndStr, string TimeZone);

/// <summary>A source of events loaded for the visible range (reference eventSources).</summary>
public interface IEventSource
{
    Task<IEnumerable<EventInput>> FetchAsync(FetchInfo info, CancellationToken cancellationToken);
}

/// <summary>An event source backed by a delegate.</summary>
public sealed class DelegateEventSource : IEventSource
{
    private readonly Func<FetchInfo, CancellationToken, Task<IEnumerable<EventInput>>> _fetch;

    public DelegateEventSource(Func<FetchInfo, CancellationToken, Task<IEnumerable<EventInput>>> fetch)
    {
        _fetch = fetch ?? throw new ArgumentNullException(nameof(fetch));
    }

    /// <summary>A synchronous source.</summary>
    public DelegateEventSource(Func<FetchInfo, IEnumerable<EventInput>> fetch)
    {
        if (fetch is null) throw new ArgumentNullException(nameof(fetch));
        _fetch = (info, _) => Task.FromResult(fetch(info));
    }

    public Task<IEnumerable<EventInput>> FetchAsync(FetchInfo info, CancellationToken cancellationToken) =>
        _fetch(info, cancellationToken);
}
