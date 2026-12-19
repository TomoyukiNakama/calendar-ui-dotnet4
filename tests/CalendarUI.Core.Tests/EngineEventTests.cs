using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using static CalendarUI.Core.Tests.T;

namespace CalendarUI.Core.Tests;

/// <summary>Event methods, filtering/sorting and event sources (Calendar.svelte, storage/derived.js, effects.js).</summary>
public class EngineEventTests
{
    private static CalendarEngine Engine(Action<CalendarOptions>? configure = null)
    {
        var options = new CalendarOptions();
        configure?.Invoke(options);
        return new CalendarEngine(options, Clock());
    }

    private static EventInput Ev(object id, string start, string? end = null, string? title = null)
    {
        var e = EventInput.FromIso(start, end, title);
        e.Id = id;
        return e;
    }

    [Fact]
    public void EventsOptionIsNormalized()
    {
        var engine = Engine(o => o.Events = new[] { Ev(1, "2026-12-10"), new EventInput { Title = "no start" } });
        var e = Assert.Single(engine.GetEvents());
        Assert.Equal("1", e.Id);
        Assert.True(e.AllDay);
    }

    [Fact]
    public void AddGetUpdateRemove()
    {
        var engine = Engine();
        var changes = 0;
        engine.StateChanged += (_, _) => changes++;

        var added = engine.AddEvent(Ev("a", "2026-12-10T10:00:00", "2026-12-10T11:00:00", "A"))!;
        Assert.Equal("A", engine.GetEventById("a")!.Title);
        Assert.Null(engine.AddEvent(new EventInput()));

        var updated = engine.UpdateEvent(added with { Title = "B", End = D("2026-12-10T12:00") })!;
        Assert.Equal("B", updated.Title);
        Assert.Equal(D("2026-12-10T12:00"), engine.GetEventById("a")!.End);
        Assert.Null(engine.UpdateEvent(Ev("missing", "2026-12-10")));

        engine.RemoveEventById("a");
        Assert.Null(engine.GetEventById("a"));
        Assert.Empty(engine.FilteredEvents);
        Assert.Equal(3, changes);
    }

    [Fact]
    public void FilteredEventsAreSortedByStartWithAllDayFirst()
    {
        var engine = Engine(o => o.Events = new[]
        {
            Ev("late", "2026-12-10T15:00:00"),
            Ev("timed", "2026-12-10T00:00:00"),
            Ev("allday", "2026-12-10"),
            Ev("early", "2026-12-09T08:00:00"),
        });
        Assert.Equal(new[] { "early", "allday", "timed", "late" }, engine.FilteredEvents.Select(e => e.Id));
    }

    [Fact]
    public void EventFilterAndEventOrder()
    {
        var engine = Engine(o =>
        {
            o.Events = new[] { Ev("b", "2026-12-10"), Ev("a", "2026-12-11"), Ev("hidden", "2026-12-12") };
            o.EventFilter = info => info.Event.Id != "hidden" && info.Events.Count == 3;
            o.EventOrder = (x, y) => string.CompareOrdinal(x.Id, y.Id);
        });
        Assert.Equal(new[] { "a", "b" }, engine.FilteredEvents.Select(e => e.Id));
        Assert.Equal(3, engine.GetEvents().Count);
    }

    [Fact]
    public void AssigningNewEventsReplacesTheEvents()
    {
        var engine = Engine(o => o.Events = new[] { Ev(1, "2026-12-10") });
        engine.AddEvent(Ev(2, "2026-12-11"));
        engine.SetOption(CalendarOptionKeys.Events, new[] { Ev(3, "2026-12-12") });
        Assert.Equal(new[] { "3" }, engine.GetEvents().Select(e => e.Id));
    }

    [Fact]
    public void NavigationKeepsAddedEventsWithoutSources()
    {
        var engine = Engine(o => o.Events = new[] { Ev(1, "2026-12-10") });
        engine.AddEvent(Ev(2, "2026-12-11"));
        engine.Initialize();
        engine.Next();
        Assert.Equal(2, engine.GetEvents().Count);
    }

    // --- event sources

    private sealed class CountingSource : IEventSource
    {
        public List<FetchInfo> Calls { get; } = new();

        public Task<IEnumerable<EventInput>> FetchAsync(FetchInfo info, CancellationToken cancellationToken)
        {
            Calls.Add(info);
            return Task.FromResult<IEnumerable<EventInput>>(new[] { Ev("s" + Calls.Count, DateMath.ToIsoString(info.Start)) });
        }
    }

    [Fact]
    public void SourcesAreFetchedAfterInitializeForTheActiveRange()
    {
        var source = new CountingSource();
        var engine = Engine(o => { o.View = BuiltInViews.DayGridMonth; o.EventSources = new[] { source }; });
        Assert.Empty(source.Calls);

        engine.Initialize();
        var call = Assert.Single(source.Calls);
        Assert.Equal(D("2026-11-29"), call.Start);
        Assert.Equal("2027-01-03T00:00:00", call.EndStr);
        Assert.Equal(new[] { "s1" }, engine.GetEvents().Select(e => e.Id));
    }

