using System;
using System.Collections.Generic;

namespace CalendarUI.Samples;

/// <summary>Demo events around today, shared by both sample apps so they can be compared.</summary>
internal static class DemoData
{
    public static IReadOnlyList<EventInput> Events(DateTime today)
    {
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var list = new List<EventInput>
        {
            AllDay("conf", "Conference", monday.AddDays(1), 3, "#E17055"),
            AllDay("trip", "Business trip", monday.AddDays(4), 4, "#00B894"),
            AllDay("holiday", "Holiday", monday.AddDays(-5), 1, null),
            Timed("standup", "Daily stand-up", today.AddHours(9), 15),
            Timed("review", "Design review", today.AddHours(13).AddMinutes(30), 90, "#6C5CE7"),
            Timed("lunch", "Lunch with Sam", today.AddDays(1).AddHours(12), 60, "#FDCB6E", "#2D3436"),
            Timed("late", "Release (overnight)", today.AddDays(2).AddHours(22), 240, "#D63031"),
            Timed("pair1", "Pairing", today.AddDays(-1).AddHours(10), 120, "#0984E3"),
            Timed("pair2", "Interview", today.AddDays(-1).AddHours(10).AddMinutes(30), 60, "#00B894"),
            Timed("pair3", "Coffee", today.AddDays(-1).AddHours(11), 30, "#E17055"),
            new EventInput
            {
                Id = "focus", Title = "Focus week", Start = monday.AddDays(14), End = monday.AddDays(19),
                AllDay = true, Display = EventDisplay.Background,
            },
        };
        // A busy day to show "+N more"
        var busy = today.AddDays(7);
        for (var i = 0; i < 7; i++)
        {
            list.Add(Timed("busy" + i, "Meeting " + (i + 1), busy.AddHours(9 + i), 45));
        }
        return list;
    }

    private static EventInput AllDay(string id, string title, DateTime start, int days, string? color) => new()
    {
        Id = id, Title = title, Start = start, End = start.AddDays(days), AllDay = true, Color = color,
    };

    private static EventInput Timed(string id, string title, DateTime start, int minutes, string? color = null,
        string? textColor = null) => new()
    {
        Id = id, Title = title, Start = start, End = start.AddMinutes(minutes), Color = color, TextColor = textColor,
    };
}

/// <summary>The interaction settings of the samples and a demonstration selection for screenshots (--select).</summary>
internal static class DemoInteraction
{
    public static void Configure(CalendarUI.CalendarEngine engine)
    {
        engine.SetOption(CalendarUI.CalendarOptionKeys.Editable, true);
        engine.SetOption(CalendarUI.CalendarOptionKeys.Selectable, true);
        engine.SetOption(CalendarUI.CalendarOptionKeys.EventResizableFromStart, true);
    }

    /// <summary>A text line for each interaction notification.</summary>
    public static void Log(CalendarUI.CalendarEngine engine, System.Action<string> write)
    {
        engine.DateClick += (_, e) => write($"dateClick: {e.Date:yyyy-MM-dd HH:mm}{(e.AllDay ? " (all day)" : "")}");
        engine.EventClick += (_, e) => write($"eventClick: {e.Event.Title}");
        engine.EventDrop += (_, e) => write($"eventDrop: {e.Event.Title} → {e.Event.Start:yyyy-MM-dd HH:mm}");
        engine.EventResize += (_, e) => write($"eventResize: {e.Event.Title} → {e.Event.Start:HH:mm}–{e.Event.End:HH:mm}");
        engine.Select += (_, e) => write($"select: {e.Start:yyyy-MM-dd HH:mm} – {e.End:yyyy-MM-dd HH:mm}");
    }

    /// <summary>Select three days of the next week as a mouse drag would.</summary>
    public static void SelectDemo(CalendarUI.CalendarEngine engine)
    {
        var day = System.DateTime.Today.AddDays(7);
        var ia = engine.Interaction;
        ia.PointerDownOnDate(new CalendarUI.DateHit(day, true), new CalendarUI.PointerPoint(0, 0));
        ia.PointerMove(new CalendarUI.PointerPoint(100, 0), new CalendarUI.DateHit(day.AddDays(2), true));
        ia.PointerUp(new CalendarUI.PointerPoint(100, 0), new CalendarUI.DateHit(day.AddDays(2), true));
    }
}
