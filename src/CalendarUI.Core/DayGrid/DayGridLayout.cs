using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

/// <summary>A rectangle in device-independent pixels.</summary>
public readonly record struct LayoutRect(double X, double Y, double Width, double Height)
{
    public double Right => X + Width;
    public double Bottom => Y + Height;

    public bool Contains(double x, double y) => x >= X && x < Right && y >= Y && y < Bottom;
}

/// <summary>
/// Sizes the day grid is laid out with, in DIP. Both UIs derive them from their font with
/// <see cref="FromFont"/>, so that the layouts match.
/// </summary>
public sealed record DayGridMetrics
{
    /// <summary>Height of the weekday header row.</summary>
    public double HeaderHeight { get; init; } = 33;

    /// <summary>Height of the day number area at the top of a cell; events start below it.</summary>
    public double DayHeadHeight { get; init; } = 33;

    /// <summary>Height of one event bar.</summary>
    public double EventHeight { get; init; } = 22;

    /// <summary>Height of the "+N more" link area at the bottom of a cell (including padding).</summary>
    public double DayFootHeight { get; init; } = 24;

    /// <summary>Minimum row height when dayMaxEvents is off (reference: 5em).</summary>
    public double MinRowHeight { get; init; } = 80;

    /// <summary>Space left at the end of event bars and below the last event (reference --ec-event-col-gap: .375rem).</summary>
    public double EventColumnGap { get; init; } = 6;

    /// <summary>
    /// Derive the metrics from the font the UI renders with, following the reference CSS:
    /// headers have .375rem padding, events are .85em with line-height 1.5 and 2px padding,
    /// the day foot is .85em with .18rem padding, and rows are at least 5em high.
    /// </summary>
    /// <param name="fontSize">The base font size in DIP.</param>
    /// <param name="lineHeight">Line height of text in the base font.</param>
    /// <param name="smallLineHeight">Line height of text in the small (0.85) font.</param>
    public static DayGridMetrics FromFont(double fontSize, double lineHeight, double smallLineHeight)
    {
        var padding = Math.Round(fontSize * 0.375);
        return new DayGridMetrics
        {
            HeaderHeight = Math.Ceiling(lineHeight + 2 * padding + 1),
            DayHeadHeight = Math.Ceiling(lineHeight + 2 * padding),
            EventHeight = Math.Ceiling(Math.Max(smallLineHeight, fontSize * 0.85 * 1.5) + 4),
            DayFootHeight = Math.Ceiling(smallLineHeight + 2 * Math.Round(fontSize * 0.18)),
            MinRowHeight = Math.Ceiling(fontSize * 5),
            EventColumnGap = padding,
        };
    }
}

/// <summary>A weekday header cell.</summary>
public sealed record DayGridHeaderCell(LayoutRect Bounds, DateTime Date, string Text, bool IsToday)
{
    /// <summary>In resource views, the resource the cell is the label of (null for a date cell).</summary>
    public CalendarResource? Resource { get; init; }
}

/// <summary>A day cell of the grid. Bounds are relative to the body (below the header).</summary>
public sealed record DayGridCell(
    LayoutRect Bounds,
    DateTime Date,
    int Row,
    int Column,
    string DayText,
    string? WeekNumberText,
    bool IsToday,
    bool IsOtherMonth,
    bool IsDisabled,
    bool IsHighlighted,
    bool IsLastColumn,
    bool IsLastRow)
{
    /// <summary>Number of events hidden by dayMaxEvents.</summary>
    public int HiddenCount { get; internal set; }

    /// <summary>The "+N more" text, null when nothing is hidden.</summary>
    public string? MoreLinkText { get; internal set; }

    /// <summary>Where the "+N more" link is drawn, null when nothing is hidden.</summary>
    public LayoutRect? MoreLinkBounds { get; internal set; }
}

