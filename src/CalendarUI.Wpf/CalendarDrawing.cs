using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace CalendarUI.Wpf;

/// <summary>Brushes and text helpers shared by the self-drawn views (the WPF counterpart of the Avalonia one).</summary>
internal sealed class CalendarDrawing
{
    private readonly Dictionary<string, Brush> _brushes = new(StringComparer.OrdinalIgnoreCase);
    private readonly double _pixelsPerDip;

    public CalendarDrawing(FrameworkElement owner, CalendarTheme theme)
    {
        Theme = theme;
        _pixelsPerDip = VisualTreeHelper.GetDpi(owner).PixelsPerDip;
        FontSize = TextElement.GetFontSize(owner);
        Typeface = new Typeface(TextElement.GetFontFamily(owner), TextElement.GetFontStyle(owner),
            TextElement.GetFontWeight(owner), TextElement.GetFontStretch(owner));
        Foreground = Brush(theme.Text);
        SmallFontSize = Math.Round(FontSize * 0.85, 1);
        LineHeight = Measure("Ag", FontSize).Height;
        SmallLineHeight = Measure("Ag", SmallFontSize).Height;
        Metrics = DayGridMetrics.FromFont(FontSize, LineHeight, SmallLineHeight);
        TimeMetrics = TimeGridMetrics.FromFont(FontSize, LineHeight, SmallLineHeight);
        TimelineMetrics = TimelineMetrics.FromFont(FontSize, LineHeight, SmallLineHeight);
        ListMetrics = ListMetrics.FromFont(FontSize, LineHeight);
        BorderPen = Freeze(new Pen(Brush(theme.Border), 1));
    }

    public CalendarTheme Theme { get; }

    /// <summary>The custom event drawing of the owner control (EventCalendar.CustomDrawEvent); true when it drew the event.</summary>
    public Func<EventDrawingEventArgs, bool>? CustomDraw { get; init; }
    public double FontSize { get; }
    public double SmallFontSize { get; }
    public double LineHeight { get; }
    public double SmallLineHeight { get; }
    public Typeface Typeface { get; }
    public Brush Foreground { get; }
    public DayGridMetrics Metrics { get; }
    public TimeGridMetrics TimeMetrics { get; }
    public TimelineMetrics TimelineMetrics { get; }
    public ListMetrics ListMetrics { get; }
    public Pen BorderPen { get; }

    /// <summary>A brush for a CSS-like color ("#RRGGBB", "#AARRGGBB", names); null for an invalid color.</summary>
    public Brush? TryBrush(string? color)
    {
        if (string.IsNullOrWhiteSpace(color)) return null;
        if (_brushes.TryGetValue(color!, out var brush)) return brush;
        if (ParseColor(color!) is not { } c) return null;
        return _brushes[color!] = Freeze(new SolidColorBrush(c));
    }

    public Brush Brush(string color) => TryBrush(color) ?? Brushes.Magenta;

    /// <summary>"#RGB", "#RRGGBB", "#AARRGGBB" or a color name; null when it is not a color.</summary>
    public static Color? ParseColor(string color)
    {
        try
        {
            return ColorConverter.ConvertFromString(color.Trim()) is Color c ? c : null;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    public FormattedText Measure(string text, double size, Brush? brush = null) =>
        new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface, size, brush ?? Foreground, _pixelsPerDip);

    /// <summary>Single-line text trimmed with an ellipsis to the width.</summary>
    public FormattedText Text(string text, double size, double maxWidth, Brush? brush = null, FontWeight? weight = null)
    {
        var typeface = weight.HasValue ? new Typeface(Typeface.FontFamily, Typeface.Style, weight.Value, Typeface.Stretch) : Typeface;
        return new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, size, brush ?? Foreground, _pixelsPerDip)
        {
            MaxTextWidth = Math.Max(1, maxWidth),
            MaxLineCount = 1,
            Trimming = TextTrimming.CharacterEllipsis,
        };
    }

