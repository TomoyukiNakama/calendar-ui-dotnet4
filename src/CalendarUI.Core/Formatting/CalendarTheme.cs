namespace CalendarUI;

/// <summary>
/// Colors shared by the UIs, as "#RRGGBB" strings (docs/spec/07 §1). The defaults are the reference
/// theme.css colors (oklch) converted to sRGB.
/// </summary>
[System.ComponentModel.TypeConverter(typeof(CalendarThemeConverter))]
public sealed record CalendarTheme
{
    /// <summary>The background of the calendar.</summary>
    public string Background { get; init; } = "#FFFFFF";
    /// <summary>The color of texts.</summary>
    public string Text { get; init; } = "#171717";
    /// <summary>The color of borders and grid lines.</summary>
    public string Border { get; init; } = "#D4D4D4";
    /// <summary>The background of toolbar buttons.</summary>
    public string ButtonBackground { get; init; } = "#FFFFFF";
    /// <summary>The border of toolbar buttons.</summary>
    public string ButtonBorder { get; init; } = "#D4D4D4";
    /// <summary>The background of a toolbar button that is active (e.g. the button of the current view).</summary>
    public string ButtonActiveBackground { get; init; } = "#E5E5E5";
    /// <summary>The border of a toolbar button that is active.</summary>
    public string ButtonActiveBorder { get; init; } = "#A1A1A1";
    /// <summary>The background of today.</summary>
    public string TodayBackground { get; init; } = "#FEFCE8";
    /// <summary>The background of highlighted dates (option highlightedDates).</summary>
    public string HighlightBackground { get; init; } = "#ECFEFF";
    /// <summary>The background of events that have no color of their own (from the event, its resource or the color options).</summary>
    public string EventBackground { get; init; } = "#51A2FF";
    /// <summary>The text color of events that have no text color of their own.</summary>
    public string EventText { get; init; } = "#FFFFFF";
    /// <summary>The fill color of background events that have no color of their own.</summary>
    public string BackgroundEvent { get; init; } = "#D4D4D4";
    /// <summary>The opacity of background events, from 0 to 1.</summary>
    public double BackgroundEventOpacity { get; init; } = 0.3;
    /// <summary>The color of the line at the current time (option nowIndicator).</summary>
    public string NowIndicator { get; init; } = "#FB2C36";
    /// <summary>The background of the "+N more" popup.</summary>
    public string PopupBackground { get; init; } = "#FFFFFF";

    /// <summary>Opacity of the day number of days in other months (days.css).</summary>
    public double OtherMonthOpacity { get; init; } = 0.3;

    /// <summary>The light theme: the default values of the properties.</summary>
    public static CalendarTheme Light { get; } = new();

    /// <summary>The dark theme.</summary>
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
