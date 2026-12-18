using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace CalendarUI.Avalonia;

/// <summary>Brushes and text helpers shared by the self-drawn views.</summary>
internal sealed class CalendarDrawing
{
    private readonly Dictionary<string, IBrush> _brushes = new(StringComparer.OrdinalIgnoreCase);

    public CalendarDrawing(Control owner, CalendarTheme theme)
    {
        Theme = theme;
        FontSize = owner.GetValue(TextElement.FontSizeProperty);
        Typeface = new Typeface(owner.GetValue(TextElement.FontFamilyProperty),
            owner.GetValue(TextElement.FontStyleProperty), owner.GetValue(TextElement.FontWeightProperty));
        Foreground = owner.GetValue(TextElement.ForegroundProperty) ?? Brush(theme.Text);
        SmallFontSize = Math.Round(FontSize * 0.85, 1);
        LineHeight = Measure("Ag", FontSize).Height;
        SmallLineHeight = Measure("Ag", SmallFontSize).Height;
        Metrics = DayGridMetrics.FromFont(FontSize, LineHeight, SmallLineHeight);
        TimeMetrics = TimeGridMetrics.FromFont(FontSize, LineHeight, SmallLineHeight);
        TimelineMetrics = TimelineMetrics.FromFont(FontSize, LineHeight, SmallLineHeight);
        ListMetrics = ListMetrics.FromFont(FontSize, LineHeight);
        BorderPen = new Pen(Brush(theme.Border), 1);
    }

    public CalendarTheme Theme { get; }

    /// <summary>The custom event drawing of the owner control (EventCalendar.CustomDrawEvent); true when it drew the event.</summary>
    public Func<EventDrawingEventArgs, bool>? CustomDraw { get; init; }
    public double FontSize { get; }
    public double SmallFontSize { get; }
    public double LineHeight { get; }
    public double SmallLineHeight { get; }
    public Typeface Typeface { get; }
    public IBrush Foreground { get; }
    public DayGridMetrics Metrics { get; }
    public TimeGridMetrics TimeMetrics { get; }
    public TimelineMetrics TimelineMetrics { get; }
    public ListMetrics ListMetrics { get; }
    public IPen BorderPen { get; }

    /// <summary>A brush for a CSS-like color ("#RRGGBB", "#AARRGGBB", names); null for an invalid color.</summary>
    public IBrush? TryBrush(string? color)
    {
        if (string.IsNullOrWhiteSpace(color)) return null;
        if (_brushes.TryGetValue(color!, out var brush)) return brush;
        if (!Color.TryParse(color, out var c)) return null;
        return _brushes[color!] = new ImmutableSolidColorBrush(c);
    }

    public IBrush Brush(string color) => TryBrush(color) ?? Brushes.Magenta;

    public FormattedText Measure(string text, double size, IBrush? brush = null) =>
        new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface, size, brush ?? Foreground);

    /// <summary>Single-line text trimmed with an ellipsis to the width.</summary>
    public FormattedText Text(string text, double size, double maxWidth, IBrush? brush = null, FontWeight? weight = null)
    {
        var typeface = weight.HasValue ? new Typeface(Typeface.FontFamily, Typeface.Style, weight.Value) : Typeface;
        return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, size, brush ?? Foreground)
        {
            MaxTextWidth = Math.Max(1, maxWidth),
            MaxLineCount = 1,
            Trimming = TextTrimming.CharacterEllipsis,
        };
    }

    /// <summary>Text wrapped to a box, trimmed with an ellipsis when it does not fit.</summary>
    public FormattedText WrappedText(string text, double size, double maxWidth, double maxHeight, IBrush? brush = null) =>
        new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface, size, brush ?? Foreground)
        {
            MaxTextWidth = Math.Max(1, maxWidth),
            MaxTextHeight = Math.Max(1, maxHeight),
            Trimming = TextTrimming.CharacterEllipsis,
        };

    public static Rect ToRect(LayoutRect r) => new(r.X, r.Y, Math.Max(0, r.Width), Math.Max(0, r.Height));

    /// <summary>The corner radii of an event bar: no rounding where it is cut (events.css clipped classes).</summary>
    public static CornerRadius EventCorners(bool startClipped, bool endClipped, double radius = 3) =>
        new(startClipped ? 0 : radius, endClipped ? 0 : radius, endClipped ? 0 : radius, startClipped ? 0 : radius);
}
