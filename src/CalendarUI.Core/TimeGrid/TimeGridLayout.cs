using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

/// <summary>Sizes the time grid is laid out with, in DIP (the UIs derive them from their font).</summary>
public sealed record TimeGridMetrics
{
    /// <summary>Height of the weekday header row.</summary>
    public double HeaderHeight { get; init; } = 33;

    /// <summary>Height of an event bar in the all-day row.</summary>
    public double EventHeight { get; init; } = 22;

    /// <summary>Space left at the end of events and below the all-day events (--ec-event-col-gap).</summary>
    public double EventColumnGap { get; init; } = 6;

    /// <summary>Horizontal padding of the sidebar on each side (.75rem).</summary>
    public double SidebarPadding { get; init; } = 12;

    /// <summary>Line height of the slot labels (they are centered on their line).</summary>
    public double LabelHeight { get; init; } = 20;

    /// <summary>The sizes for a UI font: header and events like the day grid, the sidebar padding is .75em and labels are a line high.</summary>
    /// <param name="fontSize">The font size in DIP.</param>
    /// <param name="lineHeight">The height of a line of text in that font.</param>
    /// <param name="smallLineHeight">The height of a line of the smaller (0.85) event font.</param>
    public static TimeGridMetrics FromFont(double fontSize, double lineHeight, double smallLineHeight)
    {
        var day = DayGridMetrics.FromFont(fontSize, lineHeight, smallLineHeight);
        return new TimeGridMetrics
        {
            HeaderHeight = day.HeaderHeight,
            EventHeight = day.EventHeight,
            EventColumnGap = day.EventColumnGap,
            SidebarPadding = Math.Round(fontSize * 0.75),
            LabelHeight = Math.Ceiling(lineHeight),
        };
    }
}

/// <summary>A day column of the time grid. Bounds are relative to the body (X includes the sidebar).</summary>
/// <param name="Bounds">The column over the whole body, in DIP.</param>
/// <param name="Date">The day.</param>
/// <param name="Column">The index of the column.</param>
/// <param name="Start">The first time shown in the column: the day plus slotMinTime.</param>
/// <param name="End">The end of the time shown in the column: the day plus slotMaxTime.</param>
/// <param name="IsToday">The day is today.</param>
/// <param name="IsDisabled">The day is outside validRange.</param>
/// <param name="IsHighlighted">The day is in highlightedDates.</param>
/// <param name="IsLastColumn">The column is the last one.</param>
public sealed record TimeGridColumn(
    LayoutRect Bounds,
    DateTime Date,
    int Column,
    DateTime Start,
    DateTime End,
    bool IsToday,
    bool IsDisabled,
    bool IsHighlighted,
    bool IsLastColumn)
{
    /// <summary>In resource views, the resource of the column.</summary>
    public CalendarResource? Resource { get; init; }

    /// <summary>The column ends a group (a resource, or a date with datesAboveResources): a stronger line follows.</summary>
    public bool EndsGroup { get; init; }
}

/// <summary>A horizontal line of the body: solid at a label, dotted between the slots of a label group.</summary>
/// <param name="Y">Y of the line, relative to the body, in DIP.</param>
/// <param name="IsMajor">The line is at a slot label (solid); otherwise it is between labels (dotted).</param>
public readonly record struct TimeGridSlotLine(double Y, bool IsMajor);

/// <summary>A time label of the sidebar, centered vertically on <see cref="Y"/>.</summary>
/// <param name="Y">Y of the slot line the label belongs to, relative to the body, in DIP.</param>
/// <param name="Time">The time of the slot, on today's date.</param>
/// <param name="Text">The time formatted with slotLabelFormat.</param>
public sealed record TimeGridSlotLabel(double Y, DateTime Time, string Text);

