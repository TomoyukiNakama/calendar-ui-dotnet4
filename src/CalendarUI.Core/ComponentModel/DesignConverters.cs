using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Linq;

namespace CalendarUI;

// Type converters for UI designers (WinForms property grid and code serialization, Avalonia XAML).
// docs/spec/09-designer.md

/// <summary>
/// The view names of <see cref="BuiltInViews"/> as a drop-down in property grids; other names (custom views) may be typed.
/// </summary>
public sealed class ViewNameConverter : StringConverter
{
    /// <inheritdoc/>
    public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) => true;

    /// <inheritdoc/>
    public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) => false;

    /// <inheritdoc/>
    public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context) =>
        new(BuiltInViews.Names.ToArray());
}

/// <summary>
/// <see cref="HeaderToolbar"/> as the text "start | center | end", expandable into Start, Center and End in property grids,
/// and written by designers as <c>new HeaderToolbar(start, center, end)</c>.
/// </summary>
public sealed class HeaderToolbarConverter : ExpandableObjectConverter
{
    /// <inheritdoc/>
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc/>
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType) =>
        destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc/>
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value is string text ? HeaderToolbar.Parse(text) : base.ConvertFrom(context, culture, value);

    /// <inheritdoc/>
    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
    {
        if (value is HeaderToolbar toolbar)
        {
            if (destinationType == typeof(string)) return toolbar.ToText();
            if (destinationType == typeof(InstanceDescriptor))
            {
                var ctor = typeof(HeaderToolbar).GetConstructor(new[] { typeof(string), typeof(string), typeof(string) });
                return new InstanceDescriptor(ctor, new object[] { toolbar.Start, toolbar.Center, toolbar.End }, true);
            }
        }
        return base.ConvertTo(context, culture, value, destinationType);
    }

    // HeaderToolbar is immutable: the property grid rebuilds it from the edited sub-properties.
    /// <inheritdoc/>
    public override bool GetCreateInstanceSupported(ITypeDescriptorContext? context) => true;

    /// <inheritdoc/>
    public override object CreateInstance(ITypeDescriptorContext? context, IDictionary propertyValues) =>
        new HeaderToolbar(
            propertyValues[nameof(HeaderToolbar.Start)] as string ?? "",
            propertyValues[nameof(HeaderToolbar.Center)] as string ?? "",
            propertyValues[nameof(HeaderToolbar.End)] as string ?? "");

    /// <inheritdoc/>
    public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext? context, object value, Attribute[]? attributes) =>
        TypeDescriptor.GetProperties(typeof(HeaderToolbar), attributes)
            .Sort(new[] { nameof(HeaderToolbar.Start), nameof(HeaderToolbar.Center), nameof(HeaderToolbar.End) });
}

/// <summary>
/// <see cref="CalendarTheme"/> as "Light" or "Dark" (a drop-down in property grids, an attribute value in XAML); designers write
/// <c>CalendarTheme.Light</c> / <c>CalendarTheme.Dark</c>. Other themes are shown as "Custom" and are set from code.
/// </summary>
public sealed class CalendarThemeConverter : TypeConverter
{
    /// <summary>The text shown for a theme that is neither Light nor Dark.</summary>
    public const string CustomName = "Custom";

    /// <inheritdoc/>
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc/>
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType) =>
        destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc/>
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
    {
        if (value is not string text) return base.ConvertFrom(context, culture, value);
        return text.Trim() switch
        {
            var t when t.Equals(nameof(CalendarTheme.Light), StringComparison.OrdinalIgnoreCase) => CalendarTheme.Light,
            var t when t.Equals(nameof(CalendarTheme.Dark), StringComparison.OrdinalIgnoreCase) => CalendarTheme.Dark,
            _ => throw new FormatException($"Unknown theme '{text}', expected Light or Dark."),
        };
    }

    /// <inheritdoc/>
    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
    {
        if (value is CalendarTheme theme)
        {
            var name = NameOf(theme);
            if (destinationType == typeof(string)) return name ?? CustomName;
            if (destinationType == typeof(InstanceDescriptor))
            {
                if (name == null) throw new NotSupportedException("A custom CalendarTheme cannot be written by a designer; set it from code.");
                return new InstanceDescriptor(typeof(CalendarTheme).GetProperty(name), null, true);
            }
        }
        return base.ConvertTo(context, culture, value, destinationType);
    }

    /// <inheritdoc/>
    public override bool GetStandardValuesSupported(ITypeDescriptorContext? context) => true;

    /// <inheritdoc/>
    public override bool GetStandardValuesExclusive(ITypeDescriptorContext? context) => true;

    /// <inheritdoc/>
    public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext? context) =>
        new(new[] { CalendarTheme.Light, CalendarTheme.Dark });

    /// <summary>"Light" or "Dark" when the theme equals a built-in one, else null.</summary>
    public static string? NameOf(CalendarTheme? theme) =>
        theme == CalendarTheme.Light ? nameof(CalendarTheme.Light)
        : theme == CalendarTheme.Dark ? nameof(CalendarTheme.Dark)
        : null;
}
