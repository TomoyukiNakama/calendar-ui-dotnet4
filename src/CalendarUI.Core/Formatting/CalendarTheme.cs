namespace CalendarUI;

/// <summary>
/// Colors shared by both UIs, as "#RRGGBB" strings (docs/spec/07 §1). The defaults are the reference
/// theme.css colors (oklch) converted to sRGB.
/// </summary>
[System.ComponentModel.TypeConverter(typeof(CalendarThemeConverter))]
public sealed record CalendarTheme
{
    public string Background { get; init; } = "#FFFFFF";
    public string Text { get; init; } = "#171717";
    public string Border { get; init; } = "#D4D4D4";
    public string ButtonBackground { get; init; } = "#FFFFFF";
    public string ButtonBorder { get; init; } = "#D4D4D4";
    public string ButtonActiveBackground { get; init; } = "#E5E5E5";
    public string ButtonActiveBorder { get; init; } = "#A1A1A1";
    public string TodayBackground { get; init; } = "#FEFCE8";
    public string HighlightBackground { get; init; } = "#ECFEFF";
    public string EventBackground { get; init; } = "#51A2FF";
    public string EventText { get; init; } = "#FFFFFF";
    public string BackgroundEvent { get; init; } = "#D4D4D4";
    public double BackgroundEventOpacity { get; init; } = 0.3;
    public string NowIndicator { get; init; } = "#FB2C36";
    public string PopupBackground { get; init; } = "#FFFFFF";

    /// <summary>Opacity of the day number of days in other months (days.css).</summary>
    public double OtherMonthOpacity { get; init; } = 0.3;

    public static CalendarTheme Light { get; } = new();

    public static CalendarTheme Dark { get; } = new()
    {
        Background = "#171717",
        Text = "#F5F5F5",
        Border = "#404040",
        ButtonBackground = "#171717",
        ButtonBorder = "#404040",
        ButtonActiveBackground = "#262626",
        ButtonActiveBorder = "#525252",
        TodayBackground = "#262626",
        HighlightBackground = "#053345",
        BackgroundEvent = "#404040",
        BackgroundEventOpacity = 0.5,
        PopupBackground = "#171717",
    };
}
