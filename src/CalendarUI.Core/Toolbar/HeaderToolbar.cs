using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace CalendarUI;

/// <summary>
/// The headerToolbar option: three sections of items separated by spaces; items joined by commas form a
/// button group. Items: "title", "prev", "next", "today" and view names.
/// The text form (designers, XAML) is "start | center | end", e.g. <c>"title | | today prev,next"</c>.
/// </summary>
/// <param name="Start">The items of the start (left) section, e.g. <c>"title"</c>.</param>
/// <param name="Center">The items of the center section.</param>
/// <param name="End">The items of the end (right) section, e.g. <c>"today prev,next"</c>.</param>
[TypeConverter(typeof(HeaderToolbarConverter))]
public sealed record HeaderToolbar(string Start, string Center, string End)
{
    /// <summary>The default toolbar: the title at the start, today and the prev/next group at the end.</summary>
    public static HeaderToolbar Default { get; } = new("title", "", "today prev,next");

    /// <summary>An empty toolbar: nothing is shown.</summary>
    public static HeaderToolbar None { get; } = new("", "", "");

    /// <summary>Parse the text form "start | center | end"; missing sections are empty.</summary>
    public static HeaderToolbar Parse(string text)
    {
        if (text is null) throw new ArgumentNullException(nameof(text));
        var parts = text.Split('|');
        if (parts.Length > 3) throw new FormatException($"Invalid headerToolbar '{text}', expected \"start | center | end\".");
        string Part(int i) => i < parts.Length ? Normalize(parts[i]) : "";
        return new HeaderToolbar(Part(0), Part(1), Part(2));
    }

    /// <summary>The text form "start | center | end" (<see cref="Parse"/> reads it back).</summary>
    public string ToText() =>
        string.Join(" ", new[] { Normalize(Start), "|", Normalize(Center), "|", Normalize(End) }.Where(p => p.Length > 0));

    private static string Normalize(string? section) => string.Join(" ", ParseSection(section).Select(g => string.Join(",", g)));

    internal static IReadOnlyList<IReadOnlyList<string>> ParseSection(string? section) =>
        (section ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(group => (IReadOnlyList<string>)group.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            .Where(group => group.Count > 0)
            .ToArray();
}

/// <summary>What a toolbar item is.</summary>
public enum ToolbarItemKind
{
    /// <summary>The view title (a text, not a button).</summary>
    Title,
    /// <summary>The button that moves to the previous period.</summary>
    Prev,
    /// <summary>The button that moves to the next period.</summary>
    Next,
    /// <summary>The button that moves to today.</summary>
    Today,
    /// <summary>A button that switches to a view.</summary>
    View,
    /// <summary>A button of the customButtons option.</summary>
    Custom,
}

/// <summary>A button of the customButtons option: its text, its action and whether it is shown pressed.</summary>
/// <param name="Text">The text of the button.</param>
/// <param name="Click">Called when the button is clicked; null does nothing.</param>
/// <param name="Active">Show the button as pressed.</param>
public sealed record CustomButton(string Text, Action? Click = null, bool Active = false);

/// <summary>One toolbar item with its current state.</summary>
/// <param name="Name">The item as named in headerToolbar: title, prev, next, today, a view name or a custom button name.</param>
/// <param name="Kind">What the item is.</param>
/// <param name="Text">The text shown: the title, the button text, or the icon text of prev and next.</param>
/// <param name="ToolTip">The tooltip: the button text of prev and next, null for the other items.</param>
/// <param name="IsEnabled">False when the button has no effect: prev, next or today would lead outside validRange, or today is already shown.</param>
/// <param name="IsActive">The button is shown pressed: the button of the current view, or an active custom button.</param>
public sealed record ToolbarItem(string Name, ToolbarItemKind Kind, string Text, string? ToolTip, bool IsEnabled, bool IsActive);

/// <summary>Items rendered as one button group (joined by commas in headerToolbar).</summary>
/// <param name="Items">The items of the group, in order.</param>
public sealed record ToolbarGroup(IReadOnlyList<ToolbarItem> Items);

/// <summary>The toolbar: start (left), center and end (right) sections.</summary>
/// <param name="Start">The groups of the start (left) section.</param>
/// <param name="Center">The groups of the center section.</param>
/// <param name="End">The groups of the end (right) section.</param>
public sealed record ToolbarModel(
    IReadOnlyList<ToolbarGroup> Start,
    IReadOnlyList<ToolbarGroup> Center,
    IReadOnlyList<ToolbarGroup> End)
{
    /// <summary>Whether no section has an item, so that the toolbar need not be shown.</summary>
    public bool IsEmpty => Start.Count == 0 && Center.Count == 0 && End.Count == 0;

    /// <summary>The three sections in order: start, center, end.</summary>
    public IEnumerable<IReadOnlyList<ToolbarGroup>> Sections
    {
        get
        {
            yield return Start;
            yield return Center;
            yield return End;
        }
    }
}
