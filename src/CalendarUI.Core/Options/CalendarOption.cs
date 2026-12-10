using System;

namespace CalendarUI;

/// <summary>
/// Describes one option: its name (the reference option name), default value and how a value is
/// normalized when set (the reference "parsers"). Instances are defined in <see cref="CalendarOptionKeys"/>.
/// </summary>
public abstract class CalendarOption
{
    private protected CalendarOption(string name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The reference option name, e.g. "dayMaxEvents".</summary>
    public string Name { get; }

    public abstract Type ValueType { get; }

    public abstract object? DefaultValueBoxed { get; }

    public override string ToString() => Name;
}

public sealed class CalendarOption<T> : CalendarOption
{
    private readonly Func<T, T>? _coerce;

    public CalendarOption(string name, T defaultValue, Func<T, T>? coerce = null)
        : base(name)
    {
        _coerce = coerce;
        DefaultValue = coerce != null ? coerce(defaultValue) : defaultValue;
    }

    public T DefaultValue { get; }

    public override Type ValueType => typeof(T);

    public override object? DefaultValueBoxed => DefaultValue;

    internal T Coerce(T value) => _coerce != null ? _coerce(value) : value;
}
