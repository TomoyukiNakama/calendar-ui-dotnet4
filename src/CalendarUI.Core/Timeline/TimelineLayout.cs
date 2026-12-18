using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

/// <summary>Sizes the timeline is laid out with, in DIP (the UIs derive them from their font).</summary>
public sealed record TimelineMetrics
{
    /// <summary>Height of a header row (months, week numbers, days, time slots).</summary>
    public double HeaderHeight { get; init; } = 33;

    /// <summary>Height of an event bar.</summary>
    public double EventHeight { get; init; } = 22;

    /// <summary>Space left below the events of a row (--ec-event-col-gap).</summary>
    public double EventColumnGap { get; init; } = 6;

    /// <summary>The smallest height of a row: one line with the padding of a resource label (.ec-row-head).</summary>
    public double MinRowHeight { get; init; } = 34;

    /// <summary>The smallest width of a day in timelineMonth / timelineYear (minmax(4em, 1fr)).</summary>
    public double MinDayWidth { get; init; } = 56;

    /// <summary>Horizontal padding of the resource labels in the sidebar (.75rem).</summary>
    public double SidebarPadding { get; init; } = 12;

    /// <summary>Indentation of a level of nested resources in the sidebar: an expander and its margin (1.25em + .25em).</summary>
    public double IndentWidth { get; init; } = 21;

    /// <summary>The size of the square expander button of a resource with children (1.25em).</summary>
    public double ExpanderSize { get; init; } = 18;

    /// <summary>The sizes for a UI font: header rows and events like the day grid, rows and day widths in em.</summary>
    /// <param name="fontSize">The font size in DIP.</param>
    /// <param name="lineHeight">The height of a line of text in that font.</param>
    /// <param name="smallLineHeight">The height of a line of the smaller event font.</param>
    public static TimelineMetrics FromFont(double fontSize, double lineHeight, double smallLineHeight)
    {
        var day = DayGridMetrics.FromFont(fontSize, lineHeight, smallLineHeight);
        return new TimelineMetrics
        {
            HeaderHeight = day.HeaderHeight,
            EventHeight = day.EventHeight,
            EventColumnGap = day.EventColumnGap,
            MinRowHeight = Math.Ceiling(Math.Max(lineHeight, fontSize * 1.5) + 2 * Math.Round(fontSize * 0.375) + 1),
            MinDayWidth = Math.Ceiling(fontSize * 4),
            SidebarPadding = Math.Round(fontSize * 0.75),
            IndentWidth = Math.Ceiling(fontSize * 1.5),
            ExpanderSize = Math.Ceiling(fontSize * 1.25),
        };
    }
}

/// <summary>What a header cell of the timeline shows.</summary>
public enum TimelineHeaderKind
{
    /// <summary>A month (timelineMonth / timelineYear, option monthHeaderFormat).</summary>
    Month,

    /// <summary>A week number (option weekNumbers).</summary>
    Week,

    /// <summary>A day (option dayHeaderFormat).</summary>
    Day,

    /// <summary>The time of a slot label (options slotLabelFormat, slotLabelInterval).</summary>
    Slot,
}

/// <summary>A header cell; bounds relative to the top of the header, X in the scrolling grid (0 = the start of the first day).</summary>
/// <param name="Bounds">The cell, in DIP.</param>
/// <param name="Date">The first day of the cell (with its time for slot labels).</param>
/// <param name="Text">The formatted text.</param>
/// <param name="Kind">The header row the cell is in.</param>
public sealed record TimelineHeaderCell(LayoutRect Bounds, DateTime Date, string Text, TimelineHeaderKind Kind)
{
    /// <summary>The day is today (day cells).</summary>
    public bool IsToday { get; init; }

    /// <summary>The day is outside validRange.</summary>
    public bool IsDisabled { get; init; }

    /// <summary>The day is in highlightedDates (day cells).</summary>
    public bool IsHighlighted { get; init; }
}

/// <summary>A day of the timeline: a column over all rows. Bounds relative to the body, X in the grid.</summary>
/// <param name="Bounds">The column over all rows, in DIP.</param>
/// <param name="Date">The day.</param>
/// <param name="Column">The index of the day in the view.</param>
/// <param name="Start">The first time shown on the day (slotMinTime; the day itself in month views).</param>
/// <param name="End">The end of the time shown on the day (slotMaxTime; the next day in month views).</param>
/// <param name="IsToday">The day is today.</param>
/// <param name="IsDisabled">The day is outside validRange.</param>
/// <param name="IsHighlighted">The day is in highlightedDates.</param>
/// <param name="IsLastColumn">The day is the last one of the view.</param>
public sealed record TimelineColumn(LayoutRect Bounds, DateTime Date, int Column, DateTime Start, DateTime End,
    bool IsToday, bool IsDisabled, bool IsHighlighted, bool IsLastColumn);