/// <summary>An event bar (or the part of a multi-day event in one row). Bounds are relative to the body.</summary>
public sealed record DayGridEventBox(
    CalendarEvent Event,
    DateTime Start,
    DateTime End,
    int Row,
    int Column,
    int Span,
    LayoutRect Bounds,
    string TimeText,
    bool StartClipped,
    bool EndClipped,
    string? BackgroundColor,
    string? TextColor)
{
    public bool IsBackground => Event.Display == EventDisplay.Background;

    /// <summary>The text of the eventContent option, shown instead of the time and the title.</summary>
    public string? Content { get; init; }

    /// <summary>The text to show as the title: the eventContent text, else the event title.</summary>
    public string Title => Content ?? Event.Title;

    /// <summary>Hidden by dayMaxEvents (shown in the "+N more" popup instead).</summary>
    public bool IsHidden { get; init; }

    /// <summary>The event being dragged or resized, drawn faded at its old place (.ec-ghost).</summary>
    public bool IsGhost { get; init; }

    /// <summary>The preview of a drag or resize, drawn on top (.ec-preview).</summary>
    public bool IsPreview { get; init; }
}

/// <summary>An event listed in the "+N more" popup of a day.</summary>
public sealed record DayGridPopupEvent(
    CalendarEvent Event,
    DateTime Start,
    DateTime End,
    string TimeText,
    bool StartClipped,
    bool EndClipped,
    string? BackgroundColor,
    string? TextColor)
{
    /// <summary>The text of the eventContent option, shown instead of the time and the title.</summary>
    public string? Content { get; init; }

    /// <summary>The text to show as the title: the eventContent text, else the event title.</summary>
    public string Title => Content ?? Event.Title;
}

/// <summary>
/// The complete layout of a day grid view (dayGridMonth/Week/Day): header, cells, event bars and
/// "+N more" links with their bounds and texts. Port of plugins/day-grid (derived.js, View/Day/Event.svelte)
/// and lib/chunks.js. The UI only draws it.
/// </summary>
public sealed class DayGridLayout
{
    private DayGridLayout(CalendarEngine engine)
    {
        Engine = engine;
    }

    public CalendarEngine Engine { get; }
    public DayGridMetrics Metrics { get; private set; } = new();
    public int Columns { get; private set; }
    public int Rows { get; private set; }
    public double Width { get; private set; }

    /// <summary>Height of the body (all rows); larger than the viewport when it has to scroll.</summary>
    public double BodyHeight { get; private set; }

    /// <summary>Rows share the viewport height (dayMaxEvents), the body never scrolls.</summary>
    public bool IsUniform { get; private set; }

    public IReadOnlyList<DayGridHeaderCell> HeaderCells { get; private set; } = Array.Empty<DayGridHeaderCell>();
    public IReadOnlyList<DayGridCell> Cells { get; private set; } = Array.Empty<DayGridCell>();

    /// <summary>Regular event bars in rendering order (later ones on top).</summary>
    public IReadOnlyList<DayGridEventBox> Events { get; private set; } = Array.Empty<DayGridEventBox>();

    /// <summary>All-day background events, drawn behind the regular ones over the whole cell height.</summary>
    public IReadOnlyList<DayGridEventBox> BackgroundEvents { get; private set; } = Array.Empty<DayGridEventBox>();

    /// <summary>The current selection, one rectangle per row (drawn translucent over the cells).</summary>
    public IReadOnlyList<LayoutRect> Selection { get; private set; } = Array.Empty<LayoutRect>();

    /// <summary>The color of the selection; null means the theme's event color.</summary>
    public string? SelectionColor { get; private set; }

    public IReadOnlyList<double> RowTops { get; private set; } = Array.Empty<double>();
    public IReadOnlyList<double> RowHeights { get; private set; } = Array.Empty<double>();

    public double ColumnWidth => Columns == 0 ? 0 : Width / Columns;

    /// <summary>
    /// Lay out the current view of the engine (which must be a day grid view).
    /// </summary>
    /// <param name="engine">The engine.</param>
    /// <param name="width">Width of the grid.</param>
    /// <param name="viewportHeight">Height available to the body (below the header).</param>
    /// <param name="metrics">Sizes derived from the UI font.</param>
    public static DayGridLayout Build(CalendarEngine engine, double width, double viewportHeight, DayGridMetrics metrics)
    {
        if (engine is null) throw new ArgumentNullException(nameof(engine));
        if (metrics is null) throw new ArgumentNullException(nameof(metrics));
        var layout = new DayGridLayout(engine) { Metrics = metrics, Width = Math.Max(0, width) };
        layout.Compute(Math.Max(0, viewportHeight));
        return layout;
    }

