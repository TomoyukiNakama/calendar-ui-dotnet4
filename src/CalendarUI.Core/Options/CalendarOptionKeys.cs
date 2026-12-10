using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

public sealed class EventFilterInfo
{
    internal EventFilterInfo(CalendarEvent @event, int index, IReadOnlyList<CalendarEvent> events, CalendarView view)
    {
        Event = @event;
        Index = index;
        Events = events;
        View = view;
    }

    public CalendarEvent Event { get; }
    public int Index { get; }
    public IReadOnlyList<CalendarEvent> Events { get; }
    public CalendarView View { get; }
}

/// <summary>
/// All options, named after the reference options (refs/calendar/packages/core/src/storage/options.js and
/// the plugins' createOptions). The default values are the reference defaults; see docs/spec/02-api.md §6.
/// </summary>
public static class CalendarOptionKeys
{
    // --- Date and range -------------------------------------------------------------------------

    /// <summary>The current date; null means today. Set to midnight.</summary>
    public static readonly CalendarOption<DateTime?> Date =
        new("date", null, d => d.HasValue ? DateMath.Midnight(d.Value) : null);

    /// <summary>The length of the view. Built-in views override it.</summary>
    public static readonly CalendarOption<CalendarDuration> Duration =
        new("duration", CalendarDuration.FromWeeks(1));

    /// <summary>How far prev/next move; null means <see cref="Duration"/>.</summary>
    public static readonly CalendarOption<CalendarDuration?> DateIncrement = new("dateIncrement", null);

    public static readonly CalendarOption<DayOfWeek> FirstDay = new("firstDay", DayOfWeek.Sunday);

    /// <summary>Days of week that are not displayed. Duplicates are removed.</summary>
    public static readonly CalendarOption<IReadOnlyList<DayOfWeek>> HiddenDays =
        new("hiddenDays", Array.Empty<DayOfWeek>(), days => (days ?? Array.Empty<DayOfWeek>()).Distinct().ToArray());

    /// <summary>Dates that are highlighted. Set to midnight.</summary>
    public static readonly CalendarOption<IReadOnlyList<DateTime>> HighlightedDates =
        new("highlightedDates", Array.Empty<DateTime>(),
            dates => (dates ?? Array.Empty<DateTime>()).Select(DateMath.Midnight).ToArray());

    /// <summary>The dates the user can navigate to and interact with. Bounds are set to midnight.</summary>
    public static readonly CalendarOption<ValidRange> ValidRange =
        new("validRange", CalendarUI.ValidRange.Unbounded, r => r.ToMidnight());

    // --- View ---------------------------------------------------------------------------------------

    /// <summary>The name of the current view, built-in or defined in Views.</summary>
    public static readonly CalendarOption<string> View = new("view", "dayGridMonth");

    /// <summary>Whether the end time of events is displayed. Day grid views turn it off.</summary>
    public static readonly CalendarOption<bool> DisplayEventEnd = new("displayEventEnd", true);

    // --- Events -------------------------------------------------------------------------------------

    /// <summary>The events, used when there are no event sources. Assign a new list to change them.</summary>
    public static readonly CalendarOption<IReadOnlyList<EventInput>> Events =
        new("events", Array.Empty<EventInput>(), e => e ?? Array.Empty<EventInput>());

    public static readonly CalendarOption<IReadOnlyList<IEventSource>> EventSources =
        new("eventSources", Array.Empty<IEventSource>(), s => s ?? Array.Empty<IEventSource>());

    /// <summary>Do not fetch again when the new range is within the fetched one.</summary>
    public static readonly CalendarOption<bool> LazyFetching = new("lazyFetching", true);

    /// <summary>Return false to hide an event.</summary>
    public static readonly CalendarOption<Func<EventFilterInfo, bool>?> EventFilter = new("eventFilter", null);

    /// <summary>Sort order of events; null means by start, all-day events first.</summary>
    public static readonly CalendarOption<Comparison<CalendarEvent>?> EventOrder = new("eventOrder", null);
}