/// <summary>A row of the timeline: the only one, or the row of a resource. Bounds relative to the body, X in the grid.</summary>
/// <param name="Bounds">The row over all days, in DIP.</param>
/// <param name="Index">The index of the row.</param>
/// <param name="Resource">The resource of the row; null in timelines without resources.</param>
/// <param name="IsLastRow">The row is the last one (it fills the rest of the view).</param>
public sealed record TimelineRow(LayoutRect Bounds, int Index, CalendarResource? Resource, bool IsLastRow)
{
    /// <summary>The text of the resource label in the sidebar (resource timelines).</summary>
    public string Label { get; init; } = "";

    /// <summary>The resource has children: an expander is shown before its label.</summary>
    public bool HasChildren { get; init; }

    /// <summary>The children of the resource are shown.</summary>
    public bool IsExpanded { get; init; }

    /// <summary>The expander of the row, in sidebar coordinates (Y relative to the body), when the resource has children.</summary>
    public LayoutRect? ExpanderBounds { get; init; }

    /// <summary>The icon of the expander: "+" to expand, "−" to collapse (options icons.expand / icons.collapse).</summary>
    public string ExpanderText { get; init; } = "";

    /// <summary>The tooltip of the expander: "Expand" or "Collapse" (options buttonText.expand / buttonText.collapse).</summary>
    public string ExpanderToolTip { get; init; } = "";

    /// <summary>The left of the label in the sidebar, after the indentation of nested resources and the expander.</summary>
    public double LabelX { get; init; }
}

/// <summary>An event (its part in a row). Bounds relative to the body, X in the grid.</summary>
/// <param name="Event">The event.</param>
/// <param name="Start">The start of the part shown.</param>
/// <param name="End">The end of the part shown.</param>
/// <param name="Row">The index of the row.</param>
/// <param name="Column">The index of the first day of the part.</param>
/// <param name="Bounds">The event bar, in DIP.</param>
/// <param name="TimeText">The time shown before the title (empty for all-day events).</param>
/// <param name="StartClipped">The event starts before the part (no rounded start).</param>
/// <param name="EndClipped">The event ends after the part (no rounded end).</param>
/// <param name="BackgroundColor">The background color: the event's, its resource's, eventBackgroundColor or eventColor; null for the theme.</param>
/// <param name="TextColor">The text color, resolved like the background; null for the theme.</param>
public sealed record TimelineEventBox(
    CalendarEvent Event,
    DateTime Start,
    DateTime End,
    int Row,
    int Column,
    LayoutRect Bounds,
    string TimeText,
    bool StartClipped,
    bool EndClipped,
    string? BackgroundColor,
    string? TextColor)
{
    /// <summary>A background event, drawn over the whole height of its row.</summary>
    public bool IsBackground => Event.Display == EventDisplay.Background;

    /// <summary>The text of the eventContent option, shown instead of the time and the title.</summary>
    public string? Content { get; init; }

    /// <summary>The text to show as the title: the eventContent text, else the event title.</summary>
    public string Title => Content ?? Event.Title;

    /// <summary>The event being dragged or resized, drawn faded at its old place.</summary>
    public bool IsGhost { get; init; }

    /// <summary>The preview of a drag or resize, drawn on top.</summary>
    public bool IsPreview { get; init; }

    /// <summary>The "pointer" event at the time under the pointer (option pointer).</summary>
    public bool IsPointer => Event.Display == EventDisplay.Pointer;
}

/// <summary>
/// The layout of a timeline view (timelineDay/Week/Month/Year, and resourceTimeline… with a row per resource): header rows,
/// day columns as wide as their time slots (or days filling the width in the month and year views), rows with their events
/// stacked without overlapping, background events, selection and now indicator. Port of plugins/timeline (derived.js,
/// lib.js, View.svelte, Event.svelte, NowIndicator.svelte) and plugins/resource-timeline. The grid scrolls in both
/// directions: the header scrolls horizontally with it, the sidebar of resource timelines vertically.
/// </summary>
public sealed class TimelineLayout
{
    private double _slotWidth;
    private double _step;

