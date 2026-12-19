using System.Collections.Generic;
using System.Linq;
using Microsoft.Windows.Design.Interaction;
using Microsoft.Windows.Design.Model;

namespace CalendarUI.Wpf.Design;

/// <summary>
/// The "Calendar" context menu of a selected EventCalendar in the WPF designer (the counterpart of the WinForms smart tag):
/// View and Theme write the XAML; Previous / Next / Today move the shown dates for previewing.
/// </summary>
public sealed class EventCalendarContextMenu : PrimarySelectionContextMenuProvider
{
    /// <summary>Build the menu from <c>DesignActions.All</c>: one submenu per group, with a check mark on the current view and theme.</summary>
    public EventCalendarContextMenu()
    {
        var checkable = new List<(MenuAction Item, DesignAction Action)>();
        var calendar = new MenuGroup("CalendarUI.Calendar", "Calendar") { HasDropDown = true };
        foreach (var group in DesignActions.All.GroupBy(a => a.Group))
        {
            var sub = new MenuGroup("CalendarUI." + group.Key, group.Key) { HasDropDown = true };
            foreach (var action in group)
            {
                var item = new MenuAction(action.Text) { Checkable = action.IsChecked != null };
                item.Execute += (_, e) =>
                {
                    if (e.Selection.PrimarySelection is { } model) action.Execute(new ModelItemTarget(model));
                };
                if (action.IsChecked != null) checkable.Add((item, action));
                sub.Items.Add(item);
            }
            calendar.Items.Add(sub);
        }
        Items.Add(calendar);
        UpdateItemStatus += (_, e) =>
        {
            if (e.Selection.PrimarySelection is not { } model) return;
            var target = new ModelItemTarget(model);
            foreach (var (item, action) in checkable) item.Checked = action.IsChecked!(target);
        };
    }

    /// <summary>A ModelItem (the element in the XAML) as a design target.</summary>
    private sealed class ModelItemTarget : IDesignTarget
    {
        private readonly ModelItem _item;

        public ModelItemTarget(ModelItem item) => _item = item;

        public object? GetValue(string property) => _item.Properties[property].ComputedValue;

        public void SetValue(string property, object? value)
        {
            using var scope = _item.BeginEdit("Set " + property);
            _item.Properties[property].SetValue(value);
            scope.Complete();
        }

        public EventCalendar? Live => _item.View?.PlatformObject as EventCalendar;
    }
}
