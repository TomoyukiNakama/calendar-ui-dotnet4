using System;

namespace CalendarUI;

/// <summary>The current view (reference View object).</summary>
public sealed record CalendarView(
    string Type,
    string Title,
    DateTime CurrentStart,
    DateTime CurrentEnd,
    DateTime ActiveStart,
    DateTime ActiveEnd);
