using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CalendarUI.WinForms;

/// <summary>Fonts, colors, metrics and shape helpers for one paint/layout pass, in device pixels.</summary>
internal sealed class GdiDrawing : IDisposable
{
    private readonly Dictionary<string, Color> _colors = new(StringComparer.OrdinalIgnoreCase);

    public GdiDrawing(Control owner, CalendarTheme theme)
    {
        Theme = theme;
        Scale = owner.DeviceDpi / 96f;
        Font = owner.Font;
        SmallFont = new Font(Font.FontFamily, Font.Size * 0.85f, Font.Style, Font.Unit);
        TitleFont = new Font(Font.FontFamily, Font.Size * 1.57f, FontStyle.Bold, Font.Unit);
        ArrowFont = new Font(Font.FontFamily, Font.Size * 1.3f, FontStyle.Regular, Font.Unit);
        FontPixels = Font.SizeInPoints * owner.DeviceDpi / 72f;
        LineHeight = MeasureText("Ag", Font).Height;
        SmallLineHeight = MeasureText("Ag", SmallFont).Height;
        Metrics = DayGridMetrics.FromFont(FontPixels, LineHeight, SmallLineHeight);
        Text = ColorOf(theme.Text);
        Border = ColorOf(theme.Border);
    }

    public CalendarTheme Theme { get; }
    public float Scale { get; }
    public Font Font { get; }
    public Font SmallFont { get; }
    public Font TitleFont { get; }
    public Font ArrowFont { get; }
    public float FontPixels { get; }
    public int LineHeight { get; }
    public int SmallLineHeight { get; }
    public DayGridMetrics Metrics { get; }
    public Color Text { get; }
    public Color Border { get; }

    public int Px(double dip) => (int)Math.Round(dip * Scale);

    /// <summary>
    /// The size of the text with the default padding. Not NoPadding: .NET Framework ignores it when measuring but .NET does not,
    /// and the layout is made for the padded width, so the same width comes out on both.
    /// </summary>
    public static Size MeasureText(string text, Font font) =>
        TextRenderer.MeasureText(text, font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine);

    /// <summary>A CSS-like color ("#RRGGBB", "#AARRGGBB", names); null when it cannot be read.</summary>
    public Color? TryColor(string? color)
    {
        if (string.IsNullOrWhiteSpace(color)) return null;
        if (_colors.TryGetValue(color!, out var c)) return c;
        try
        {
            var text = color!.Trim();
            if (text.StartsWith("#", StringComparison.Ordinal) && text.Length == 9)
            {
                c = Color.FromArgb(Convert.ToInt32(text.Substring(1), 16));
            }
            else
            {
                c = ColorTranslator.FromHtml(text);
            }
        }
        catch (Exception)
        {
            return null;
        }
        return _colors[color!] = c;
    }

    public Color ColorOf(string color) => TryColor(color) ?? Color.Magenta;

    /// <summary>The color seen when <paramref name="top"/> is drawn with an opacity over <paramref name="bottom"/>.</summary>
    public static Color Blend(Color top, Color bottom, double opacity) => Color.FromArgb(
        (int)Math.Round(top.R * opacity + bottom.R * (1 - opacity)),
        (int)Math.Round(top.G * opacity + bottom.G * (1 - opacity)),
        (int)Math.Round(top.B * opacity + bottom.B * (1 - opacity)));

    public static Rectangle ToRectangle(LayoutRect r) =>
        Rectangle.FromLTRB((int)Math.Round(r.X), (int)Math.Round(r.Y), (int)Math.Round(r.Right), (int)Math.Round(r.Bottom));

    /// <summary>A rectangle with its own radius per corner (top-left, top-right, bottom-right, bottom-left).</summary>
    public static GraphicsPath RoundedRect(RectangleF r, float tl, float tr, float br, float bl)
    {
        var path = new GraphicsPath();
        if (r.Width <= 0 || r.Height <= 0) return path;
        void Corner(float radius, float x, float y, float angle)
        {
            if (radius <= 0) path.AddLine(x, y, x, y);
            else path.AddArc(x, y, radius * 2, radius * 2, angle, 90);
        }
        Corner(tl, r.Left, r.Top, 180);
        Corner(tr, tr > 0 ? r.Right - tr * 2 : r.Right, r.Top, 270);
        Corner(br, br > 0 ? r.Right - br * 2 : r.Right, br > 0 ? r.Bottom - br * 2 : r.Bottom, 0);
        Corner(bl, r.Left, bl > 0 ? r.Bottom - bl * 2 : r.Bottom, 90);
        path.CloseFigure();
        return path;
    }

    public static void DrawText(Graphics g, string text, Font font, Rectangle bounds, Color color, TextFormatFlags flags) =>
        TextRenderer.DrawText(g, text, font, bounds, color,
            flags | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
            TextFormatFlags.PreserveGraphicsTranslateTransform | TextFormatFlags.PreserveGraphicsClipping);

    public void Dispose()
    {
        SmallFont.Dispose();
        TitleFont.Dispose();
        ArrowFont.Dispose();
    }
}