    private void Compute(double viewportHeight)
    {
        var e = Engine;
        var culture = e.Culture;
        var dates = e.ViewDates;
        var duration = e.GetOption(CalendarOptionKeys.Duration);
        var hiddenDays = e.GetOption(CalendarOptionKeys.HiddenDays);
        var validRange = e.GetOption(CalendarOptionKeys.ValidRange);
        var highlighted = e.GetOption(CalendarOptionKeys.HighlightedDates);
        var firstDay = e.GetOption(CalendarOptionKeys.FirstDay);
        var weekNumbers = e.GetOption(CalendarOptionKeys.WeekNumbers);
        var weekNumberContent = e.GetOption(CalendarOptionKeys.WeekNumberContent);
        var dayCellFormat = e.GetOption(CalendarOptionKeys.DayCellFormat);
        var dayHeaderFormat = e.GetOption(CalendarOptionKeys.DayHeaderFormat);
        var dayMaxEvents = e.GetOption(CalendarOptionKeys.DayMaxEvents);
        var gap = e.GetOption(CalendarOptionKeys.EventGap);
        var today = e.Today;
        var m = Metrics;

        // derived.js colsCount: whole weeks in month and week views
        Columns = duration.Months != 0 || duration.InWeeks ? 7 - hiddenDays.Count : dates.Count;
        if (Columns <= 0 || dates.Count == 0)
        {
            return;
        }
        Rows = (dates.Count + Columns - 1) / Columns;
        IsUniform = dayMaxEvents;

        // Other month days are only marked in views of months (the reference marks them in every day grid)
        var markOtherMonth = duration.Months != 0;
        var weekNumberDay = firstDay != DayOfWeek.Sunday ? DayOfWeek.Monday : DayOfWeek.Sunday;

        // --- cells (positions are filled in once the row heights are known)
        var grid = new List<DateTime[]>();
        for (var r = 0; r < Rows; r++)
        {
            grid.Add(dates.Skip(r * Columns).Take(Columns).ToArray());
        }

        // --- chunks (derived.js eventChunks, chunks.js createAllDayChunks)
        var chunks = new List<AllDayChunk>();
        var bgChunks = new List<AllDayChunk>();
        foreach (var ev in e.FilteredEvents)
        {
            var background = ev.Display == EventDisplay.Background;
            if (background && !ev.AllDay) continue;
            for (var r = 0; r < Rows; r++)
            {
                var chunk = AllDayChunks.Create(ev, grid[r], r, validRange);
                if (chunk == null) continue;
                chunk.Height = m.EventHeight;
                if (background)
                {
                    bgChunks.Add(chunk);
                }
                else
                {
                    chunks.Add(chunk);
                }
            }
        }

        // --- stacking (chunks.js prepareAllDayChunks + repositionEvent)
        AllDayChunks.Stack(chunks, m.DayHeadHeight, gap);

        // --- row heights
        var minRow = Math.Max(m.MinRowHeight, m.DayHeadHeight + m.DayFootHeight);
        var rowHeights = new double[Rows];
        if (IsUniform)
        {
            var share = Rows > 0 ? viewportHeight / Rows : 0;
            for (var r = 0; r < Rows; r++) rowHeights[r] = Math.Max(share, m.DayHeadHeight + m.DayFootHeight);
        }
        else
        {
            for (var r = 0; r < Rows; r++)
            {
                // Events have a bottom margin of the column gap (events.css)
                var content = chunks.Where(c => c.Row == r).Select(c => c.Bottom + m.EventColumnGap).DefaultIfEmpty(0).Max();
                rowHeights[r] = Math.Max(minRow, content);
            }
            // Desktop deviation: fill the viewport instead of leaving empty space below the rows
            var total = rowHeights.Sum();
            if (total < viewportHeight)
            {
                var extra = (viewportHeight - total) / Rows;
                for (var r = 0; r < Rows; r++) rowHeights[r] += extra;
            }
        }
        var rowTops = new double[Rows];
        for (var r = 1; r < Rows; r++) rowTops[r] = rowTops[r - 1] + rowHeights[r - 1];
        RowTops = rowTops;
        RowHeights = rowHeights;
        BodyHeight = rowHeights.Sum();

        // --- dayMaxEvents: hide the chunks that do not fit above the day foot (Event.svelte hide)
        var hiddenByDate = new Dictionary<DateTime, List<AllDayChunk>>();
        if (dayMaxEvents)
        {
            foreach (var chunk in chunks)
            {
                if (chunk.Bottom > rowHeights[chunk.Row] - m.DayFootHeight)
                {
                    chunk.Hidden = true;
                    foreach (var date in chunk.Dates)
                    {
                        if (!hiddenByDate.TryGetValue(date, out var list)) hiddenByDate[date] = list = new List<AllDayChunk>();
                        list.Add(chunk);
                    }
                }
            }
        }

        // --- geometry
        var colWidth = ColumnWidth;
        var cells = new List<DayGridCell>();
        for (var r = 0; r < Rows; r++)
        {
            for (var c = 0; c < grid[r].Length; c++)
            {
                var date = grid[r][c];
                var bounds = new LayoutRect(c * colWidth, rowTops[r], colWidth, rowHeights[r]);
                string? weekNumber = null;
                if (weekNumbers && date.DayOfWeek == weekNumberDay)
                {
                    var week = DateMath.GetWeekNumber(date, firstDay);
                    weekNumber = weekNumberContent?.Invoke(week, date) ?? "W" + week.ToString("00", culture);
                }
                var cell = new DayGridCell(bounds, date, r, c, dayCellFormat.Format(date, culture), weekNumber,
                    date == today, markOtherMonth && date.Month != e.Date.Month, validRange.IsOutside(date),
                    highlighted.Contains(date), c == Columns - 1, r == Rows - 1);
                if (hiddenByDate.TryGetValue(date, out var hidden))
                {
                    cell.HiddenCount = hidden.Count;
                    cell.MoreLinkText = e.GetOption(CalendarOptionKeys.MoreLinkContent)?.Invoke(hidden.Count)
                                        ?? CalendarTexts.MoreLink(hidden.Count, culture);
                    var pad = Math.Round(m.EventColumnGap / 2);
                    cell.MoreLinkBounds = new LayoutRect(bounds.X + pad, bounds.Bottom - m.DayFootHeight + pad,
                        Math.Max(0, bounds.Width - 2 * pad), Math.Max(0, m.DayFootHeight - 2 * pad));
                }
                cells.Add(cell);
            }
        }
        Cells = cells;

        HeaderCells = grid[0].Select((date, c) => new DayGridHeaderCell(
            new LayoutRect(c * colWidth, 0, colWidth, m.HeaderHeight), date, dayHeaderFormat.Format(date, culture),
            false)).ToArray();

        Events = chunks.Select(c => ToBox(c, new LayoutRect(c.Column * colWidth, rowTops[c.Row] + c.Top,
            Math.Max(0, c.Span * colWidth - m.EventColumnGap), c.Height))).ToArray();
        BackgroundEvents = bgChunks.Select(c => ToBox(c,
            new LayoutRect(c.Column * colWidth, rowTops[c.Row], c.Span * colWidth, rowHeights[c.Row]))).ToArray();

        // --- interaction: the preview on top, at the height of the ghost in its row (Event.svelte forceMargin)
        if (e.InteractionPreview is { } preview)
        {
            var boxes = Events.ToList();
            for (var r = 0; r < Rows; r++)
            {
                var chunk = AllDayChunks.Create(preview, grid[r], r, validRange);
                if (chunk == null) continue;
                var ghost = chunks.FirstOrDefault(c => c.Row == r && e.IsGhost(c.Event) && !c.Hidden);
                chunk.Top = ghost?.Top ?? m.DayHeadHeight;
                chunk.Height = m.EventHeight;
                boxes.Add(ToBox(chunk, new LayoutRect(chunk.Column * colWidth, rowTops[r] + chunk.Top,
                    Math.Max(0, chunk.Span * colWidth - m.EventColumnGap), chunk.Height)) with { IsPreview = true });
            }
            Events = boxes;
        }
        if (e.Selection is { } selection)
        {
            SelectionColor = selection.BackgroundColor;
            var rects = new List<LayoutRect>();
            for (var r = 0; r < Rows; r++)
            {
                var chunk = AllDayChunks.Create(selection, grid[r], r, validRange);
                if (chunk != null) rects.Add(new LayoutRect(chunk.Column * colWidth, rowTops[r], chunk.Span * colWidth, rowHeights[r]));
            }
            Selection = rects;
        }
    }

