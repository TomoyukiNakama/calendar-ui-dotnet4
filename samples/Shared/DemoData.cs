using System;
using System.Collections.Generic;

namespace CalendarUI.Samples;

/// <summary>Demo events around today, shared by both sample apps so they can be compared.</summary>
internal static class DemoData
{
    /// <summary>Meeting rooms for the resource views (two of them in a building); events name them in ResourceIds.</summary>
    public static IReadOnlyList<ResourceInput> Resources() => new[]
    {
        new ResourceInput
        {
            Id = "main", Title = "Main building", EventBackgroundColor = "#636E72",
            Children = new[]
            {
                new ResourceInput { Id = "a", Title = "Room A", EventBackgroundColor = "#0984E3" },
                new ResourceInput { Id = "b", Title = "Room B", EventBackgroundColor = "#00B894" },
            },
        },
        new ResourceInput { Id = "c", Title = "Room C", EventBackgroundColor = "#E17055" },
    };

    public static IReadOnlyList<EventInput> Events(DateTime today)
    {
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var list = new List<EventInput>
        {
            In(AllDay("conf", "Conference", monday.AddDays(1), 3, "#E17055"), "a"),
            In(AllDay("trip", "Business trip", monday.AddDays(4), 4, "#00B894"), "c"),
            AllDay("holiday", "Holiday", monday.AddDays(-5), 1, null),
            In(Timed("standup", "Daily stand-up", today.AddHours(9), 15), "a", "b"),
            In(Timed("review", "Design review", today.AddHours(13).AddMinutes(30), 90, "#6C5CE7"), "b"),
            In(Timed("lunch", "Lunch with Sam", today.AddDays(1).AddHours(12), 60, "#FDCB6E", "#2D3436"), "c"),
            In(Timed("late", "Release (overnight)", today.AddDays(2).AddHours(22), 240, "#D63031"), "a"),
            In(Timed("pair1", "Pairing", today.AddDays(-1).AddHours(10), 120, "#0984E3"), "a"),
            In(Timed("pair2", "Interview", today.AddDays(-1).AddHours(10).AddMinutes(30), 60, "#00B894"), "b"),
            In(Timed("pair3", "Coffee", today.AddDays(-1).AddHours(11), 30, "#E17055"), "c"),
            // Without a color of their own: they take the color of their room
            In(Timed("workshop", "Workshop", today.AddHours(10), 150), "c"),
            In(Timed("call", "Customer call", today.AddHours(15), 60), "a"),
            In(Timed("planning", "Sprint planning", today.AddDays(1).AddHours(9).AddMinutes(30), 90), "b"),
            In(Timed("drill", "Fire drill", today.AddHours(11), 30), "main"),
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
            list.Add(In(Timed("busy" + i, "Meeting " + (i + 1), busy.AddHours(9 + i), 45), ((char)('a' + i % 3)).ToString()));
        }
        return list;
    }

    private static EventInput In(EventInput input, params string[] resourceIds)
    {
        input.ResourceIds = resourceIds;
        return input;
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
        // The resource views have the period as their button text, like the plain ones: name them after the rooms
        engine.SetOption(CalendarUI.CalendarOptionKeys.ButtonText, new Dictionary<string, string>
        {
            [CalendarUI.BuiltInViews.ResourceTimeGridDay] = "Rooms",
            [CalendarUI.BuiltInViews.TimelineWeek] = "Timeline",
            [CalendarUI.BuiltInViews.ResourceTimelineWeek] = "Room timeline",
            [CalendarUI.BuiltInViews.ListWeek] = "List",
        });
    }

    /// <summary>A text line for each interaction notification.</summary>
    public static void Log(CalendarUI.CalendarEngine engine, System.Action<string> write)
    {
        engine.DateClick += (_, e) => write($"dateClick: {e.Date:yyyy-MM-dd HH:mm}{(e.AllDay ? " (all day)" : "")}");
        engine.EventClick += (_, e) => write($"eventClick: {e.Event.Title}");
        engine.EventDrop += (_, e) => write($"eventDrop: {e.Event.Title} → {e.Event.Start:yyyy-MM-dd HH:mm}{(e.NewResource != null ? " in " + e.NewResource.Title : "")}");
        engine.EventResize += (_, e) => write($"eventResize: {e.Event.Title} → {e.Event.Start:HH:mm}–{e.Event.End:HH:mm}");
        engine.Select += (_, e) => write($"select: {e.Start:yyyy-MM-dd HH:mm} – {e.End:yyyy-MM-dd HH:mm}{(e.Resource != null ? " in " + e.Resource.Title : "")}");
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