    /// <summary>Text wrapped to a box, trimmed with an ellipsis when it does not fit.</summary>
    public FormattedText WrappedText(string text, double size, double maxWidth, double maxHeight, Brush? brush = null) =>
        new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface, size, brush ?? Foreground, _pixelsPerDip)
        {
            MaxTextWidth = Math.Max(1, maxWidth),
            MaxTextHeight = Math.Max(1, maxHeight),
            Trimming = TextTrimming.CharacterEllipsis,
        };

    public static Rect ToRect(LayoutRect r) => new(r.X, r.Y, Math.Max(0, r.Width), Math.Max(0, r.Height));

    /// <summary>The corner radii of an event bar: no rounding where it is cut (events.css clipped classes).</summary>
    public static CornerRadius EventCorners(bool startClipped, bool endClipped, double radius = 3) =>
        new(startClipped ? 0 : radius, endClipped ? 0 : radius, endClipped ? 0 : radius, startClipped ? 0 : radius);

    public static T Freeze<T>(T freezable) where T : Freezable
    {
        freezable.Freeze();
        return freezable;
    }
}

/// <summary>Scoped Push/Pop and the drawing primitives WPF lacks, so that the views read like the Avalonia ones.</summary>
internal static class DrawingContextExtensions
{
    private sealed class PopScope : IDisposable
    {
        private DrawingContext? _context;

        public PopScope(DrawingContext context) => _context = context;

        public void Dispose()
        {
            _context?.Pop();
            _context = null;
        }
    }

    public static IDisposable PushOpacityScope(this DrawingContext context, double opacity)
    {
        context.PushOpacity(opacity);
        return new PopScope(context);
    }

    public static IDisposable PushClipScope(this DrawingContext context, Rect clip)
    {
        context.PushClip(new RectangleGeometry(clip));
        return new PopScope(context);
    }

    public static void FillRectangle(this DrawingContext context, Brush brush, Rect rect) => context.DrawRectangle(brush, null, rect);

    /// <summary>A rectangle with its own radius at each corner (WPF only has one radius for all).</summary>
    public static void DrawRoundedRectangle(this DrawingContext context, Brush? brush, Pen? pen, Rect r, CornerRadius radius)
    {
        if (r.Width <= 0 || r.Height <= 0) return;
        double Fit(double v) => Math.Max(0, Math.Min(v, Math.Min(r.Width, r.Height) / 2));
        var tl = Fit(radius.TopLeft);
        var tr = Fit(radius.TopRight);
        var br = Fit(radius.BottomRight);
        var bl = Fit(radius.BottomLeft);
        if (tl == tr && tr == br && br == bl)
        {
            context.DrawRoundedRectangle(brush, pen, r, tl, tl);
            return;
        }
        var geometry = new StreamGeometry();
        using (var g = geometry.Open())
        {
            g.BeginFigure(new Point(r.Left + tl, r.Top), true, true);
            g.LineTo(new Point(r.Right - tr, r.Top), true, false);
            if (tr > 0) g.ArcTo(new Point(r.Right, r.Top + tr), new Size(tr, tr), 0, false, SweepDirection.Clockwise, true, false);
            g.LineTo(new Point(r.Right, r.Bottom - br), true, false);
            if (br > 0) g.ArcTo(new Point(r.Right - br, r.Bottom), new Size(br, br), 0, false, SweepDirection.Clockwise, true, false);
            g.LineTo(new Point(r.Left + bl, r.Bottom), true, false);
            if (bl > 0) g.ArcTo(new Point(r.Left, r.Bottom - bl), new Size(bl, bl), 0, false, SweepDirection.Clockwise, true, false);
            g.LineTo(new Point(r.Left, r.Top + tl), true, false);
            if (tl > 0) g.ArcTo(new Point(r.Left + tl, r.Top), new Size(tl, tl), 0, false, SweepDirection.Clockwise, true, false);
        }
        geometry.Freeze();
        context.DrawGeometry(brush, pen, geometry);
    }
}