    private TimelineLayout(CalendarEngine engine, TimelineMetrics metrics)
    {
        Engine = engine;
        Metrics = metrics;
    }

    /// <summary>The engine laid out.</summary>
    public CalendarEngine Engine { get; }

    /// <summary>The sizes the layout was made with.</summary>
    public TimelineMetrics Metrics { get; }

    /// <summary>The width of the view the layout was made for.</summary>
    public double ViewportWidth { get; private set; }

    /// <summary>The width of the resource sidebar; 0 in timelines without resources.</summary>
    public double SidebarWidth { get; private set; }

    /// <summary>The view shows resources (resourceTimeline…): a row per resource and a sidebar with their labels.</summary>
    public bool HasResources { get; private set; }

    /// <summary>The slots are days (timelineMonth / timelineYear, or a timeline whose slotDuration has no time).</summary>
    public bool IsMonthView { get; private set; }

    /// <summary>The width of the grid: all days (it may be wider than the view, which then scrolls).</summary>
    public double GridWidth { get; private set; }

    /// <summary>The height of the header rows.</summary>
    public double HeaderHeight { get; private set; }

    /// <summary>The height of all rows.</summary>
    public double BodyHeight { get; private set; }

    /// <summary>The cells of all header rows.</summary>
    public IReadOnlyList<TimelineHeaderCell> HeaderCells { get; private set; } = Array.Empty<TimelineHeaderCell>();

    /// <summary>The days, left to right.</summary>
    public IReadOnlyList<TimelineColumn> Columns { get; private set; } = Array.Empty<TimelineColumn>();

    /// <summary>The rows, top to bottom: one, or one per shown resource.</summary>
    public IReadOnlyList<TimelineRow> Rows { get; private set; } = Array.Empty<TimelineRow>();

    /// <summary>X of the vertical lines of the body: at every slot label and between the days.</summary>
    public IReadOnlyList<double> GridLines { get; private set; } = Array.Empty<double>();

    /// <summary>The events in rendering order, background events excluded.</summary>
    public IReadOnlyList<TimelineEventBox> Events { get; private set; } = Array.Empty<TimelineEventBox>();

    /// <summary>Background events over the whole height of their rows.</summary>
    public IReadOnlyList<TimelineEventBox> BackgroundEvents { get; private set; } = Array.Empty<TimelineEventBox>();

    /// <summary>The selection, one rectangle per row it is in.</summary>
    public IReadOnlyList<LayoutRect> Selection { get; private set; } = Array.Empty<LayoutRect>();

    /// <summary>The color of the selection (option selectBackgroundColor); null for the event color.</summary>
    public string? SelectionColor { get; private set; }

    /// <summary>X of the now indicator in the grid; null when hidden, not today, or in month views.</summary>
    public double? NowIndicatorX { get; private set; }

    /// <summary>The horizontal scroll offset showing scrollTime of today, or of the first day when today is not shown.</summary>
    public double InitialScrollX { get; private set; }

    /// <summary>Lay out the current view of the engine (which must be a timeline view).</summary>
    /// <param name="engine">The engine.</param>
    /// <param name="width">Width of the view.</param>
    /// <param name="height">Height of the view: the last row fills what the other rows leave.</param>
    /// <param name="metrics">Sizes derived from the UI font.</param>
    /// <param name="measureText">Width of a text in the UI font, used to size the sidebar.</param>
    public static TimelineLayout Build(CalendarEngine engine, double width, double height, TimelineMetrics metrics,
        Func<string, double> measureText)
    {
        if (engine is null) throw new ArgumentNullException(nameof(engine));
        if (metrics is null) throw new ArgumentNullException(nameof(metrics));
        if (measureText is null) throw new ArgumentNullException(nameof(measureText));
        var layout = new TimelineLayout(engine, metrics) { ViewportWidth = Math.Max(0, width) };
        layout.Compute(Math.Max(0, height), measureText);
        return layout;
    }