/// <summary>A timed event (or its part in one day). Bounds are relative to the body.</summary>
/// <param name="Event">The event.</param>
/// <param name="Start">The start of the part shown in the column.</param>
/// <param name="End">The end of the part shown in the column.</param>
/// <param name="Column">The index of the column.</param>
/// <param name="Bounds">The event box, in DIP.</param>
/// <param name="TimeText">The time shown with the title; empty when eventContent gives the text.</param>
/// <param name="StartClipped">The event starts before the part.</param>
/// <param name="EndClipped">The event ends after the part.</param>
/// <param name="BackgroundColor">The background color: the event's, its resource's, eventBackgroundColor or eventColor; null for the theme.</param>
/// <param name="TextColor">The text color: the event's, its resource's or eventTextColor; null for the theme.</param>
/// <param name="GroupColumn">The index of the event's column in its group of overlapping events (0 = leftmost).</param>
/// <param name="GroupColumns">The number of columns of that group; 1 when the event overlaps no other.</param>
public sealed record TimeGridEventBox(
    CalendarEvent Event,
    DateTime Start,
    DateTime End,
    int Column,
    LayoutRect Bounds,
    string TimeText,
    bool StartClipped,
    bool EndClipped,
    string? BackgroundColor,
    string? TextColor,
    int GroupColumn,
    int GroupColumns)
{
    /// <summary>A background event (display background), drawn behind the events over the whole column width.</summary>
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
/// The layout of a time grid view (timeGridWeek/Day): header, all-day row, sidebar labels, slot lines, day columns,
/// timed events in overlap groups and the now indicator. Port of plugins/time-grid (derived.js, lib.js, Event.svelte)
/// and lib/slots.js. The header and the all-day row are fixed; the body below them scrolls.
/// </summary>
public sealed class TimeGridLayout
{
    private TimeGridLayout(CalendarEngine engine, TimeGridMetrics metrics)
    {
        Engine = engine;
        Metrics = metrics;
    }

    /// <summary>The engine laid out.</summary>
    public CalendarEngine Engine { get; }
    /// <summary>The sizes the layout was made with.</summary>
    public TimeGridMetrics Metrics { get; }
    /// <summary>The width of the view, sidebar included, in DIP.</summary>
    public double Width { get; private set; }
    /// <summary>The width of the sidebar with the time labels, in DIP: the widest label plus padding, at most half of <see cref="Width"/>.</summary>
    public double SidebarWidth { get; private set; }
    /// <summary>The number of day columns: the days, in resource views multiplied by the shown resources.</summary>
    public int Columns { get; private set; }
    /// <summary>The width of a day column, in DIP: what the sidebar leaves, shared equally; 0 without columns.</summary>
    public double ColumnWidth => Columns == 0 ? 0 : (Width - SidebarWidth) / Columns;

    // --- header (fixed): weekday row then the all-day row

    /// <summary>
    /// Header cells; bounds relative to the top of the view. In resource views there are two rows when a group has
    /// several columns: resources above dates (or dates above resources with datesAboveResources).
    /// </summary>
    public IReadOnlyList<DayGridHeaderCell> HeaderCells { get; private set; } = Array.Empty<DayGridHeaderCell>();

    /// <summary>Height of the header rows (one or two rows of <see cref="TimeGridMetrics.HeaderHeight"/>).</summary>
    public double HeaderHeight { get; private set; }

    /// <summary>The view shows resources (resourceTimeGridWeek/Day).</summary>
    public bool HasResources { get; private set; }

    /// <summary>Whether the all-day row is shown.</summary>
    public bool HasAllDay { get; private set; }

    /// <summary>The label of the all-day row.</summary>
    public string AllDayText { get; private set; } = "";

    /// <summary>The all-day row; relative to the top of the view (below the header row).</summary>
    public LayoutRect AllDayBounds { get; private set; }

    /// <summary>All-day events; bounds relative to the top of the view.</summary>
    public IReadOnlyList<DayGridEventBox> AllDayEvents { get; private set; } = Array.Empty<DayGridEventBox>();

    /// <summary>All-day background events over the all-day row; bounds relative to the top of the view.</summary>
    public IReadOnlyList<DayGridEventBox> AllDayBackgroundEvents { get; private set; } = Array.Empty<DayGridEventBox>();

    /// <summary>Height of the fixed part (header row + all-day row).</summary>
    public double FixedHeight { get; private set; }

    // --- body (scrolls)

    /// <summary>The height of the scrolling body, in DIP: the slots between slotMinTime and slotMaxTime times slotHeight.</summary>
    public double BodyHeight { get; private set; }
    /// <summary>The day columns, left to right (per resource and day in resource views).</summary>
    public IReadOnlyList<TimeGridColumn> DayColumns { get; private set; } = Array.Empty<TimeGridColumn>();
    /// <summary>The horizontal lines between the slots, top to bottom; there is none at the top of the body.</summary>
    public IReadOnlyList<TimeGridSlotLine> SlotLines { get; private set; } = Array.Empty<TimeGridSlotLine>();
    /// <summary>The time labels of the sidebar (options slotLabelFormat, slotLabelInterval); the first slot has none.</summary>
    public IReadOnlyList<TimeGridSlotLabel> SlotLabels { get; private set; } = Array.Empty<TimeGridSlotLabel>();

    /// <summary>Timed events in rendering order (later ones on top).</summary>
    public IReadOnlyList<TimeGridEventBox> Events { get; private set; } = Array.Empty<TimeGridEventBox>();

    /// <summary>Background events (timed and all-day) over the whole time range of their columns.</summary>
    public IReadOnlyList<TimeGridEventBox> BackgroundEvents { get; private set; } = Array.Empty<TimeGridEventBox>();

    /// <summary>The current timed selection in the body, one rectangle per day.</summary>
    public IReadOnlyList<LayoutRect> Selection { get; private set; } = Array.Empty<LayoutRect>();

    /// <summary>The current all-day selection in the all-day row (relative to the top of the view).</summary>
    public IReadOnlyList<LayoutRect> AllDaySelection { get; private set; } = Array.Empty<LayoutRect>();

    /// <summary>The color of the selection (option selectBackgroundColor); null means the theme's event color.</summary>
    public string? SelectionColor { get; private set; }

    /// <summary>The now indicator line (Y and column bounds), null when hidden or not today. The first of <see cref="NowIndicators"/>.</summary>
    public LayoutRect? NowIndicator => NowIndicators.Count > 0 ? NowIndicators[0] : null;

    /// <summary>
    /// The now indicator lines: one over today's column, or in resource views one over each run of adjacent
    /// today's columns (NowIndicator.svelte with span).
    /// </summary>
    public IReadOnlyList<LayoutRect> NowIndicators { get; private set; } = Array.Empty<LayoutRect>();

    /// <summary>The scroll offset showing scrollTime (View.svelte scrollToTime), clamped to zero.</summary>
    public double InitialScrollY { get; private set; }

    /// <summary>The start of the time shown in a day: slotMinTime after flexibleSlotTimeLimits.</summary>
    public CalendarDuration SlotMin { get; private set; }
    /// <summary>The end of the time shown in a day: slotMaxTime after flexibleSlotTimeLimits.</summary>
    public CalendarDuration SlotMax { get; private set; }

    /// <summary>
    /// Lay out the current view of the engine (which must be a time grid view).
    /// </summary>
    /// <param name="engine">The engine.</param>
    /// <param name="width">Width of the view.</param>
    /// <param name="metrics">Sizes derived from the UI font.</param>
    /// <param name="measureText">Width of a text in the UI font, used to size the sidebar.</param>
    public static TimeGridLayout Build(CalendarEngine engine, double width, TimeGridMetrics metrics, Func<string, double> measureText)
    {
        if (engine is null) throw new ArgumentNullException(nameof(engine));
        if (metrics is null) throw new ArgumentNullException(nameof(metrics));
        if (measureText is null) throw new ArgumentNullException(nameof(measureText));
        var layout = new TimeGridLayout(engine, metrics) { Width = Math.Max(0, width) };
        layout.Compute(measureText);
        return layout;
    }

    private void Compute(Func<string, double> measureText)
    {
        var e = Engine;
        var m = Metrics;
        var culture = e.Culture;
        var dates = e.ViewDates;
        var validRange = e.GetOption(CalendarOptionKeys.ValidRange);
        var highlighted = e.GetOption(CalendarOptionKeys.HighlightedDates);
        var slotDuration = e.GetOption(CalendarOptionKeys.SlotDuration);
        if (slotDuration.Seconds <= 0) slotDuration = CalendarDuration.FromSeconds(1800);   // a duration in days only (timeline months)
        var slotHeight = e.GetOption(CalendarOptionKeys.SlotHeight);
        var labelFormat = e.GetOption(CalendarOptionKeys.SlotLabelFormat);
        var overlap = e.GetOption(CalendarOptionKeys.SlotEventOverlap);
        var gap = e.GetOption(CalendarOptionKeys.EventGap);
        var step = (double)slotDuration.Seconds;
        var today = e.Today;

        // --- the grid: a column per date, or per date and resource (resource-time-grid/derived.js grid)
        HasResources = e.ViewDefinition.HasResources;
        var datesAbove = HasResources && e.GetOption(CalendarOptionKeys.DatesAboveResources);
        var cells = new List<(DateTime Date, CalendarResource? Resource)>();
        var groupSize = dates.Count;
        if (!HasResources)
        {
            cells.AddRange(dates.Select(d => (d, (CalendarResource?)null)));
        }
        else
        {
            var resources = e.ViewResources;
            groupSize = datesAbove ? resources.Count : dates.Count;
            if (datesAbove)
            {
                foreach (var date in dates) cells.AddRange(resources.Select(r => (date, (CalendarResource?)r)));
            }
            else
            {
                foreach (var resource in resources) cells.AddRange(dates.Select(d => (d, (CalendarResource?)resource)));
            }
        }
        Columns = cells.Count;
        if (Columns == 0 || groupSize == 0) return;

        // --- slots (lib/slots.js createSlotTimeLimits, createSlots; derived.js slotLabelPeriodicity)
        var (min, max) = SlotTimeLimits(e, dates);
        SlotMin = min;
        SlotMax = max;
        var interval = e.GetOption(CalendarOptionKeys.SlotLabelInterval);
        var periodicity = interval is null
            ? step < 3600 ? 2 : 1
            : Math.Max(1, (int)Math.Ceiling(interval.Value.Seconds / step));
        var slotCount = (int)Math.Ceiling((max.Seconds - min.Seconds) / step);
        if (slotCount < 0) slotCount = 0;
        BodyHeight = slotCount * slotHeight;

        var labels = new List<TimeGridSlotLabel>();
        var lines = new List<TimeGridSlotLine>();
        var labelDay = today;
        for (var i = 0; i < slotCount; i++)
        {
            var y = i * slotHeight;
            var major = i % periodicity == 0;
            if (i > 0) lines.Add(new TimeGridSlotLine(y, major));
            if (major)
            {
                var time = labelDay.AddSeconds(min.Seconds + i * step);
                labels.Add(new TimeGridSlotLabel(y, time, labelFormat.Format(time, culture)));
            }
        }
        SlotLines = lines;
        // The first label is hidden (View.svelte: theme.hidden on the first slot)
        SlotLabels = labels.Skip(1).ToArray();

        // --- sidebar width (sidebar.css: padding-inline .75rem, a border at the end)
        AllDayText = e.GetOption(CalendarOptionKeys.AllDayContent) ?? CalendarTexts.Get("allDay", culture);
        HasAllDay = e.GetOption(CalendarOptionKeys.AllDaySlot);
        var widest = labels.Select(l => measureText(l.Text)).DefaultIfEmpty(0).Max();
        if (HasAllDay) widest = Math.Max(widest, measureText(AllDayText));
        SidebarWidth = Math.Min(Width / 2, Math.Ceiling(widest + 2 * m.SidebarPadding + 1));
        var colWidth = ColumnWidth;
        double X(int column) => SidebarWidth + column * colWidth;

        // --- columns (derived.js grid, chunks.js createDay)
        var columns = new List<TimeGridColumn>();
        for (var c = 0; c < cells.Count; c++)
        {
            var (date, resource) = cells[c];
            columns.Add(new TimeGridColumn(new LayoutRect(X(c), 0, colWidth, BodyHeight), date, c,
                DateMath.AddDuration(date, min), DateMath.AddDuration(date, max), date == today,
                validRange.IsOutside(date), highlighted.Contains(date), c == cells.Count - 1)
            {
                Resource = resource,
                EndsGroup = HasResources && groupSize > 1 && (c + 1) % groupSize == 0 && c < cells.Count - 1,
            });
        }
        DayColumns = columns;

        // --- header (resource-time-grid/View.svelte: a row of groups, then a row of columns when groups have several)
        var dayHeaderFormat = e.GetOption(CalendarOptionKeys.DayHeaderFormat);
        var header = new List<DayGridHeaderCell>();
        if (!HasResources)
        {
            header.AddRange(dates.Select((date, c) => new DayGridHeaderCell(
                new LayoutRect(X(c), 0, colWidth, m.HeaderHeight), date, dayHeaderFormat.Format(date, culture), false)));
            HeaderHeight = m.HeaderHeight;
        }
        else
        {
            var twoRows = groupSize > 1;
            HeaderHeight = twoRows ? 2 * m.HeaderHeight : m.HeaderHeight;
            for (var g = 0; g * groupSize < columns.Count; g++)
            {
                var first = columns[g * groupSize];
                var text = datesAbove
                    ? dayHeaderFormat.Format(first.Date, culture)
                    : e.ResourceLabelText(first.Resource!);
                header.Add(new DayGridHeaderCell(new LayoutRect(X(g * groupSize), 0, groupSize * colWidth, m.HeaderHeight),
                    first.Date, text, false) { Resource = datesAbove ? null : first.Resource });
                if (!twoRows) continue;
                for (var i = 0; i < groupSize; i++)
                {
                    var column = columns[g * groupSize + i];
                    var cellText = datesAbove
                        ? e.ResourceLabelText(column.Resource!, column.Date)
                        : dayHeaderFormat.Format(column.Date, culture);
                    header.Add(new DayGridHeaderCell(new LayoutRect(column.Bounds.X, m.HeaderHeight, colWidth, m.HeaderHeight),
                        column.Date, cellText, false) { Resource = datesAbove ? column.Resource : null });
                }
            }
        }
        HeaderCells = header;

        // All-day chunks of an event, per group of the grid (time-grid/derived.js: createAllDayChunks for each row of days)
        IEnumerable<AllDayChunk> AllDayChunksOf(CalendarEvent ev)
        {
            if (!HasResources)
            {
                if (AllDayChunks.Create(ev, dates, 0, validRange) is { } chunk) yield return chunk;
            }
            else if (!datesAbove)
            {
                for (var start = 0; start < columns.Count; start += groupSize)
                {
                    if (AllDayChunks.Create(ev, dates, 0, validRange, columns[start].Resource!.Id, start) is { } chunk) yield return chunk;
                }
            }
            else
            {
                foreach (var column in columns)
                {
                    if (AllDayChunks.Create(ev, new[] { column.Date }, 0, validRange, column.Resource!.Id, column.Column) is { } chunk)
                    {
                        yield return chunk;
                    }
                }
            }
        }

        // --- chunks (derived.js eventChunks)
        var timed = new List<TimedChunk>();
        var background = new List<TimedChunk>();
        var allDay = new List<AllDayChunk>();
        var allDayBackground = new List<AllDayChunk>();
        foreach (var ev in e.FilteredEvents)
        {
            var isBackground = ev.Display == EventDisplay.Background;
            if (isBackground || !ev.AllDay)
            {
                foreach (var column in columns)
                {
                    if (column.IsDisabled || !ev.Intersects(column.Start, column.End, column.Resource?.Id)) continue;
                    var chunk = new TimedChunk
                    {
                        Event = ev,
                        Column = column.Column,
                        Start = ev.Start > column.Start ? ev.Start : column.Start,
                        End = ev.End < column.End ? ev.End : column.End,
                    };
                    chunk.Top = (chunk.Start - column.Start).TotalSeconds;
                    chunk.Height = (chunk.End - chunk.Start).TotalSeconds;
                    chunk.MaxHeight = (column.End - chunk.Start).TotalSeconds;
                    (isBackground ? background : timed).Add(chunk);
                }
            }
            if (ev.AllDay && HasAllDay)
            {
                foreach (var chunk in AllDayChunksOf(ev))
                {
                    chunk.Height = m.EventHeight;
                    (isBackground ? allDayBackground : allDay).Add(chunk);
                }
            }
        }
        GroupChunks(timed);

        // --- all-day row (AllDayEvent.svelte: repositionEvent with an initial top of 1)
        AllDayChunks.Stack(allDay, 1, gap);
        var allDayHeight = 0.0;
        if (HasAllDay)
        {
            var content = allDay.Select(c => c.Bottom + m.EventColumnGap).DefaultIfEmpty(0).Max();
            // index.css: .ec-all-day { min-block-size: var(--ec-slot-height) }; the bottom border of the row adds 1
            allDayHeight = Math.Ceiling(Math.Max(slotHeight, Math.Max(content, m.LabelHeight + 2 * Math.Round(m.EventColumnGap)))) + 1;
        }
        AllDayBounds = new LayoutRect(0, HeaderHeight, Width, allDayHeight);
        FixedHeight = HeaderHeight + allDayHeight;
        AllDayEvents = allDay.Select(c => ToBox(c, new LayoutRect(X(c.Column), AllDayBounds.Y + c.Top,
            Math.Max(0, c.Span * colWidth - m.EventColumnGap), c.Height))).ToArray();
        AllDayBackgroundEvents = allDayBackground.Select(c => ToBox(c, new LayoutRect(X(c.Column), AllDayBounds.Y,
            c.Span * colWidth, Math.Max(0, allDayHeight - 1)))).ToArray();

        // --- timed events (Event.svelte styles)
        double Px(double seconds) => seconds / step * slotHeight;
        var maxWidth = Math.Max(0, colWidth - m.EventColumnGap);
        Events = timed
            .Select((c, i) => (Chunk: c, Index: i))
            .OrderBy(t => t.Chunk.GroupColumn).ThenBy(t => t.Index)  // z-index: groupColumn + 1
            .Select(t =>
            {
                var c = t.Chunk;
                var height = Px(c.Height);
                if (height <= 0) height = slotHeight;
                height = Math.Min(height, Px(c.MaxHeight));
                var n = c.Group!.Columns.Count;
                var share = maxWidth / n;
                var width = share * (overlap ? 0.5 * (1 + n - c.GroupColumn) : 1);
                var bounds = new LayoutRect(X(c.Column) + share * c.GroupColumn, Px(c.Top), width, height);
                return ToBox(c, bounds, n);
            })
            .ToArray();
        BackgroundEvents = background
            .Select(c =>
            {
                var height = Px(c.Height);
                if (height <= 0) height = slotHeight;
                height = Math.Min(height, Px(c.MaxHeight));
                return ToBox(c, new LayoutRect(X(c.Column), Px(c.Top), colWidth, height), 1);
            })
            .ToArray();

        // --- interaction: preview and pointer events (not grouped, full width, on top), selection
        var extraTimed = new List<TimeGridEventBox>();
        var extraAllDay = new List<DayGridEventBox>();
        foreach (var ev in new[] { e.PointerEvent, e.InteractionPreview })
        {
            if (ev == null) continue;
            if (ev.AllDay)
            {
                if (!HasAllDay) continue;
                var ghost = allDay.FirstOrDefault(c => e.IsGhost(c.Event));
                foreach (var chunk in AllDayChunksOf(ev))
                {
                    chunk.Top = ghost?.Top ?? 1;
                    chunk.Height = m.EventHeight;
                    extraAllDay.Add(ToBox(chunk, new LayoutRect(X(chunk.Column), AllDayBounds.Y + chunk.Top,
                        Math.Max(0, chunk.Span * colWidth - m.EventColumnGap), chunk.Height)) with { IsPreview = ev.Display == EventDisplay.Preview });
                }
                continue;
            }
            foreach (var column in columns)
            {
                if (column.Resource != null && !ev.ResourceIds.Contains(column.Resource.Id)) continue;
                if (column.IsDisabled || !ev.Intersects(column.Start, column.End) && !(ev.Start == ev.End && ev.Start >= column.Start && ev.Start < column.End)) continue;
                var start = ev.Start > column.Start ? ev.Start : column.Start;
                var end = ev.End < column.End ? ev.End : column.End;
                var height = Px((end - start).TotalSeconds);
                if (height <= 0) height = slotHeight;
                height = Math.Min(height, Px((column.End - start).TotalSeconds));
                var c = new TimedChunk { Event = ev, Column = column.Column, Start = start, End = end };
                extraTimed.Add(ToBox(c, new LayoutRect(X(column.Column), Px((start - column.Start).TotalSeconds), maxWidth, height), 1)
                    with { IsPreview = ev.Display == EventDisplay.Preview });
            }
        }
        if (extraTimed.Count > 0) Events = Events.Concat(extraTimed).ToArray();
        if (extraAllDay.Count > 0) AllDayEvents = AllDayEvents.Concat(extraAllDay).ToArray();
        if (e.Selection is { } selection)
        {
            SelectionColor = selection.BackgroundColor;
            if (selection.AllDay)
            {
                if (HasAllDay)
                {
                    AllDaySelection = AllDayChunksOf(selection)
                        .Select(chunk => new LayoutRect(X(chunk.Column), AllDayBounds.Y, chunk.Span * colWidth, Math.Max(0, allDayHeight - 1)))
                        .ToArray();
                }
            }
            else
            {
                Selection = columns
                    .Where(c => !c.IsDisabled && selection.Intersects(c.Start, c.End, c.Resource?.Id))
                    .Select(c =>
                    {
                        var start = selection.Start > c.Start ? selection.Start : c.Start;
                        var end = selection.End < c.End ? selection.End : c.End;
                        return new LayoutRect(X(c.Column), Px((start - c.Start).TotalSeconds), colWidth, Px((end - start).TotalSeconds));
                    })
                    .ToArray();
            }
        }

        // --- now indicator (NowIndicator.svelte: today's column only)
        if (e.GetOption(CalendarOptionKeys.NowIndicator))
        {
            var now = e.Now;
            var nowLines = new List<LayoutRect>();
            foreach (var column in columns)
            {
                if (column.Date != today || now < column.Start || now > column.End) continue;
                var y = Px((now - column.Start).TotalSeconds);
                var last = nowLines.Count - 1;
                if (last >= 0 && Math.Abs(nowLines[last].Right - column.Bounds.X) < 0.01)
                {
                    nowLines[last] = new LayoutRect(nowLines[last].X, y, nowLines[last].Width + colWidth, 0);  // adjacent: one line
                }
                else
                {
                    nowLines.Add(new LayoutRect(column.Bounds.X, y, colWidth, 0));
                }
            }
            NowIndicators = nowLines;
        }

        // --- scrollTime (View.svelte scrollToTime)
        var scrollTime = e.GetOption(CalendarOptionKeys.ScrollTime);
        InitialScrollY = Math.Max(0, ((scrollTime.Seconds - min.Seconds) / step - 0.5) * slotHeight);
    }

    /// <summary>lib/slots.js createSlotTimeLimits.</summary>
    internal static (CalendarDuration Min, CalendarDuration Max) SlotTimeLimits(CalendarEngine e, IReadOnlyList<DateTime> dates)
    {
        const long day = 86400;
        long min = e.GetOption(CalendarOptionKeys.SlotMinTime).Seconds;
        long max = e.GetOption(CalendarOptionKeys.SlotMaxTime).Seconds;
        if (e.GetOption(CalendarOptionKeys.FlexibleSlotTimeLimits))
        {
            // If slotMaxTime goes past midnight, then extend it back by a maximum of 24 hours
            var minMin = Math.Min(min, Math.Max(0, max - day));
            var maxMax = Math.Max(max, minMin + day);
            foreach (var date in dates)
            {
                var start = date.AddSeconds(min);
                var end = date.AddSeconds(max);
                var minStart = date.AddSeconds(minMin);
                var maxEnd = date.AddSeconds(maxMax);
                foreach (var ev in e.FilteredEvents)
                {
                    if (ev.AllDay || ev.Display == EventDisplay.Background || ev.Start >= maxEnd || ev.End <= minStart) continue;
                    if (ev.Start < start)
                    {
                        var seconds = Math.Max((long)(ev.Start - date).TotalSeconds, minMin);
                        if (seconds < min) min = seconds;
                    }
                    if (ev.End > end)
                    {
                        var seconds = Math.Min((long)(ev.End - date).TotalSeconds, maxMax);
                        if (seconds > max) max = seconds;
                    }
                    if (min == minMin && max == maxMax) goto done;
                }
            }
        }
        done:
        return (CalendarDuration.FromSeconds(min), CalendarDuration.FromSeconds(max));
    }

    /// <summary>
    /// time-grid/lib.js groupChunks: per column, a chunk starting before the end of the current group joins it
    /// in the first sub-column whose last chunk has ended, else in a new sub-column.
    /// </summary>
    private static void GroupChunks(IEnumerable<TimedChunk> chunks)
    {
        var groups = new Dictionary<int, Group>();
        foreach (var chunk in chunks)
        {
            groups.TryGetValue(chunk.Column, out var group);
            var column = 0;
            if (group != null && chunk.Start < group.End)
            {
                for (; column < group.Columns.Count; column++)
                {
                    var last = group.Columns[column];
                    if (last[last.Count - 1].End <= chunk.Start) break;
                }
                if (chunk.End > group.End) group.End = chunk.End;
            }
            else
            {
                group = new Group { End = chunk.End };
            }
            if (group.Columns.Count < column + 1) group.Columns.Add(new List<TimedChunk>());
            group.Columns[column].Add(chunk);
            groups[chunk.Column] = group;
            chunk.Group = group;
            chunk.GroupColumn = column;
        }
    }

    private sealed class Group
    {
        public readonly List<List<TimedChunk>> Columns = new();
        public DateTime End;
    }

    private sealed class TimedChunk
    {
        public CalendarEvent Event = null!;
        public int Column, GroupColumn;
        public DateTime Start, End;
        public double Top, Height, MaxHeight;  // seconds
        public Group? Group;
    }

    private CalendarResource? ResourceOf(int column) => column >= 0 && column < DayColumns.Count ? DayColumns[column].Resource : null;

    private TimeGridEventBox ToBox(TimedChunk c, LayoutRect bounds, int groupColumns)
    {
        var (startClipped, endClipped) = AllDayChunks.Clipping(c.Event, c.Start, c.End);
        var resource = ResourceOf(c.Column);
        return new TimeGridEventBox(c.Event, c.Start, c.End, c.Column, bounds, Engine.EventTimeText(c.Event, c.Start, c.End),
            startClipped, endClipped, AllDayChunks.BackgroundColorOf(Engine, c.Event, resource), AllDayChunks.TextColorOf(Engine, c.Event, resource),
            c.GroupColumn, groupColumns) { IsGhost = Engine.IsGhost(c.Event), Content = Engine.EventContentText(c.Event, c.Start, c.End) };
    }

    private DayGridEventBox ToBox(AllDayChunk c, LayoutRect bounds)
    {
        var (startClipped, endClipped) = AllDayChunks.Clipping(c.Event, c.Start, c.End);
        var resource = ResourceOf(c.Column);
        return new DayGridEventBox(c.Event, c.Start, c.End, 0, c.Column, c.Span, bounds,
            Engine.EventTimeText(c.Event, c.Start, c.End), startClipped, endClipped,
            AllDayChunks.BackgroundColorOf(Engine, c.Event, resource), AllDayChunks.TextColorOf(Engine, c.Event, resource))
        {
            IsGhost = Engine.IsGhost(c.Event), Content = Engine.EventContentText(c.Event, c.Start, c.End),
        };
    }

    // --- hit testing (used by the interactions in P5)

    /// <summary>The day column at a point of the body, null over the sidebar.</summary>
    public TimeGridColumn? ColumnAt(double x) => DayColumns.FirstOrDefault(c => x >= c.Bounds.X && x < c.Bounds.Right);

    /// <summary>
    /// The snapped time under a point of the body (Day.svelte dateFromPoint with snapDuration ?? slotDuration);
    /// with <paramref name="clamp"/> the point is first moved into the columns.
    /// </summary>
    public DateHit? HitAt(double x, double y, bool clamp = false)
    {
        if (DayColumns.Count == 0) return null;
        if (clamp)
        {
            x = Math.Max(SidebarWidth, Math.Min(Width - 0.01, x));
            y = Math.Max(0, Math.Min(BodyHeight - 0.01, y));
        }
        var column = ColumnAt(x);
        if (column == null || y < 0 || y >= BodyHeight) return null;
        var slotHeight = Engine.GetOption(CalendarOptionKeys.SlotHeight);
        var slot = Math.Max(1, Engine.GetOption(CalendarOptionKeys.SlotDuration).Seconds);
        var snap = Engine.Interaction.SnapDuration;
        var ratio = (double)snap.Seconds / slot;
        var steps = Math.Floor(y / (slotHeight * ratio));
        return new DateHit(DateMath.AddDuration(column.Start, snap, (int)steps), false, column.IsDisabled, column.Resource);
    }

    /// <summary>The day under a point of the all-day row (only its X matters).</summary>
    public DateHit? AllDayHitAt(double x, bool clamp = false)
    {
        if (!HasAllDay || DayColumns.Count == 0) return null;
        if (clamp) x = Math.Max(SidebarWidth, Math.Min(Width - 0.01, x));
        var column = ColumnAt(x);
        return column == null ? null : new DateHit(column.Date, true, column.IsDisabled, column.Resource);
    }

    /// <summary>The time of the slot at a point of the body.</summary>
    public DateTime? TimeAt(double x, double y) => HitAt(x, y)?.Date;

    /// <summary>The topmost timed event at a point of the body.</summary>
    public TimeGridEventBox? EventAt(double x, double y) =>
        Events.LastOrDefault(b => !b.IsPreview && !b.IsGhost && !b.IsPointer && b.Bounds.Contains(x, y));

    /// <summary>The topmost all-day event at a point of the fixed part.</summary>
    public DayGridEventBox? AllDayEventAt(double x, double y) =>
        AllDayEvents.LastOrDefault(b => !b.IsPreview && !b.IsGhost && b.Bounds.Contains(x, y));
}
