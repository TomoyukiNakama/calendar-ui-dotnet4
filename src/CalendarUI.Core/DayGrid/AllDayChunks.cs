using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

/// <summary>Working state of an all-day chunk while it is laid out (lib/chunks.js EventChunk).</summary>
internal sealed class AllDayChunk
{
    public CalendarEvent Event = null!;
    public DateTime Start, End;
    public int Row, Column, Order;
    public List<DateTime> Dates = null!;
    public double Top, Height;
    public double Bottom => Top + Height;
    public AllDayChunk? Prev;
    public List<AllDayChunk>? Long;
    public bool Hidden;
    public int Span => Dates.Count;
}

/// <summary>Chunks of all-day events in a row of days and their stacking (lib/chunks.js), shared by the day grid and the all-day slot.</summary>
internal static class AllDayChunks
{
    /// <summary>The part of an event in a row of days (createAllDayChunks); null when it does not show there.</summary>
    /// <param name="ev">The event.</param>
    /// <param name="days">The days of the row.</param>
    /// <param name="row">The row index given to the chunk.</param>
    /// <param name="validRange">Days outside it get no chunk.</param>
    /// <param name="resourceId">In resource views, the resource of the row: the event must belong to it.</param>
    /// <param name="columnOffset">Added to the column of the chunk (the first column of the row in the grid).</param>
    public static AllDayChunk? Create(CalendarEvent ev, IReadOnlyList<DateTime> days, int row, ValidRange validRange,
        string? resourceId = null, int columnOffset = 0)
    {
        var chunkDates = new List<DateTime>();
        var column = -1;
        for (var c = 0; c < days.Count; c++)
        {
            var day = days[c];
            if (!validRange.IsOutside(day) && ev.Intersects(day, day.AddDays(1), resourceId))
            {
                if (column < 0) column = c;
                chunkDates.Add(day);
            }
        }
        if (column < 0) return null;
        var lastEnd = chunkDates[chunkDates.Count - 1].AddDays(1);
        return new AllDayChunk
        {
            Event = ev,
            Start = ev.Start > chunkDates[0] ? ev.Start : chunkDates[0],
            End = ev.End < lastEnd ? ev.End : lastEnd,
            Row = row,
            Column = column + columnOffset,
            Dates = chunkDates,
        };
    }

    /// <summary>
    /// Stack the chunks (prepareAllDayChunks + repositionEvent): each goes below the previous one starting in the
    /// same cell, then below the longer chunks placed before it that pass through that cell.
    /// </summary>
    public static void Stack(IReadOnlyList<AllDayChunk> chunks, double initialTop, double gap)
    {
        var prevByCell = new Dictionary<(int, int), AllDayChunk>();
        var longByCell = new Dictionary<(int, int), List<AllDayChunk>>();
        for (var i = 0; i < chunks.Count; i++)
        {
            var chunk = chunks[i];
            chunk.Order = i;
            for (var s = 1; s < chunk.Span; s++)
            {
                var key = (chunk.Row, chunk.Column + s);
                if (!longByCell.TryGetValue(key, out var list)) longByCell[key] = list = new List<AllDayChunk>();
                list.Add(chunk);
            }
            var cellKey = (chunk.Row, chunk.Column);
            longByCell.TryGetValue(cellKey, out var passing);
            chunk.Long = passing;
            prevByCell.TryGetValue(cellKey, out var prev);
            chunk.Prev = prev;
            prevByCell[cellKey] = chunk;
        }
        foreach (var chunk in chunks)
        {
            var top = chunk.Prev != null ? chunk.Prev.Bottom + gap : initialTop;
            if (chunk.Long != null)
            {
                // Only the chunks placed before this one count, in the order of their tops
                foreach (var other in chunk.Long.Where(c => c.Order < chunk.Order).OrderBy(c => c.Top))
                {
                    if (top < other.Bottom && top + chunk.Height > other.Top)
                    {
                        top = other.Bottom + gap;
                    }
                }
            }
            chunk.Top = top;
        }
    }

    /// <summary>Whether a part of an event is cut at its start or end (BaseEvent.svelte classNames).</summary>
    public static (bool Start, bool End) Clipping(CalendarEvent ev, DateTime chunkStart, DateTime chunkEnd)
    {
        if (ev.AllDay)
        {
            return (chunkStart.Date != ev.Start,
                chunkEnd.AddSeconds(-1).Date != ev.End.AddSeconds(-1).Date);
        }
        return (chunkStart != ev.Start, chunkEnd != ev.End);
    }

    /// <summary>
    /// The background color of an event (BaseEvent.svelte): its own, else its resource's (the resource of the row or column,
    /// else its first resource), else eventBackgroundColor, else eventColor; null means the theme.
    /// </summary>
    public static string? BackgroundColorOf(CalendarEngine engine, CalendarEvent ev, CalendarResource? resource = null) =>
        ev.BackgroundColor ?? (resource ?? engine.FirstResourceOf(ev))?.EventBackgroundColor ??
        engine.GetOption(CalendarOptionKeys.EventBackgroundColor) ?? engine.GetOption(CalendarOptionKeys.EventColor);

    public static string? TextColorOf(CalendarEngine engine, CalendarEvent ev, CalendarResource? resource = null) =>
        ev.TextColor ?? (resource ?? engine.FirstResourceOf(ev))?.EventTextColor ?? engine.GetOption(CalendarOptionKeys.EventTextColor);
}
