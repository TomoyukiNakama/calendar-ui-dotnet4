using System;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>The data of the Changed event of an <see cref="OptionSet"/>: which option changed, and in which view's options.</summary>
public sealed class OptionChangedEventArgs : EventArgs
{
    /// <summary>Creates the event data.</summary>
    /// <param name="option">The option that was set or cleared.</param>
    /// <param name="view">The view whose options changed, null for the global options.</param>
    public OptionChangedEventArgs(CalendarOption option, string? view = null)
    {
        Option = option;
        View = view;
    }

    /// <summary>The option that was set or cleared.</summary>
    public CalendarOption Option { get; }

    /// <summary>The view whose options changed, null for the global options.</summary>
    public string? View { get; }
}

/// <summary>
/// A sparse set of option values: only the options that were set are stored, so that an unset option
/// falls through to the next layer (view options → global options → built-in view defaults → default).
/// </summary>
public class OptionSet
{
    private readonly Dictionary<CalendarOption, object?> _values = new();

    /// <summary>Raised after an option is set or cleared in this set.</summary>
    public event EventHandler<OptionChangedEventArgs>? Changed;

    /// <summary>Whether the option has a value in this set (false when it falls through to the next layer).</summary>
    public bool IsSet(CalendarOption option) => _values.ContainsKey(option);

    /// <summary>The options that have a value in this set.</summary>
    public IEnumerable<CalendarOption> SetOptions => _values.Keys;

    /// <summary>Gets the value set here; false, with the default of <typeparamref name="T"/>, when the option is not set.</summary>
    public bool TryGet<T>(CalendarOption<T> option, out T value)
    {
        if (_values.TryGetValue(option, out var boxed))
        {
            value = (T)boxed!;
            return true;
        }
        value = default!;
        return false;
    }

    /// <summary>The value set here, or the option's default when it is not set.</summary>
    public T Get<T>(CalendarOption<T> option) => TryGet(option, out var value) ? value : option.DefaultValue;

    /// <summary>Sets the value, normalized by the option, and raises <see cref="Changed"/> (also when the value is the same).</summary>
    /// <exception cref="ArgumentNullException"><paramref name="option"/> is null.</exception>
    public void Set<T>(CalendarOption<T> option, T value)
    {
        if (option is null) throw new ArgumentNullException(nameof(option));
        _values[option] = option.Coerce(value);
        OnChanged(option);
    }

    /// <summary>Remove the value, so the option falls through to the next layer.</summary>
    public bool Clear(CalendarOption option)
    {
        if (!_values.Remove(option)) return false;
        OnChanged(option);
        return true;
    }

    /// <summary>Raises <see cref="Changed"/> for the option.</summary>
    protected virtual void OnChanged(CalendarOption option) => Changed?.Invoke(this, new OptionChangedEventArgs(option));

    internal void RaiseChanged(OptionChangedEventArgs e) => Changed?.Invoke(this, e);
}
