using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace CalendarUI.Avalonia;

/// <summary>The header toolbar, built from <see cref="CalendarEngine.Toolbar"/> (Toolbar.svelte, Buttons.svelte).</summary>
public class CalendarToolbar : Grid
{
    private ToolbarModel? _shown;

    /// <summary>Create an empty toolbar with the start, center and end columns; the calendar control fills it from its engine.</summary>
    public CalendarToolbar()
    {
        ColumnDefinitions = new ColumnDefinitions("*,Auto,*");
    }

    internal CalendarEngine? Engine { get; set; }

    internal void Refresh()
    {
        if (Engine == null) return;
        var model = Engine.Toolbar;
        if (_shown != null && SameState(_shown, model)) return;
        _shown = model;
        Children.Clear();
        IsVisible = !model.IsEmpty;
        AddSection(model.Start, 0, HorizontalAlignment.Left);
        AddSection(model.Center, 1, HorizontalAlignment.Center);
        AddSection(model.End, 2, HorizontalAlignment.Right);
    }

    private static bool SameState(ToolbarModel a, ToolbarModel b) =>
        a.Sections.SelectMany(s => s).SelectMany(g => g.Items)
            .SequenceEqual(b.Sections.SelectMany(s => s).SelectMany(g => g.Items));

    private void AddSection(System.Collections.Generic.IReadOnlyList<ToolbarGroup> groups, int column, HorizontalAlignment alignment)
    {
        var section = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            HorizontalAlignment = alignment,
            VerticalAlignment = VerticalAlignment.Center,
        };
        foreach (var group in groups)
        {
            if (group.Items.Count == 1)
            {
                section.Children.Add(CreateItem(group.Items[0], null));
                continue;
            }
            var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = -1 };
            panel.Classes.Add("ec-button-group");
            for (var i = 0; i < group.Items.Count; i++)
            {
                panel.Children.Add(CreateItem(group.Items[i], i == 0 ? "first" : i == group.Items.Count - 1 ? "last" : "middle"));
            }
            section.Children.Add(panel);
        }
        SetColumn(section, column);
        Children.Add(section);
    }

    private Control CreateItem(ToolbarItem item, string? position)
    {
        if (item.Kind == ToolbarItemKind.Title)
        {
            var title = new TextBlock { Text = item.Text, VerticalAlignment = VerticalAlignment.Center };
            title.Classes.Add("ec-title");
            return title;
        }
        var button = new Button { Content = item.Text, IsEnabled = item.IsEnabled, Name = "ec-" + item.Name };
        button.Classes.Add("ec-button");
        button.Classes.Add("ec-" + item.Name);
        if (position != null) button.Classes.Add(position);
        if (item.IsActive) button.Classes.Add("active");
        if (item.ToolTip != null)
        {
            ToolTip.SetTip(button, item.ToolTip);
            global::Avalonia.Automation.AutomationProperties.SetName(button, item.ToolTip);
        }
        button.Click += (_, _) => Engine?.InvokeToolbarItem(item);
        return button;
    }
}
