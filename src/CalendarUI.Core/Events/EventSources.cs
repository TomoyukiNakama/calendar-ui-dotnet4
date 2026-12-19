using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CalendarUI;

/// <summary>The range events are fetched for (reference FetchInfo).</summary>
/// <param name="Start">The start of the range to fetch (the range the view shows).</param>
/// <param name="End">The end of the range to fetch, exclusive.</param>
/// <param name="StartStr"><paramref name="Start"/> as an ISO string without offset, "yyyy-MM-ddTHH:mm:ss".</param>
/// <param name="EndStr"><paramref name="End"/> as an ISO string without offset.</param>
/// <param name="TimeZone">Always "local": dates are wall times.</param>
public sealed record FetchInfo(DateTime Start, DateTime End, string StartStr, string EndStr, string TimeZone);

/// <summary>A source of events loaded for the visible range (reference eventSources).</summary>
public interface IEventSource
{
    /// <summary>Fetch the events of the range. Called again when the view shows another range; the token of a superseded call is cancelled and its result is ignored.</summary>
    Task<IEnumerable<EventInput>> FetchAsync(FetchInfo info, CancellationToken cancellationToken);
}

/// <summary>An event source backed by a delegate.</summary>
public sealed class DelegateEventSource : IEventSource
{
    private readonly Func<FetchInfo, CancellationToken, Task<IEnumerable<EventInput>>> _fetch;

    /// <summary>An asynchronous source: the delegate is called with the range and a token that is cancelled when the fetch is superseded.</summary>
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

    /// <inheritdoc/>
    public Task<IEnumerable<EventInput>> FetchAsync(FetchInfo info, CancellationToken cancellationToken) =>
        _fetch(info, cancellationToken);
}
