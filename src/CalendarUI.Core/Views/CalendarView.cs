using System;

namespace CalendarUI;

/// <summary>The current view (reference View object).</summary>
/// <param name="Type">The view name, e.g. <c>dayGridMonth</c> or the name of a custom view.</param>
/// <param name="Title">The title text: the current range formatted with option titleFormat.</param>
/// <param name="CurrentStart">The start of the current range, the period the view is about (e.g. the first day of the month).</param>
/// <param name="CurrentEnd">The end of the current range, exclusive.</param>
/// <param name="ActiveStart">The start of the range that is shown, which may be wider than the current range (the month view shows whole weeks).</param>
/// <param name="ActiveEnd">The end of the range that is shown, exclusive.</param>
public sealed record CalendarView(
    string Type,
    string Title,
    DateTime CurrentStart,
    DateTime CurrentEnd,
    DateTime ActiveStart,
    DateTime ActiveEnd);
