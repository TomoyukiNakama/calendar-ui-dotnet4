using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace CalendarUI.Wpf;

/// <summary>The header toolbar, built from <see cref="CalendarEngine.Toolbar"/> (Toolbar.svelte, Buttons.svelte).</summary>
public class CalendarToolbar : Grid
{
    private ToolbarModel? _shown;

    /// <summary>Create an empty toolbar with the start, center and end columns; the calendar control fills it from its engine.</summary>
    public CalendarToolbar()
    {
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
    }

    internal CalendarEngine? Engine { get; set; }

    internal void Refresh()
    {
        if (Engine == null) return;
        var model = Engine.Toolbar;
        if (_shown != null && SameState(_shown, model)) return;
        _shown = model;
        Children.Clear();
        Visibility = model.IsEmpty ? Visibility.Collapsed : Visibility.Visible;
        AddSection(model.Start, 0, HorizontalAlignment.Left);
        AddSection(model.Center, 1, HorizontalAlignment.Center);
        AddSection(model.End, 2, HorizontalAlignment.Right);
    }

    /// <summary>The button of a toolbar item, null when it is not shown.</summary>
    internal ToolbarButton? ButtonOf(string name) =>
        Children.OfType<StackPanel>().SelectMany(Buttons).FirstOrDefault(b => b.Item.Name == name);

    private static IEnumerable<ToolbarButton> Buttons(Panel panel) =>
        panel.Children.OfType<UIElement>().SelectMany(c => c switch
        {
            ToolbarButton b => new[] { b },
            Panel p => Buttons(p),
            _ => Enumerable.Empty<ToolbarButton>(),
        });

    private static bool SameState(ToolbarModel a, ToolbarModel b) =>
        a.Sections.SelectMany(s => s).SelectMany(g => g.Items)
            .SequenceEqual(b.Sections.SelectMany(s => s).SelectMany(g => g.Items));

    private void AddSection(IReadOnlyList<ToolbarGroup> groups, int column, HorizontalAlignment alignment)
    {
        var section = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = alignment,
            VerticalAlignment = VerticalAlignment.Center,
        };
        for (var g = 0; g < groups.Count; g++)
        {
            var group = groups[g];
            FrameworkElement element;
            if (group.Items.Count == 1)
            {
                element = CreateItem(group.Items[0], null);
            }
            else
            {
                var panel = new StackPanel { Orientation = Orientation.Horizontal };
                for (var i = 0; i < group.Items.Count; i++)
                {
                    var button = CreateItem(group.Items[i], i == 0 ? "first" : i == group.Items.Count - 1 ? "last" : "middle");
                    if (i > 0) button.Margin = new Thickness(-1, 0, 0, 0);   // shared borders
                    panel.Children.Add(button);
                }
                element = panel;
            }
            if (g > 0) element.Margin = new Thickness(12, element.Margin.Top, element.Margin.Right, element.Margin.Bottom);
            section.Children.Add(element);
        }
        SetColumn(section, column);
        Children.Add(section);
    }

    private FrameworkElement CreateItem(ToolbarItem item, string? position)
    {
        if (item.Kind == ToolbarItemKind.Title)
        {
            var title = new TextBlock { Text = item.Text, VerticalAlignment = VerticalAlignment.Center };
            title.SetResourceReference(StyleProperty, ToolbarStyles.TitleStyleKey);
            return title;
        }
        var button = new ToolbarButton(item)
        {
            Content = item.Text,
            IsEnabled = item.IsEnabled,
            IsActive = item.IsActive,
            Name = "ec_" + Sanitize(item.Name),
            CornerRadius = position switch
            {
                "first" => new CornerRadius(4, 0, 0, 4),
                "middle" => new CornerRadius(0),
                "last" => new CornerRadius(0, 4, 4, 0),
                _ => new CornerRadius(4),
            },
        };
        if (item.Kind is ToolbarItemKind.Prev or ToolbarItemKind.Next)
        {
            button.FontSize = 18;
            button.Padding = new Thickness(12, 2, 12, 4);
        }
        if (item.IsActive) SetZIndex(button, 1);
        if (item.ToolTip != null)
        {
            button.ToolTip = item.ToolTip;
            AutomationProperties.SetName(button, item.ToolTip);
        }
        button.Click += (_, _) => Engine?.InvokeToolbarItem(item);
        return button;
    }

    // WPF names allow letters, digits and underscores only
    private static string Sanitize(string name) => new(name.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
}

/// <summary>A toolbar button: its item, its pressed state (a view button of the current view) and its corners in a group.</summary>
public class ToolbarButton : Button
{
    /// <summary>Identifies the <see cref="IsActive"/> dependency property.</summary>
    public static readonly DependencyProperty IsActiveProperty =
        DependencyProperty.Register(nameof(IsActive), typeof(bool), typeof(ToolbarButton), new PropertyMetadata(false));

    /// <summary>Identifies the <see cref="CornerRadius"/> dependency property.</summary>
    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(ToolbarButton), new PropertyMetadata(new CornerRadius(4)));

    static ToolbarButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ToolbarButton), new FrameworkPropertyMetadata(typeof(ToolbarButton)));
    }

    internal ToolbarButton(ToolbarItem item) => Item = item;

    /// <summary>The toolbar item the button shows and invokes.</summary>
    public ToolbarItem Item { get; }

    /// <summary>Whether the button is shown pressed: the view button of the current view.</summary>
    public bool IsActive { get => (bool)GetValue(IsActiveProperty); set => SetValue(IsActiveProperty, value); }

    /// <summary>The radii of the button's corners, in device-independent pixels: 4 by default, 0 on the sides joined to a neighbor in a button group.</summary>
    public CornerRadius CornerRadius { get => (CornerRadius)GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
}

/// <summary>Resource keys of the toolbar styles in Themes/Generic.xaml.</summary>
public static class ToolbarStyles
{
    /// <summary>The style of the title text (a TextBlock).</summary>
    public static ComponentResourceKey TitleStyleKey { get; } = new(typeof(CalendarToolbar), "TitleStyle");
}