    private void Compute(double viewportHeight, Func<string, double> measureText)
    {
        var e = Engine;
        var m = Metrics;
        var culture = e.Culture;
        var dates = e.ViewDates;
        var validRange = e.GetOption(CalendarOptionKeys.ValidRange);
        var highlighted = e.GetOption(CalendarOptionKeys.HighlightedDates);
        var slotDuration = e.GetOption(CalendarOptionKeys.SlotDuration);
        var today = e.Today;
        if (dates.Count == 0) return;

        _slotWidth = Math.Max(1, e.GetOption(CalendarOptionKeys.SlotWidth));
        IsMonthView = slotDuration.Seconds == 0;
        _step = IsMonthView ? 86400 : slotDuration.Seconds;
        var periodicity = e.GetOption(CalendarOptionKeys.SlotLabelInterval) is { } interval
            ? Math.Max(1, (int)Math.Ceiling(interval.Seconds / _step))
            : _step < 3600 ? 2 : 1;

        // --- rows and sidebar (resource-timeline: a row per shown resource)
        HasResources = e.ViewDefinition.HasResources;
        IReadOnlyList<CalendarResource?> resources = HasResources
            ? e.ViewResources.Cast<CalendarResource?>().ToArray()
            : new CalendarResource?[] { null };
        // Expanders (and their room) on every row as soon as a resource has children (derived.js nestedResources)
        var withExpanders = HasResources && e.Resources.Any(r => r.Children.Count > 0);
        if (HasResources)
        {
            var widest = e.ViewResources
                .Select(r => r.Level * m.IndentWidth + (withExpanders ? m.IndentWidth : 0) + measureText(e.ResourceLabelText(r)))
                .DefaultIfEmpty(0).Max();
            SidebarWidth = Math.Min(ViewportWidth / 2, Math.Ceiling(widest + 2 * m.SidebarPadding + 1));
        }

        // --- columns: the time of each day (dayTimeLimits) in slots, or a day per column in month views
        var available = Math.Max(0, ViewportWidth - SidebarWidth);
        var dayWidth = IsMonthView ? Math.Max(m.MinDayWidth, Math.Floor(available / dates.Count)) : 0;
        var columns = new List<TimelineColumn>();
        var lines = new List<double>();
        var slotCells = new List<TimelineHeaderCell>();
        var labelFormat = e.GetOption(CalendarOptionKeys.SlotLabelFormat);
        var x = 0.0;
        for (var c = 0; c < dates.Count; c++)
        {
            var date = dates[c];
            DateTime start, end;
            double width;
            if (IsMonthView)
            {
                start = date;
                end = date.AddDays(1);
                width = dayWidth;
            }
            else
            {
                var (min, max) = TimeGridLayout.SlotTimeLimits(e, new[] { date });
                start = DateMath.AddDuration(date, min);
                end = DateMath.AddDuration(date, max);
                var slots = Math.Max(0, (int)Math.Ceiling((max.Seconds - min.Seconds) / _step));
                width = slots * _slotWidth;
                // A label every `periodicity` slots, the last one gets what is left (lib/slots.js createSlots)
                for (var i = 0; i < slots; i += periodicity)
                {
                    var span = Math.Min(periodicity, slots - i);
                    var time = start.AddSeconds(i * _step);
                    slotCells.Add(new TimelineHeaderCell(new LayoutRect(x + i * _slotWidth, 0, span * _slotWidth, m.HeaderHeight),
                        time, labelFormat.Format(time, culture), TimelineHeaderKind.Slot)
                    {
                        IsDisabled = validRange.IsOutside(date),
                    });
                    if (i + span < slots) lines.Add(x + (i + span) * _slotWidth);
                }
            }
            columns.Add(new TimelineColumn(new LayoutRect(x, 0, width, 0), date, c, start, end, date == today,
                validRange.IsOutside(date), highlighted.Contains(date), c == dates.Count - 1));
            x += width;
            if (c < dates.Count - 1) lines.Add(x);
        }
        GridWidth = x;
        GridLines = lines;

        // --- header rows: months, week numbers, days, slots (View.svelte, derived.js extraHeads)
        var header = new List<TimelineHeaderCell>();
        var y = 0.0;
        var duration = e.GetOption(CalendarOptionKeys.Duration);
        void Groups(TimelineHeaderKind kind, Func<DateTime, int> key, Func<DateTime, string> text, bool redundantAlone)
        {
            var groups = new List<(int Key, int First, int Last)>();
            for (var c = 0; c < columns.Count; c++)
            {
                var k = key(columns[c].Date);
                if (groups.Count > 0 && groups[groups.Count - 1].Key == k)
                {
                    groups[groups.Count - 1] = (k, groups[groups.Count - 1].First, c);
                }
                else
                {
                    groups.Add((k, c, c));
                }
            }
            // A single header is redundant when the view spans exactly one whole month or week
            if (groups.Count == 1 && redundantAlone) return;
            foreach (var (_, first, last) in groups)
            {
                var b = columns[first].Bounds;
                header.Add(new TimelineHeaderCell(new LayoutRect(b.X, y, columns[last].Bounds.Right - b.X, m.HeaderHeight),
                    columns[first].Date, text(columns[first].Date), kind));
            }
            y += m.HeaderHeight;
        }
        if (IsMonthView && (duration.Months != 0 || duration.Years != 0))
        {
            // The month row of the month and year views (features 'month')
            var monthFormat = e.GetOption(CalendarOptionKeys.MonthHeaderFormat);
            Groups(TimelineHeaderKind.Month, d => d.Year * 12 + d.Month, d => monthFormat.Format(d, culture),
                duration.Months == 1 && duration.Years == 0 && duration.Days == 0 && duration.Seconds == 0);
        }
        if (e.GetOption(CalendarOptionKeys.WeekNumbers))
        {
            var firstDay = e.GetOption(CalendarOptionKeys.FirstDay);
            var content = e.GetOption(CalendarOptionKeys.WeekNumberContent);
            Groups(TimelineHeaderKind.Week, d => DateMath.GetWeekNumber(d, firstDay),
                d =>
                {
                    var week = DateMath.GetWeekNumber(d, firstDay);
                    return content?.Invoke(week, d) ?? "W" + week.ToString("00", culture);
                },
                duration.InWeeks && duration.Days == 7 && duration.Years == 0 && duration.Months == 0 && duration.Seconds == 0);
        }
        var dayHeaderFormat = e.GetOption(CalendarOptionKeys.DayHeaderFormat);
        foreach (var column in columns)
        {
            header.Add(new TimelineHeaderCell(new LayoutRect(column.Bounds.X, y, column.Bounds.Width, m.HeaderHeight), column.Date,
                dayHeaderFormat.Format(column.Date, culture), TimelineHeaderKind.Day)
            {
                IsToday = column.IsToday, IsDisabled = column.IsDisabled, IsHighlighted = column.IsHighlighted,
            });
        }
        y += m.HeaderHeight;
        if (!IsMonthView)
        {
            var slotY = y;
            header.AddRange(slotCells.Select(cell => cell with { Bounds = cell.Bounds with { Y = slotY } }));
            y += m.HeaderHeight;
        }
        HeaderHeight = y;
        HeaderCells = header;

        // --- chunks per row (derived.js eventChunks, lib.js createChunks)
        var chunks = new List<Chunk>();
        var background = new List<Chunk>();
        foreach (var ev in e.FilteredEvents)
        {
            var isBackground = ev.Display == EventDisplay.Background;
            if (isBackground && IsMonthView && !ev.AllDay) continue;
            for (var r = 0; r < resources.Count; r++)
            {
                if (CreateChunk(ev, r, resources[r], columns) is { } chunk) (isBackground ? background : chunks).Add(chunk);
            }
        }

        // --- vertical layout in each row (lib.js prepareChunks + layoutChunks; all events are EventHeight high)
        LayoutChunks(PrepareChunks(chunks), m.EventHeight, e.GetOption(CalendarOptionKeys.EventGap));
        var rowHeights = new double[resources.Count];
        for (var r = 0; r < resources.Count; r++)
        {
            var content = chunks.Where(c => c.Row == r).Select(c => c.Bottom + m.EventColumnGap).DefaultIfEmpty(0).Max();
            rowHeights[r] = Math.Ceiling(Math.Max(m.MinRowHeight, content + 1));
        }
        // The last row fills the rest of the view (--ec-grid-rows: … 1fr)
        var last = rowHeights.Length - 1;
        var rest = Math.Floor(viewportHeight - HeaderHeight - rowHeights.Take(last).Sum());
        if (rest > rowHeights[last]) rowHeights[last] = rest;

        var rows = new List<TimelineRow>();
        var top = 0.0;
        for (var r = 0; r < resources.Count; r++)
        {
            var row = new TimelineRow(new LayoutRect(0, top, GridWidth, rowHeights[r]), r, resources[r], r == last);
            if (resources[r] is { } resource)
            {
                var indent = m.SidebarPadding + resource.Level * m.IndentWidth;
                var hasChildren = resource.Children.Count > 0;
                var expanded = hasChildren && e.IsResourceExpanded(resource);
                var lineTop = top + (Math.Min(rowHeights[r], m.MinRowHeight) - m.ExpanderSize) / 2;
                row = row with
                {
                    Label = e.ResourceLabelText(resource),
                    HasChildren = hasChildren,
                    IsExpanded = expanded,
                    ExpanderBounds = hasChildren ? new LayoutRect(indent, Math.Round(lineTop), m.ExpanderSize, m.ExpanderSize) : null,
                    ExpanderText = !hasChildren ? "" : expanded ? e.IconOf(CalendarTexts.Collapse, "\u2212") : e.IconOf(CalendarTexts.Expand, "+"),
                    ExpanderToolTip = !hasChildren ? "" : e.GetButtonText(expanded ? CalendarTexts.Collapse : CalendarTexts.Expand),
                    LabelX = indent + (withExpanders ? m.IndentWidth : 0),
                };
            }
            rows.Add(row);
            top += rowHeights[r];
        }
        Rows = rows;
        BodyHeight = top;
        Columns = columns.Select(c => c with { Bounds = c.Bounds with { Height = top } }).ToArray();

        Events = chunks.Select(c => ToBox(c, c.Bounds with { Y = rows[c.Row].Bounds.Y + c.Top, Height = m.EventHeight })).ToArray();
        BackgroundEvents = background.Select(c => ToBox(c, c.Bounds with
        {
            Y = rows[c.Row].Bounds.Y,
            Height = Math.Max(0, rows[c.Row].Bounds.Height - 1),
        })).ToArray();

        // --- interaction: preview (at the top of its ghost in the row) and pointer events (derived.js iEventChunks), selection
        var extra = new List<TimelineEventBox>();
        foreach (var ev in new[] { e.PointerEvent, e.InteractionPreview })
        {
            if (ev == null) continue;
            for (var r = 0; r < resources.Count; r++)
            {
                if (CreateChunk(ev, r, resources[r], columns, allowZero: true) is not { } chunk) continue;
                var ghost = chunks.FirstOrDefault(c => c.Row == r && e.IsGhost(c.Event));
                var chunkTop = ghost?.Top ?? 1;
                extra.Add(ToBox(chunk, chunk.Bounds with { Y = rows[r].Bounds.Y + chunkTop, Height = m.EventHeight })
                    with { IsPreview = ev.Display == EventDisplay.Preview });
            }
        }
        if (extra.Count > 0) Events = Events.Concat(extra).ToArray();
        if (e.Selection is { } selection)
        {
            SelectionColor = selection.BackgroundColor;
            var rects = new List<LayoutRect>();
            for (var r = 0; r < resources.Count; r++)
            {
                if (CreateChunk(selection, r, resources[r], columns, fullWidth: true) is { } chunk)
                {
                    rects.Add(new LayoutRect(chunk.Bounds.X, rows[r].Bounds.Y, chunk.Bounds.Width, Math.Max(0, rows[r].Bounds.Height - 1)));
                }
            }
            Selection = rects;
        }

        // --- now indicator (NowIndicator.svelte: not in month views)
        if (!IsMonthView && e.GetOption(CalendarOptionKeys.NowIndicator))
        {
            var now = e.Now;
            var column = columns.FirstOrDefault(c => c.Date == today);
            if (column != null && now >= column.Start && now <= column.End)
            {
                NowIndicatorX = column.Bounds.X + Px((now - column.Start).TotalSeconds);
            }
        }

        // --- scrollTime (View.svelte scrollToTime): today, or the first day when today is not shown
        var inView = today >= dates[0] && today <= dates[dates.Count - 1];
        if (IsMonthView)
        {
            InitialScrollX = inView ? columns.FirstOrDefault(c => c.Date >= today)?.Bounds.X ?? 0 : 0;
        }
        else
        {
            var scrollTime = e.GetOption(CalendarOptionKeys.ScrollTime).Seconds;
            foreach (var column in columns)
            {
                if (inView && column.Date < today) continue;
                var min = (column.Start - column.Date).TotalSeconds;
                var max = (column.End - column.Date).TotalSeconds;
                InitialScrollX = column.Bounds.X + Px(Math.Max(Math.Min(scrollTime, max) - min, 0));
                break;
            }
        }
    }

