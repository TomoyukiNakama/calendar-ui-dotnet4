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
[TypeConverter(typeof(HeaderToolbarConverter))]
public sealed record HeaderToolbar(string Start, string Center, string End)
{
    public static HeaderToolbar Default { get; } = new("title", "", "today prev,next");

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

public enum ToolbarItemKind
{
    Title,
    Prev,
    Next,
    Today,
    View,
    Custom,
}

/// <summary>A button of the customButtons option: its text, its action and whether it is shown pressed.</summary>
public sealed record CustomButton(string Text, Action? Click = null, bool Active = false);

/// <summary>One toolbar item with its current state.</summary>
public sealed record ToolbarItem(string Name, ToolbarItemKind Kind, string Text, string? ToolTip, bool IsEnabled, bool IsActive);

/// <summary>Items rendered as one button group (joined by commas in headerToolbar).</summary>
public sealed record ToolbarGroup(IReadOnlyList<ToolbarItem> Items);

/// <summary>The toolbar: start (left), center and end (right) sections.</summary>
public sealed record ToolbarModel(
    IReadOnlyList<ToolbarGroup> Start,
    IReadOnlyList<ToolbarGroup> Center,
    IReadOnlyList<ToolbarGroup> End)
{
    public bool IsEmpty => Start.Count == 0 && Center.Count == 0 && End.Count == 0;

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
