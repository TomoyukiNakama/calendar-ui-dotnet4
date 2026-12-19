using System;

namespace CalendarUI;

/// <summary>A range of wall times, the end is exclusive: [Start, End).</summary>
/// <param name="Start">The start of the range, inclusive.</param>
/// <param name="End">The end of the range, exclusive.</param>
public readonly record struct DateRange(DateTime Start, DateTime End)
{
    /// <summary>Whether the other range lies entirely within this one.</summary>
    public bool Contains(DateRange other) => Start <= other.Start && End >= other.End;
}

/// <summary>The validRange option: either bound may be open. Both bounds are dates (midnight).</summary>
/// <param name="Start">The first date allowed; null means no lower bound.</param>
/// <param name="End">The last date allowed, inclusive; null means no upper bound.</param>
public readonly record struct ValidRange(DateTime? Start, DateTime? End)
{
    /// <summary>The range without bounds: every date is allowed (the default of the option).</summary>
    public static ValidRange Unbounded => default;

    /// <summary>Same as reference lib/range.js outsideRange: the end is inclusive.</summary>
    public bool IsOutside(DateTime date) => (Start.HasValue && date < Start.Value) || (End.HasValue && date > End.Value);

    internal ValidRange ToMidnight() => new(Start.HasValue ? DateMath.Midnight(Start.Value) : null,
        End.HasValue ? DateMath.Midnight(End.Value) : null);
}