    private double Px(double seconds) => seconds / _step * _slotWidth;

    /// <summary>
    /// lib.js createChunks: the part of an event in a row, over the days (or their shown times) it intersects; hidden hours
    /// between days are skipped, so the width is the visible time.
    /// </summary>
    private Chunk? CreateChunk(CalendarEvent ev, int row, CalendarResource? resource, IReadOnlyList<TimelineColumn> columns,
        bool allowZero = false, bool fullWidth = false)
    {
        if (resource != null && !ev.ResourceIds.Contains(resource.Id)) return null;   // eventInRow
        Chunk? chunk = null;
        var width = 0.0;
        foreach (var column in columns)
        {
            if (column.IsDisabled) continue;
            var (start, end) = IsMonthView ? (column.Date, column.Date.AddDays(1)) : (column.Start, column.End);
            var intersects = ev.Intersects(start, end) || allowZero && ev.Start == ev.End && ev.Start >= start && ev.Start < end;
            if (!intersects) continue;
            var visibleStart = ev.Start > start ? ev.Start : start;
            var visibleEnd = ev.End < end ? ev.End : end;
            if (chunk == null)
            {
                var left = IsMonthView ? 0 : Px((visibleStart - start).TotalSeconds);
                chunk = new Chunk
                {
                    Event = ev, Row = row, Column = column.Column, Resource = resource, Start = visibleStart, First = column.Column,
                    Bounds = new LayoutRect(column.Bounds.X + left, 0, 0, 0),
                };
            }
            chunk.End = visibleEnd;
            chunk.Last = column.Column;
            width += IsMonthView ? column.Bounds.Width : Px((visibleEnd - visibleStart).TotalSeconds);
        }
        if (chunk == null) return null;
        // events.css: in month views an event is as wide as its days less the gap; otherwise as long as its time
        if (IsMonthView && !fullWidth) width = Math.Max(0, width - Metrics.EventColumnGap);
        chunk.Bounds = chunk.Bounds with { Width = width };
        // The part of the row the chunk takes (prepareChunks span): its columns in month views, its time otherwise
        chunk.SpanStart = IsMonthView ? chunk.First : chunk.Start.Ticks;
        chunk.SpanEnd = IsMonthView ? chunk.Last + 1 : chunk.End.Ticks;
        return chunk;
    }