    [Fact]
    public void LazyFetchingSkipsRangesInsideTheFetchedOne()
    {
        var source = new CountingSource();
        var engine = Engine(o => { o.View = BuiltInViews.DayGridMonth; o.EventSources = new[] { source }; });
        engine.Initialize();
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridWeek);  // inside the month
        Assert.Single(source.Calls);
        engine.Next();
        engine.Next();
        engine.Next();  // week 2026-12-27 .. 2027-01-03: still inside the fetched month range
        Assert.Single(source.Calls);
        engine.Next();  // week 2027-01-03 .. 2027-01-10: outside
        Assert.Equal(2, source.Calls.Count);
        Assert.Equal(D("2027-01-03"), source.Calls[1].Start);
    }

    [Fact]
    public void WithoutLazyFetchingEveryRangeChangeFetches()
    {
        var source = new CountingSource();
        var engine = Engine(o =>
        {
            o.View = BuiltInViews.DayGridMonth;
            o.EventSources = new[] { source };
            o.LazyFetching = false;
        });
        engine.Initialize();
        engine.SetOption(CalendarOptionKeys.View, BuiltInViews.TimeGridWeek);
        Assert.Equal(2, source.Calls.Count);

        // Only a change of the range fetches: other options do not
        engine.SetOption(CalendarOptionKeys.EventColor, "#ff0000");
        engine.SetOption(CalendarOptionKeys.Editable, true);
        Assert.Equal(2, source.Calls.Count);
        engine.Next();
        Assert.Equal(3, source.Calls.Count);
    }

    [Fact]
    public void ANewListOfSourcesIsFetched()
    {
        var first = new CountingSource();
        var second = new CountingSource();
        var engine = Engine(o => { o.View = BuiltInViews.DayGridMonth; o.EventSources = new[] { first }; });
        engine.Initialize();
        engine.SetOption(CalendarOptionKeys.EventSources, new IEventSource[] { second });
        Assert.Single(first.Calls);
        Assert.Single(second.Calls);
    }

    [Fact]
    public async Task RefetchFetchesAgainAndLoadingIsReported()
    {
        var source = new CountingSource();
        var engine = Engine(o => o.EventSources = new[] { source });
        var loading = new List<bool>();
        engine.Loading += (_, e) => loading.Add(e.IsLoading);
        engine.Initialize();
        await engine.RefetchEventsAsync();
        Assert.Equal(2, source.Calls.Count);
        Assert.Equal(new[] { true, false, true, false }, loading);
        Assert.False(engine.IsLoading);
        Assert.Equal(new[] { "s2" }, engine.GetEvents().Select(e => e.Id));
    }

    [Fact]
    public async Task EventsOfAllSourcesAreCombined()
    {
        var a = new CountingSource();
        var b = new DelegateEventSource(info => new[] { Ev("b", "2026-12-15") });
        var engine = Engine(o => o.EventSources = new IEventSource[] { a, b });
        engine.Initialize();
        await engine.RefetchEventsAsync();
        Assert.Equal(new[] { "b", "s2" }, engine.GetEvents().Select(e => e.Id).OrderBy(x => x));
    }

    [Fact]
    public async Task FailingSourceIsReportedAndOthersStillLoad()
    {
        var failing = new DelegateEventSource((_, _) => Task.FromException<IEnumerable<EventInput>>(new InvalidOperationException("boom")));
        var ok = new DelegateEventSource(_ => new[] { Ev("ok", "2026-12-15") });
        var engine = Engine(o => o.EventSources = new IEventSource[] { failing, ok });
        var failures = new List<Exception>();
        engine.EventSourceFailed += (_, e) => failures.Add(e.Exception);
        engine.Initialize();
        await engine.RefetchEventsAsync();
        Assert.All(failures, f => Assert.Equal("boom", f.Message));
        Assert.Equal(2, failures.Count);  // once on Initialize, once on refetch
        Assert.Equal(new[] { "ok" }, engine.GetEvents().Select(e => e.Id));
        Assert.False(engine.IsLoading);
    }

    [Fact]
    public async Task ResultsOfAnOutdatedFetchAreIgnored()
    {
        var pending = new TaskCompletionSource<IEnumerable<EventInput>>();
        var first = true;
        var source = new DelegateEventSource((info, _) =>
        {
            if (!first) return Task.FromResult<IEnumerable<EventInput>>(new[] { Ev("new", "2027-01-15") });
            first = false;
            return pending.Task;
        });
        var engine = Engine(o => { o.View = BuiltInViews.DayGridMonth; o.EventSources = new[] { source }; });
        engine.Initialize();       // first fetch pending
        engine.Next();             // second fetch completes
        pending.SetResult(new[] { Ev("old", "2026-12-15") });
        await Task.Yield();
        Assert.Equal(new[] { "new" }, engine.GetEvents().Select(e => e.Id));
        Assert.False(engine.IsLoading);
    }
}
