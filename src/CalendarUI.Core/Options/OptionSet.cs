using System;
using System.Collections.Generic;

namespace CalendarUI;

public sealed class OptionChangedEventArgs : EventArgs
{
    public OptionChangedEventArgs(CalendarOption option, string? view = null)
    {
        Option = option;
        View = view;
    }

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

    public event EventHandler<OptionChangedEventArgs>? Changed;

    public bool IsSet(CalendarOption option) => _values.ContainsKey(option);

    public IEnumerable<CalendarOption> SetOptions => _values.Keys;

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

    protected virtual void OnChanged(CalendarOption option) => Changed?.Invoke(this, new OptionChangedEventArgs(option));

    internal void RaiseChanged(OptionChangedEventArgs e) => Changed?.Invoke(this, e);
}