    private sealed class Chunk
    {
        public CalendarEvent Event = null!;
        public CalendarResource? Resource;
        public int Row, Column, First, Last;
        public DateTime Start, End;
        public LayoutRect Bounds;
        public long SpanStart, SpanEnd;
        public List<Chunk> Rivals = new();
        public double Top, Bottom;
    }

    private sealed class Unit
    {
        public int Row;
        public readonly List<Chunk> Chunks = new();
        public long SpanStart, SpanEnd;
        public List<Unit> Rivals = new();
        public double Top, Bottom;
    }

    private static bool SpansIntersect(long start, long end, long otherStart, long otherEnd) => start < otherEnd && end > otherStart;

    /// <summary>
    /// lib.js prepareChunks: the chunks of a layoutGroup in a row make a unit, any other chunk is a unit of its own; each
    /// chunk and each unit gets the earlier ones whose spans intersect as its rivals.
    /// </summary>
    private static List<Unit> PrepareChunks(List<Chunk> chunks)
    {
        var units = new List<Unit>();
        var groups = new Dictionary<(int, string), Unit>();
        foreach (var chunk in chunks)
        {
            Unit? unit = null;
            if (chunk.Event.LayoutGroup is { } group) groups.TryGetValue((chunk.Row, group), out unit);
            if (unit == null)
            {
                unit = new Unit { Row = chunk.Row, SpanStart = chunk.SpanStart, SpanEnd = chunk.SpanEnd };
                units.Add(unit);
                if (chunk.Event.LayoutGroup is { } key) groups[(chunk.Row, key)] = unit;
            }
            chunk.Rivals = unit.Chunks.Where(o => SpansIntersect(o.SpanStart, o.SpanEnd, chunk.SpanStart, chunk.SpanEnd)).ToList();
            unit.Chunks.Add(chunk);
            unit.SpanStart = Math.Min(unit.SpanStart, chunk.SpanStart);
            unit.SpanEnd = Math.Max(unit.SpanEnd, chunk.SpanEnd);
        }
        for (var i = 0; i < units.Count; i++)
        {
            var unit = units[i];
            unit.Rivals = units.Take(i)
                .Where(o => o.Row == unit.Row && SpansIntersect(o.SpanStart, o.SpanEnd, unit.SpanStart, unit.SpanEnd))
                .ToList();
        }
        return units;
    }

