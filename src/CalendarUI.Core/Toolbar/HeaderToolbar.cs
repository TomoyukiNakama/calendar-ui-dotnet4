using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

/// <summary>
/// The headerToolbar option: three sections of items separated by spaces; items joined by commas form a
/// button group. Items: "title", "prev", "next", "today" and view names.
/// </summary>
public sealed record HeaderToolbar(string Start, string Center, string End)
{
    public static HeaderToolbar Default { get; } = new("title", "", "today prev,next");

    public static HeaderToolbar None { get; } = new("", "", "");

    internal static IReadOnlyList<IReadOnlyList<string>> Parse(string? section) =>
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
