using System;

namespace CalendarUI;

/// <summary>A range of wall times, the end is exclusive: [Start, End).</summary>
public readonly record struct DateRange(DateTime Start, DateTime End)
{
    public bool Contains(DateRange other) => Start <= other.Start && End >= other.End;
}

/// <summary>The validRange option: either bound may be open. Both bounds are dates (midnight).</summary>
public readonly record struct ValidRange(DateTime? Start, DateTime? End)
{
    public static ValidRange Unbounded => default;

    /// <summary>Same as reference lib/range.js outsideRange: the end is inclusive.</summary>
    public bool IsOutside(DateTime date) => (Start.HasValue && date < Start.Value) || (End.HasValue && date > End.Value);

    internal ValidRange ToMidnight() => new(Start.HasValue ? DateMath.Midnight(Start.Value) : null,
        End.HasValue ? DateMath.Midnight(End.Value) : null);
}