    /// <summary>lib.js layoutChunks: the chunks of each unit among themselves, then the unit in its row (from a top of 1).</summary>
    private static void LayoutChunks(List<Unit> units, double height, double gap)
    {
        foreach (var unit in units)
        {
            var unitHeight = 0.0;
            foreach (var chunk in unit.Chunks)
            {
                chunk.Top = Place(chunk.Rivals.Select(c => (c.Top, c.Bottom)), height, 0, gap);
                chunk.Bottom = chunk.Top + height;
                unitHeight = Math.Max(unitHeight, chunk.Bottom);
            }
            unit.Top = Place(unit.Rivals.Select(u => (u.Top, u.Bottom)), unitHeight, 1, gap);
            unit.Bottom = unit.Top + unitHeight;
            foreach (var chunk in unit.Chunks)
            {
                chunk.Top += unit.Top;
                chunk.Bottom += unit.Top;
            }
        }
    }

    /// <summary>lib.js place (not strict): the topmost gap among the placed rivals that the item fits in.</summary>
    private static double Place(IEnumerable<(double Top, double Bottom)> rivals, double height, double top, double gap)
    {
        foreach (var other in rivals.OrderBy(o => o.Top))
        {
            if (other.Top >= top + height) break;
            if (top < other.Bottom) top = other.Bottom + gap;
        }
        return top;
    }

