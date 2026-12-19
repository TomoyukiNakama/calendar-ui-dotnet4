using System.Collections.Generic;
using System.Globalization;

namespace CalendarUI;

/// <summary>
/// Built-in UI strings. English is the reference default; Japanese is bundled. Other languages fall back
/// to English and can be changed with the ButtonText option and the content options.
/// </summary>
public static class CalendarTexts
{
    /// <summary>The key of the text of the today button (buttonText.today).</summary>
    public const string Today = "today";
    /// <summary>The key of the prev button (buttonText.prev); its text is the tooltip, the button itself shows an icon.</summary>
    public const string Prev = "prev";
    /// <summary>The key of the next button (buttonText.next); its text is the tooltip, the button itself shows an icon.</summary>
    public const string Next = "next";
    /// <summary>The key of the text of the close button (buttonText.close).</summary>
    public const string Close = "close";
    /// <summary>The key of the label of the all-day row.</summary>
    public const string AllDay = "allDay";
    /// <summary>The key of the text of a list view without events.</summary>
    public const string NoEvents = "noEvents";

    /// <summary>The key of the tooltip of a collapsed resource's expander (buttonText.expand).</summary>
    public const string Expand = "expand";

    /// <summary>The key of the tooltip of an expanded resource's expander (buttonText.collapse).</summary>
    public const string Collapse = "collapse";

    private static readonly Dictionary<string, string> English = new()
    {
        [Today] = "Today",
        [Close] = "Close",
        [AllDay] = "All-day",
        [NoEvents] = "No events",
        [Expand] = "Expand",
        [Collapse] = "Collapse",
        ["day"] = "Day",
        ["week"] = "Week",
        ["month"] = "Month",
        ["year"] = "Year",
        ["prev.day"] = "Previous day",
        ["prev.week"] = "Previous week",
        ["prev.month"] = "Previous month",
        ["prev.year"] = "Previous year",
        ["next.day"] = "Next day",
        ["next.week"] = "Next week",
        ["next.month"] = "Next month",
        ["next.year"] = "Next year",
        ["more"] = "+{0} more",
    };

    private static readonly Dictionary<string, string> Japanese = new()
    {
        [Today] = "今日",
        [Close] = "閉じる",
        [AllDay] = "終日",
        [NoEvents] = "予定はありません",
        [Expand] = "展開",
        [Collapse] = "折りたたむ",
        ["day"] = "日",
        ["week"] = "週",
        ["month"] = "月",
        ["year"] = "年",
        ["prev.day"] = "前の日",
        ["prev.week"] = "前の週",
        ["prev.month"] = "前の月",
        ["prev.year"] = "前の年",
        ["next.day"] = "次の日",
        ["next.week"] = "次の週",
        ["next.month"] = "次の月",
        ["next.year"] = "次の年",
        ["more"] = "他 {0} 件",
    };

    /// <summary>The built-in text of a key: Japanese when the language of the culture is ja, else English; the key itself when it is unknown.</summary>
    public static string Get(string key, CultureInfo culture)
    {
        var table = culture.TwoLetterISOLanguageName == "ja" ? Japanese : English;
        return table.TryGetValue(key, out var text) ? text : English.TryGetValue(key, out text) ? text : key;
    }

    /// <summary>The built-in text of the "+N more" link for the number of hidden events.</summary>
    public static string MoreLink(int count, CultureInfo culture) =>
        string.Format(culture, Get("more", culture), count);

    /// <summary>The period a view moves by, for the view button text and the prev/next tooltips.</summary>
    internal static string PeriodOf(CalendarDuration duration) =>
        duration.Years != 0 ? "year" : duration.Months != 0 ? "month" : duration.InWeeks ? "week" : "day";
}