    /// <summary>
    /// The day under a point of the body; with <paramref name="clamp"/> the point is first moved into the grid
    /// (an interaction keeps tracking the pointer outside it, Action.svelte findDayEl).
    /// </summary>
    public DateHit? HitAt(double x, double y, bool clamp = false)
    {
        if (clamp)
        {
            x = Math.Max(0, Math.Min(Width - 0.01, x));
            y = Math.Max(0, Math.Min(BodyHeight - 0.01, y));
        }
        var cell = CellAt(x, y);
        return cell == null ? null : new DateHit(cell.Date, true, cell.IsDisabled);
    }

    /// <summary>The events of a day for the "+N more" popup, cut to that day, in the order of the grid (Popup.svelte).</summary>
    public IReadOnlyList<DayGridPopupEvent> GetPopupEvents(DayGridCell cell)
    {
        if (cell is null) throw new ArgumentNullException(nameof(cell));
        var dayStart = cell.Date;
        var dayEnd = dayStart.AddDays(1);
        return Events
            .Where(c => c.Row == cell.Row && c.Column <= cell.Column && c.Column + c.Span > cell.Column)
            .OrderBy(c => c.Bounds.Y)
            .Select(c =>
            {
                var start = c.Event.Start > dayStart ? c.Event.Start : dayStart;
                var end = c.Event.End < dayEnd ? c.Event.End : dayEnd;
                var (startClipped, endClipped) = Clipping(c.Event, start, end);
                return new DayGridPopupEvent(c.Event, start, end, Engine.EventTimeText(c.Event, start, end),
                    startClipped, endClipped, c.BackgroundColor, c.TextColor) { Content = Engine.EventContentText(c.Event, start, end) };
            })
            .ToArray();
    }

