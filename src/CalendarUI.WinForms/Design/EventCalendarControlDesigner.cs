using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms.Design;

namespace CalendarUI.WinForms.Design;

/// <summary>
/// The Windows Forms designer of <see cref="EventCalendarControl"/> (docs/spec/09-designer.md §2):
/// <list type="bullet">
/// <item>the toolbar buttons work on the design surface: view buttons change <see cref="EventCalendarControl.View"/>
/// (saved, undoable), prev / next / today move the shown dates for previewing only;</item>
/// <item>a smart tag with the main options and the navigation;</item>
/// <item>the verbs Previous, Next and Today in the context menu.</item>
/// </list>
/// </summary>
public class EventCalendarControlDesigner : ControlDesigner
{
    private DesignerActionListCollection? _actionLists;
    private DesignerVerbCollection? _verbs;

    private EventCalendarControl Calendar => (EventCalendarControl)Control;

    /// <inheritdoc/>
    public override void Initialize(IComponent component)
    {
        base.Initialize(component);
        Calendar.ToolbarItemInvoking = OnToolbarItemInvoking;
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing && Control is EventCalendarControl calendar) calendar.ToolbarItemInvoking = null;
        base.Dispose(disposing);
    }

    /// <inheritdoc/>
    public override DesignerActionListCollection ActionLists =>
        _actionLists ??= new DesignerActionListCollection { new EventCalendarActionList(this) };

    /// <inheritdoc/>
    public override DesignerVerbCollection Verbs =>
        _verbs ??= new DesignerVerbCollection
        {
            new DesignerVerb("Previous", (_, _) => Calendar.Prev()),
            new DesignerVerb("Next", (_, _) => Calendar.Next()),
            new DesignerVerb("Today", (_, _) => Calendar.GotoToday()),
        };

    /// <summary>Mouse input over an enabled toolbar button goes to the control; elsewhere it selects and moves the control.</summary>
    protected override bool GetHitTest(Point point)
    {
        if (Control == null || Control.IsDisposed) return false;
        var item = Calendar.ToolbarItemAt(Control.PointToClient(point));
        return item is { IsEnabled: true } && item.Kind != ToolbarItemKind.Title;
    }

    private bool OnToolbarItemInvoking(ToolbarItem item)
    {
        if (item.Kind != ToolbarItemKind.View) return false;
        SetProperty(nameof(EventCalendarControl.View), item.Name);
        return true;
    }

    /// <summary>Set a property through its descriptor, so that the designer saves the change and can undo it.</summary>
    internal void SetProperty(string name, object? value)
    {
        var property = TypeDescriptor.GetProperties(Component)[name]
            ?? throw new ArgumentException($"No property {name}.", nameof(name));
        property.SetValue(Component, value);
    }

    internal object? GetProperty(string name) => TypeDescriptor.GetProperties(Component)[name]?.GetValue(Component);

    internal EventCalendarControl Target => Calendar;
}

/// <summary>The smart tag of <see cref="EventCalendarControl"/>.</summary>
public class EventCalendarActionList : DesignerActionList
{
    private readonly EventCalendarControlDesigner _designer;

    /// <summary>Create the smart tag for the control of the designer; it opens by itself when the control is added to a form.</summary>
    public EventCalendarActionList(EventCalendarControlDesigner designer)
        : base(designer.Component)
    {
        _designer = designer;
        AutoShow = true;
    }

    /// <summary>The view shown (option view); set through the designer, so the change is saved and can be undone.</summary>
    [TypeConverter(typeof(ViewNameConverter))]
    public string View
    {
        get => (string)_designer.GetProperty(nameof(View))!;
        set => _designer.SetProperty(nameof(View), value);
    }

    /// <summary>The first day of the week (option firstDay); set through the designer, so the change is saved and can be undone.</summary>
    public DayOfWeek FirstDay
    {
        get => (DayOfWeek)_designer.GetProperty(nameof(FirstDay))!;
        set => _designer.SetProperty(nameof(FirstDay), value);
    }

    /// <summary>The colors, Light or Dark; set through the designer, so the change is saved and can be undone.</summary>
    public CalendarTheme CalendarTheme
    {
        get => (CalendarTheme)_designer.GetProperty(nameof(CalendarTheme))!;
        set => _designer.SetProperty(nameof(CalendarTheme), value);
    }

    /// <summary>Events can be dragged and resized (option editable); set through the designer, so the change is saved and can be undone.</summary>
    public bool Editable
    {
        get => (bool)_designer.GetProperty(nameof(Editable))!;
        set => _designer.SetProperty(nameof(Editable), value);
    }

    /// <summary>Days and times can be selected by dragging (option selectable); set through the designer, so the change is saved and can be undone.</summary>
    public bool Selectable
    {
        get => (bool)_designer.GetProperty(nameof(Selectable))!;
        set => _designer.SetProperty(nameof(Selectable), value);
    }

    /// <summary>Show the previous dates on the design surface; a preview that is not saved.</summary>
    public void Previous() => _designer.Target.Prev();

    /// <summary>Show the next dates on the design surface; a preview that is not saved.</summary>
    public void Next() => _designer.Target.Next();

    /// <summary>Show today on the design surface; a preview that is not saved.</summary>
    public void Today() => _designer.Target.GotoToday();

    /// <inheritdoc/>
    public override DesignerActionItemCollection GetSortedActionItems() => new()
    {
        new DesignerActionHeaderItem("Calendar"),
        new DesignerActionPropertyItem(nameof(View), "View", "Calendar", "The view shown."),
        new DesignerActionPropertyItem(nameof(FirstDay), "First day", "Calendar", "The first day of the week."),
        new DesignerActionPropertyItem(nameof(CalendarTheme), "Theme", "Calendar", "Light or Dark."),
        new DesignerActionPropertyItem(nameof(Editable), "Editable", "Calendar", "Events can be dragged and resized."),
        new DesignerActionPropertyItem(nameof(Selectable), "Selectable", "Calendar", "Days and times can be selected."),
        new DesignerActionHeaderItem("Preview (not saved)"),
        new DesignerActionMethodItem(this, nameof(Previous), "Previous", "Preview (not saved)", "Show the previous dates."),
        new DesignerActionMethodItem(this, nameof(Next), "Next", "Preview (not saved)", "Show the next dates."),
        new DesignerActionMethodItem(this, nameof(Today), "Today", "Preview (not saved)", "Show today."),
    };
}
