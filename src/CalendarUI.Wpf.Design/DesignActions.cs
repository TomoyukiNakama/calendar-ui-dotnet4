using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI.Wpf.Design;

/// <summary>The calendar as the designer sees it: its properties in the XAML, and the live control on the design surface.</summary>
internal interface IDesignTarget
{
    /// <summary>The current value of a property (set in XAML or the default).</summary>
    object? GetValue(string property);

    /// <summary>Write a property to the XAML (saved and undoable).</summary>
    void SetValue(string property, object? value);

    /// <summary>The control shown on the design surface, for previewing only.</summary>
    EventCalendar? Live { get; }
}

/// <summary>One entry of the designer menu: its group, its text, what it does and whether it is shown checked.</summary>
internal sealed record DesignAction(string Group, string Text, Action<IDesignTarget> Execute, Func<IDesignTarget, bool>? IsChecked = null);

/// <summary>
/// The actions of the calendar context menu in the WPF designer (docs/spec/10-wpf.md §4), independent of the designer API
/// so that they can be tested: choose the view and the theme (written to the XAML), and move the shown dates (preview only).
/// </summary>
internal static class DesignActions
{
    /// <summary>The menu group of the actions that set the view (written to the XAML).</summary>
    public const string ViewGroup = "View";
    /// <summary>The menu group of the actions that set the theme, Light or Dark (written to the XAML).</summary>
    public const string ThemeGroup = "Theme";
    /// <summary>The menu group of Previous, Next and Today, which only move the dates shown on the design surface.</summary>
    public const string PreviewGroup = "Preview (not saved)";

    /// <summary>The views offered in the menu: the four basic views first, then the rest.</summary>
    public static IReadOnlyList<string> Views { get; } = new[]
        {
            BuiltInViews.DayGridMonth, BuiltInViews.TimeGridWeek, BuiltInViews.TimeGridDay, BuiltInViews.ListWeek,
        }
        .Concat(BuiltInViews.Names.Where(n => n is not (BuiltInViews.DayGridMonth or BuiltInViews.TimeGridWeek
            or BuiltInViews.TimeGridDay or BuiltInViews.ListWeek)))
        .ToArray();

    /// <summary>All menu actions in menu order: one per view, the two themes, then the preview navigation.</summary>
    public static IReadOnlyList<DesignAction> All { get; } = Create();

    private static IReadOnlyList<DesignAction> Create()
    {
        var actions = new List<DesignAction>();
        foreach (var view in Views)
        {
            actions.Add(new DesignAction(ViewGroup, view,
                t => t.SetValue(nameof(EventCalendar.View), view),
                t => Equals(t.GetValue(nameof(EventCalendar.View)), view)));
        }
        foreach (var (name, theme) in new[] { ("Light", CalendarTheme.Light), ("Dark", CalendarTheme.Dark) })
        {
            actions.Add(new DesignAction(ThemeGroup, name,
                t => t.SetValue(nameof(EventCalendar.CalendarTheme), theme),
                t => Equals(t.GetValue(nameof(EventCalendar.CalendarTheme)), theme)));
        }
        actions.Add(new DesignAction(PreviewGroup, "Previous", t => t.Live?.Prev()));
        actions.Add(new DesignAction(PreviewGroup, "Next", t => t.Live?.Next()));
        actions.Add(new DesignAction(PreviewGroup, "Today", t => t.Live?.GotoToday()));
        return actions;
    }
}
