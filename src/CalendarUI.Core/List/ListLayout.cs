using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

/// <summary>Sizes the list is laid out with, in DIP (the UIs derive them from their font).</summary>
public sealed record ListMetrics
{
    /// <summary>Height of a day heading (.5em padding above and below a line).</summary>
    public double DayHeadHeight { get; init; } = 37;

    /// <summary>Height of an event row (.5em padding above and below a line).</summary>
    public double EventHeight { get; init; } = 37;

    /// <summary>Horizontal padding of headings and rows (1.5em).</summary>
    public double Padding { get; init; } = 24;

    /// <summary>Width of the color tag of an event row (4px).</summary>
    public double TagWidth { get; init; } = 4;

    /// <summary>Space between the color tag and the text of an event row (8px).</summary>
    public double TagGap { get; init; } = 8;

    /// <summary>Height of the "no events" box (5em padding above and below a line).</summary>
    public double NoEventsHeight { get; init; } = 180;

    /// <summary>
    /// The sizes for a UI font: headings and rows are a line with .5em padding above and below, the horizontal padding is 1.5em.
    /// The color tag keeps its fixed size.
    /// </summary>
    /// <param name="fontSize">The font size in DIP.</param>
    /// <param name="lineHeight">The height of a line of text in that font.</param>
    public static ListMetrics FromFont(double fontSize, double lineHeight)
    {
        var row = Math.Ceiling(Math.Max(lineHeight, fontSize * 1.5) + fontSize);
        return new ListMetrics
        {
            DayHeadHeight = row,
            EventHeight = row,
            Padding = Math.Round(fontSize * 1.5),
            NoEventsHeight = Math.Ceiling(lineHeight + 10 * fontSize),
        };
    }
}

/// <summary>A day heading of the list; bounds relative to the body.</summary>
/// <param name="Bounds">The heading, in DIP.</param>
/// <param name="Date">The day.</param>
/// <param name="Text">The day formatted with listDayFormat, shown at the start.</param>
/// <param name="SideText">The day formatted with listDaySideFormat, shown at the end.</param>
/// <param name="IsToday">The day is today.</param>
/// <param name="IsHighlighted">The day is in highlightedDates.</param>
public sealed record ListDayHead(LayoutRect Bounds, DateTime Date, string Text, string SideText, bool IsToday, bool IsHighlighted);

/// <summary>An event row of the list; bounds relative to the body.</summary>
/// <param name="Bounds">The row, in DIP.</param>
/// <param name="Date">The day the row is listed under.</param>
/// <param name="Event">The event.</param>
/// <param name="Start">The start of the part of the event in that day.</param>
/// <param name="End">The end of the part of the event in that day.</param>
/// <param name="TimeText">The time of the part, formatted with eventTimeFormat; empty for all-day events and when eventContent gives the text.</param>
/// <param name="BackgroundColor">The color of the tag: the event's, its resource's, eventBackgroundColor or eventColor; null for the theme.</param>
public sealed record ListEventRow(
    LayoutRect Bounds,
    DateTime Date,
    CalendarEvent Event,
    DateTime Start,
    DateTime End,
    string TimeText,
    string? BackgroundColor)
{
    /// <summary>The text of the eventContent option, shown instead of the time and the title.</summary>
    public string? Content { get; init; }

    /// <summary>The text to show as the title: the eventContent text, else the event title.</summary>
    public string Title => Content ?? Event.Title;
}

/// <summary>
/// The layout of a list view (listDay/Week/Month/Year): a heading per day with events, then a row per event
/// (plugins/list View/Day/Event.svelte). Background events are not listed. When nothing is listed, the
/// "no events" text is shown instead.
/// </summary>
public sealed class ListLayout
{
    private ListLayout(CalendarEngine engine, ListMetrics metrics)
    {
        Engine = engine;
        Metrics = metrics;
    }

    /// <summary>The engine laid out.</summary>
    public CalendarEngine Engine { get; }
    /// <summary>The sizes the layout was made with.</summary>
    public ListMetrics Metrics { get; }
    /// <summary>The width of the list, in DIP: every heading and row is this wide.</summary>
    public double Width { get; private set; }
    /// <summary>The height of all headings and rows (or of the "no events" box), in DIP; the body scrolls when it is higher than the view.</summary>
    public double BodyHeight { get; private set; }
    /// <summary>The headings of the days that have events, top to bottom.</summary>
    public IReadOnlyList<ListDayHead> Days { get; private set; } = Array.Empty<ListDayHead>();
    /// <summary>The event rows, top to bottom; an event spanning several days has a row under each of them.</summary>
    public IReadOnlyList<ListEventRow> Events { get; private set; } = Array.Empty<ListEventRow>();

