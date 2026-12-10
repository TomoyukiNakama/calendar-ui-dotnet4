using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace CalendarUI;

/// <summary>Normalizes inputs into events (reference lib/events.js createEvents).</summary>
public static class EventFactory
{
    private static int _generatedId;

    /// <summary>Normalize the inputs; an input without a start is skipped.</summary>
    public static List<CalendarEvent> CreateEvents(IEnumerable<EventInput> inputs)
    {
        var result = new List<CalendarEvent>();
        foreach (var input in inputs)
        {
            var e = CreateEvent(input);
            if (e != null) result.Add(e);
        }
        return result;
    }

    /// <summary>Normalize one input; null when it has no start.</summary>
    public static CalendarEvent? CreateEvent(EventInput input)
    {
        if (input is null) throw new ArgumentNullException(nameof(input));
        if (input.Start is not { } inputStart)
        {
            return null;
        }

        var start = DateMath.Wall(inputStart);
        // Without an end the event has no length, an all-day event gets one day below
        var end = input.End is { } inputEnd ? DateMath.Wall(inputEnd) : start;
        var allDay = input.AllDay ?? false;

        if (allDay)
        {
            // Make sure all-day events start and end at midnight and cover their last day
            start = start.Date;
            var endMidnight = end.Date;
            if (endMidnight != end || endMidnight == start)  // https://github.com/vkurko/calendar/issues/50
            {
                endMidnight = endMidnight.AddDays(1);
            }
            end = endMidnight;
        }

        return new CalendarEvent
        {
            Id = input.Id != null
                ? Convert.ToString(input.Id, CultureInfo.InvariantCulture) ?? ""
                : $"{{generated-{Interlocked.Increment(ref _generatedId)}}}",
            Start = start,
            End = end,
            AllDay = allDay,
            Title = input.Title ?? "",
            Editable = input.Editable,
            StartEditable = input.StartEditable,
            DurationEditable = input.DurationEditable,
            ResourceIds = input.ResourceIds?.Select(id => Convert.ToString(id, CultureInfo.InvariantCulture) ?? "").ToArray()
                ?? Array.Empty<string>(),
            Display = input.Display ?? EventDisplay.Auto,
            LayoutGroup = input.LayoutGroup != null ? Convert.ToString(input.LayoutGroup, CultureInfo.InvariantCulture) : null,
            BackgroundColor = input.BackgroundColor ?? input.Color,
            TextColor = input.TextColor,
            ClassNames = input.ClassNames?.ToArray() ?? Array.Empty<string>(),
            ExtendedProps = input.ExtendedProps != null
                ? new Dictionary<string, object?>(input.ExtendedProps)
                : CalendarEvent.EmptyProps,
        };
    }
}
