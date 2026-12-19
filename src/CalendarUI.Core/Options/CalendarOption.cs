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

    /// <summary>The type of the option's value.</summary>
    public abstract Type ValueType { get; }

    /// <summary>The default value as an object (boxed when it is a value type).</summary>
    public abstract object? DefaultValueBoxed { get; }

    /// <inheritdoc/>
    public override string ToString() => Name;
}

/// <summary>An option whose value is of type <typeparamref name="T"/>.</summary>
/// <typeparam name="T">The type of the option's value.</typeparam>
public sealed class CalendarOption<T> : CalendarOption
{
    private readonly Func<T, T>? _coerce;

    /// <summary>Defines an option.</summary>
    /// <param name="name">The reference option name, e.g. "dayMaxEvents".</param>
    /// <param name="defaultValue">The value the option has when it is not set; it is normalized too.</param>
    /// <param name="coerce">Normalizes a value when it is set (e.g. a date to midnight); null keeps values as given.</param>
    public CalendarOption(string name, T defaultValue, Func<T, T>? coerce = null)
        : base(name)
    {
        _coerce = coerce;
        DefaultValue = coerce != null ? coerce(defaultValue) : defaultValue;
    }

    /// <summary>The value the option has when it is not set, already normalized.</summary>
    public T DefaultValue { get; }

    /// <inheritdoc/>
    public override Type ValueType => typeof(T);

    /// <inheritdoc/>
    public override object? DefaultValueBoxed => DefaultValue;

    internal T Coerce(T value) => _coerce != null ? _coerce(value) : value;
}