    /// <summary>No event is listed: show <see cref="NoEventsText"/> in <see cref="NoEventsBounds"/>.</summary>
    public bool IsEmpty { get; private set; }

    /// <summary>The text shown when no event is listed (option noEventsContent, else the built-in text); empty when events are listed.</summary>
    public string NoEventsText { get; private set; } = "";
    /// <summary>The "no events" box, relative to the body, in DIP; empty when events are listed.</summary>
    public LayoutRect NoEventsBounds { get; private set; }

    /// <summary>Lay out the current view of the engine (which must be a list view).</summary>
    /// <param name="engine">The engine.</param>
    /// <param name="width">Width of the list, in DIP.</param>
    /// <param name="metrics">Sizes derived from the UI font.</param>
    public static ListLayout Build(CalendarEngine engine, double width, ListMetrics metrics)
    {
        if (engine is null) throw new ArgumentNullException(nameof(engine));
        if (metrics is null) throw new ArgumentNullException(nameof(metrics));
        var layout = new ListLayout(engine, metrics) { Width = Math.Max(0, width) };
        layout.Compute();
        return layout;
    }

    private void Compute()
    {
        var e = Engine;
        var m = Metrics;
        var culture = e.Culture;
        var validRange = e.GetOption(CalendarOptionKeys.ValidRange);
        var highlighted = e.GetOption(CalendarOptionKeys.HighlightedDates);
        var dayFormat = e.GetOption(CalendarOptionKeys.ListDayFormat);
        var sideFormat = e.GetOption(CalendarOptionKeys.ListDaySideFormat);
        var events = e.FilteredEvents.Where(ev => ev.Display != EventDisplay.Background).ToArray();

        var days = new List<ListDayHead>();
        var rows = new List<ListEventRow>();
        var y = 0.0;
        foreach (var date in e.ViewDates)
        {
            if (validRange.IsOutside(date)) continue;
            var end = date.AddDays(1);
            var chunks = events.Where(ev => ev.Intersects(date, end)).ToArray();
            if (chunks.Length == 0) continue;
            days.Add(new ListDayHead(new LayoutRect(0, y, Width, m.DayHeadHeight), date, dayFormat.Format(date, culture),
                sideFormat.Format(date, culture), date == e.Today, highlighted.Contains(date)));
            y += m.DayHeadHeight;
            foreach (var ev in chunks)
            {
                var start = ev.Start > date ? ev.Start : date;
                var chunkEnd = ev.End < end ? ev.End : end;
                rows.Add(new ListEventRow(new LayoutRect(0, y, Width, m.EventHeight), date, ev, start, chunkEnd,
                    e.EventTimeText(ev, start, chunkEnd), AllDayChunks.BackgroundColorOf(e, ev))
                {
                    Content = e.EventContentText(ev, start, chunkEnd),
                });
                y += m.EventHeight;
            }
        }
        Days = days;
        Events = rows;
        IsEmpty = days.Count == 0;
        if (IsEmpty)
        {
            NoEventsText = e.GetOption(CalendarOptionKeys.NoEventsContent) ?? CalendarTexts.Get("noEvents", culture);
            NoEventsBounds = new LayoutRect(0, 0, Width, m.NoEventsHeight);
            y = m.NoEventsHeight;
        }
        BodyHeight = y;
    }

    /// <summary>The event row at a point of the body.</summary>
    public ListEventRow? EventAt(double x, double y) => Events.FirstOrDefault(r => r.Bounds.Contains(x, y));

    /// <summary>Call noEventsClick when the point is on the "no events" box; returns whether it was.</summary>
    public bool ClickNoEvents(double x, double y)
    {
        if (!IsEmpty || !NoEventsBounds.Contains(x, y)) return false;
        Engine.GetOption(CalendarOptionKeys.NoEventsClick)?.Invoke(Engine.View);
        return true;
    }

    /// <summary>The day heading that sticks at the top when the body is scrolled to <paramref name="scrollY"/> (days.css sticky).</summary>
    public ListDayHead? StickyDayAt(double scrollY) => Days.LastOrDefault(d => d.Bounds.Y <= scrollY);
}