    /// <summary>The title of the "+N more" popup.</summary>
    public string GetPopupTitle(DayGridCell cell) =>
        Engine.GetOption(CalendarOptionKeys.DayPopoverFormat).Format(cell.Date, Engine.Culture);

    /// <summary>The cell at a point of the body, null outside the cells.</summary>
    public DayGridCell? CellAt(double x, double y) => Cells.FirstOrDefault(c => c.Bounds.Contains(x, y));

    /// <summary>The topmost visible event bar at a point of the body.</summary>
    public DayGridEventBox? EventAt(double x, double y) =>
        Events.LastOrDefault(c => !c.IsHidden && !c.IsPreview && !c.IsGhost && c.Bounds.Contains(x, y));

    /// <summary>Whether a part of an event is cut at its start or end (BaseEvent.svelte classNames).</summary>
    internal static (bool Start, bool End) Clipping(CalendarEvent ev, DateTime chunkStart, DateTime chunkEnd) =>
        AllDayChunks.Clipping(ev, chunkStart, chunkEnd);

    private DayGridEventBox ToBox(AllDayChunk c, LayoutRect bounds)
    {
        var (startClipped, endClipped) = Clipping(c.Event, c.Start, c.End);
        return new DayGridEventBox(c.Event, c.Start, c.End, c.Row, c.Column, c.Span, bounds,
            Engine.EventTimeText(c.Event, c.Start, c.End), startClipped, endClipped,
            BackgroundColorOf(c.Event), TextColorOf(c.Event))
        {
            IsHidden = c.Hidden, IsGhost = Engine.IsGhost(c.Event), Content = Engine.EventContentText(c.Event, c.Start, c.End),
        };
    }

    private string? BackgroundColorOf(CalendarEvent ev) => AllDayChunks.BackgroundColorOf(Engine, ev);

    private string? TextColorOf(CalendarEvent ev) => AllDayChunks.TextColorOf(Engine, ev);
}