    private TimelineEventBox ToBox(Chunk c, LayoutRect bounds)
    {
        var (startClipped, endClipped) = AllDayChunks.Clipping(c.Event, c.Start, c.End);
        return new TimelineEventBox(c.Event, c.Start, c.End, c.Row, c.Column, bounds, Engine.EventTimeText(c.Event, c.Start, c.End),
            startClipped, endClipped, AllDayChunks.BackgroundColorOf(Engine, c.Event, c.Resource),
            AllDayChunks.TextColorOf(Engine, c.Event, c.Resource))
        {
            IsGhost = Engine.IsGhost(c.Event),
            Content = Engine.EventContentText(c.Event, c.Start, c.End),
        };
    }

    // --- hit testing

    /// <summary>The row at a Y of the body, null outside the rows.</summary>
    public TimelineRow? RowAt(double y) => Rows.FirstOrDefault(r => y >= r.Bounds.Y && y < r.Bounds.Bottom);

    /// <summary>The day at an X of the grid, null outside the days.</summary>
    public TimelineColumn? ColumnAt(double x) => Columns.FirstOrDefault(c => x >= c.Bounds.X && x < c.Bounds.Right);

    /// <summary>
    /// The day (month views) or the snapped time (Day.svelte dateFromPoint) under a point of the body, with the resource of
    /// its row; with <paramref name="clamp"/> the point is first moved into the grid.
    /// </summary>
    public DateHit? HitAt(double x, double y, bool clamp = false)
    {
        if (Columns.Count == 0 || Rows.Count == 0) return null;
        if (clamp)
        {
            x = Math.Max(0, Math.Min(GridWidth - 0.01, x));
            y = Math.Max(0, Math.Min(BodyHeight - 0.01, y));
        }
        var column = ColumnAt(x);
        var row = RowAt(y);
        if (column == null || row == null) return null;
        if (IsMonthView) return new DateHit(column.Date, true, column.IsDisabled, row.Resource);
        var snap = Engine.Interaction.SnapDuration;
        var ratio = snap.Seconds / _step;
        var steps = Math.Floor((x - column.Bounds.X) / (_slotWidth * ratio));
        return new DateHit(DateMath.AddDuration(column.Start, snap, (int)steps), false, column.IsDisabled, row.Resource);
    }

    /// <summary>The topmost event at a point of the body.</summary>
    public TimelineEventBox? EventAt(double x, double y) =>
        Events.LastOrDefault(b => !b.IsPreview && !b.IsGhost && !b.IsPointer && b.Bounds.Contains(x, y));

    /// <summary>The row whose expander is at a point of the sidebar (Y relative to the body); resource timelines only.</summary>
    public TimelineRow? ExpanderAt(double x, double y) =>
        Rows.FirstOrDefault(r => r.ExpanderBounds is { } b && b.Contains(x, y));
}
