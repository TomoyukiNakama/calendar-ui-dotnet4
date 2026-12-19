using System;
using System.ComponentModel;
using System.Drawing;

namespace CalendarUI.WinForms;

// Options exposed as properties for the Windows Forms designer (docs/spec/09-designer.md §2).
// Each property reads and writes the engine option of the same name; options without a property are set
// through Engine / Options in code.
public partial class EventCalendarControl
{
    private const string TimeGridCategory = "Calendar Time Grid";
    private const string InteractionCategory = "Calendar Interaction";
    private const string AppearanceCategory = "Calendar Appearance";

    // --- time grid

    /// <summary>Show the all-day row (option allDaySlot).</summary>
    [Category(TimeGridCategory), DefaultValue(true), Description("Show the all-day row (option allDaySlot).")]
    public bool AllDaySlot
    {
        get => Engine.GetOption(CalendarOptionKeys.AllDaySlot);
        set => Engine.SetOption(CalendarOptionKeys.AllDaySlot, value);
    }

    /// <summary>The length of a time slot (option slotDuration).</summary>
    [Category(TimeGridCategory), DefaultValue(typeof(TimeSpan), "00:30:00"), Description("The length of a time slot (option slotDuration).")]
    public TimeSpan SlotDuration
    {
        get => ToTimeSpan(Engine.GetOption(CalendarOptionKeys.SlotDuration));
        set => Engine.SetOption(CalendarOptionKeys.SlotDuration, value);
    }

    /// <summary>The height of a time slot in pixels at 96 DPI (option slotHeight).</summary>
    [Category(TimeGridCategory), DefaultValue(24d), Description("The height of a time slot in pixels at 96 DPI (option slotHeight).")]
    public double SlotHeight
    {
        get => Engine.GetOption(CalendarOptionKeys.SlotHeight);
        set => Engine.SetOption(CalendarOptionKeys.SlotHeight, value);
    }

    /// <summary>The width of a time slot in the timeline views, in pixels at 96 DPI (option slotWidth).</summary>
    [Category("Calendar Timeline"), DefaultValue(32d), Description("The width of a time slot in the timeline views, in pixels at 96 DPI (option slotWidth).")]
    public double SlotWidth
    {
        get => Engine.GetOption(CalendarOptionKeys.SlotWidth);
        set => Engine.SetOption(CalendarOptionKeys.SlotWidth, value);
    }

    /// <summary>The first time shown (option slotMinTime).</summary>
    [Category(TimeGridCategory), DefaultValue(typeof(TimeSpan), "00:00:00"), Description("The first time shown (option slotMinTime).")]
    public TimeSpan SlotMinTime
    {
        get => ToTimeSpan(Engine.GetOption(CalendarOptionKeys.SlotMinTime));
        set => Engine.SetOption(CalendarOptionKeys.SlotMinTime, value);
    }

    /// <summary>The last time shown (option slotMaxTime); may exceed 24 hours.</summary>
    [Category(TimeGridCategory), DefaultValue(typeof(TimeSpan), "1.00:00:00"), Description("The last time shown (option slotMaxTime); may exceed 24 hours.")]
    public TimeSpan SlotMaxTime
    {
        get => ToTimeSpan(Engine.GetOption(CalendarOptionKeys.SlotMaxTime));
        set => Engine.SetOption(CalendarOptionKeys.SlotMaxTime, value);
    }

    /// <summary>The time scrolled to when a view opens (option scrollTime).</summary>
    [Category(TimeGridCategory), DefaultValue(typeof(TimeSpan), "06:00:00"), Description("The time scrolled to when a view opens (option scrollTime).")]
    public TimeSpan ScrollTime
    {
        get => ToTimeSpan(Engine.GetOption(CalendarOptionKeys.ScrollTime));
        set => Engine.SetOption(CalendarOptionKeys.ScrollTime, value);
    }

    /// <summary>Draw a line at the current time (option nowIndicator).</summary>
    [Category(TimeGridCategory), DefaultValue(false), Description("Draw a line at the current time (option nowIndicator).")]
    public bool NowIndicator
    {
        get => Engine.GetOption(CalendarOptionKeys.NowIndicator);
        set => Engine.SetOption(CalendarOptionKeys.NowIndicator, value);
    }

    /// <summary>Let timed events overlap each other (option slotEventOverlap).</summary>
    [Category(TimeGridCategory), DefaultValue(true), Description("Let timed events overlap each other (option slotEventOverlap).")]
    public bool SlotEventOverlap
    {
        get => Engine.GetOption(CalendarOptionKeys.SlotEventOverlap);
        set => Engine.SetOption(CalendarOptionKeys.SlotEventOverlap, value);
    }

    /// <summary>The text of the all-day row label (option allDayContent); empty means the default.</summary>
    [Category(TimeGridCategory), DefaultValue(null), Description("The text of the all-day row label (option allDayContent); empty means the default.")]
    public string? AllDayContent
    {
        get => Engine.GetOption(CalendarOptionKeys.AllDayContent);
        set => Engine.SetOption(CalendarOptionKeys.AllDayContent, string.IsNullOrEmpty(value) ? null : value);
    }

    // --- interaction

    /// <summary>Events can be dragged and resized (option editable).</summary>
    [Category(InteractionCategory), DefaultValue(false), Description("Events can be dragged and resized (option editable).")]
    public bool Editable
    {
        get => Engine.GetOption(CalendarOptionKeys.Editable);
        set => Engine.SetOption(CalendarOptionKeys.Editable, value);
    }

    /// <summary>Events can be resized from their start too (option eventResizableFromStart).</summary>
    [Category(InteractionCategory), DefaultValue(false), Description("Events can be resized from their start too (option eventResizableFromStart).")]
    public bool EventResizableFromStart
    {
        get => Engine.GetOption(CalendarOptionKeys.EventResizableFromStart);
        set => Engine.SetOption(CalendarOptionKeys.EventResizableFromStart, value);
    }

    /// <summary>Days and times can be selected by dragging (option selectable).</summary>
    [Category(InteractionCategory), DefaultValue(false), Description("Days and times can be selected by dragging (option selectable).")]
    public bool Selectable
    {
        get => Engine.GetOption(CalendarOptionKeys.Selectable);
        set => Engine.SetOption(CalendarOptionKeys.Selectable, value);
    }

    /// <summary>Clear the selection on a click elsewhere in the calendar (option unselectAuto).</summary>
    [Category(InteractionCategory), DefaultValue(true), Description("Clear the selection on a click elsewhere in the calendar (option unselectAuto).")]
    public bool UnselectAuto
    {
        get => Engine.GetOption(CalendarOptionKeys.UnselectAuto);
        set => Engine.SetOption(CalendarOptionKeys.UnselectAuto, value);
    }

    /// <summary>Scroll when dragging near the edge (option dragScroll).</summary>
    [Category(InteractionCategory), DefaultValue(true), Description("Scroll when dragging near the edge (option dragScroll).")]
    public bool DragScroll
    {
        get => Engine.GetOption(CalendarOptionKeys.DragScroll);
        set => Engine.SetOption(CalendarOptionKeys.DragScroll, value);
    }

    /// <summary>Show a pointer event under the mouse in time grids (option pointer).</summary>
    [Category(InteractionCategory), DefaultValue(false), Description("Show a pointer event under the mouse in time grids (option pointer).")]
    public bool Pointer
    {
        get => Engine.GetOption(CalendarOptionKeys.Pointer);
        set => Engine.SetOption(CalendarOptionKeys.Pointer, value);
    }

    /// <summary>In resource time grids, show the dates above the resources (option datesAboveResources).</summary>
    [Category("Calendar Resources"), DefaultValue(false), Description("In resource time grids, show the dates above the resources (option datesAboveResources).")]
    public bool DatesAboveResources
    {
        get => Engine.GetOption(CalendarOptionKeys.DatesAboveResources);
        set => Engine.SetOption(CalendarOptionKeys.DatesAboveResources, value);
    }

    /// <summary>Hide the events that belong to none of the resources (option filterEventsWithResources).</summary>
    [Category("Calendar Resources"), DefaultValue(false), Description("Hide the events that belong to none of the resources (option filterEventsWithResources).")]
    public bool FilterEventsWithResources
    {
        get => Engine.GetOption(CalendarOptionKeys.FilterEventsWithResources);
        set => Engine.SetOption(CalendarOptionKeys.FilterEventsWithResources, value);
    }

    /// <summary>In resource views, hide the resources without events (option filterResourcesWithEvents).</summary>
    [Category("Calendar Resources"), DefaultValue(false), Description("In resource views, hide the resources without events (option filterResourcesWithEvents).")]
    public bool FilterResourcesWithEvents
    {
        get => Engine.GetOption(CalendarOptionKeys.FilterResourcesWithEvents);
        set => Engine.SetOption(CalendarOptionKeys.FilterResourcesWithEvents, value);
    }

    /// <summary>In resource timelines, show the children of resources with children at first; a resource's own Expanded wins (option resourcesInitiallyExpanded).</summary>
    [Category("Calendar Resources"), DefaultValue(true), Description("In resource timelines, show the children of resources with children at first; a resource's own Expanded wins (option resourcesInitiallyExpanded).")]
    public bool ResourcesInitiallyExpanded
    {
        get => Engine.GetOption(CalendarOptionKeys.ResourcesInitiallyExpanded);
        set => Engine.SetOption(CalendarOptionKeys.ResourcesInitiallyExpanded, value);
    }

    // --- appearance

    /// <summary>The default background and border color of events (option eventColor).</summary>
    [Category(AppearanceCategory), DefaultValue(typeof(Color), ""), Description("The default background and border color of events (option eventColor).")]
    public Color EventColor
    {
        get => ColorOption(CalendarOptionKeys.EventColor);
        set => SetColorOption(CalendarOptionKeys.EventColor, value);
    }

    /// <summary>The default text color of events (option eventTextColor).</summary>
    [Category(AppearanceCategory), DefaultValue(typeof(Color), ""), Description("The default text color of events (option eventTextColor).")]
    public Color EventTextColor
    {
        get => ColorOption(CalendarOptionKeys.EventTextColor);
        set => SetColorOption(CalendarOptionKeys.EventTextColor, value);
    }

    /// <summary>The color of the selected range (option selectBackgroundColor).</summary>
    [Category(AppearanceCategory), DefaultValue(typeof(Color), ""), Description("The color of the selected range (option selectBackgroundColor).")]
    public Color SelectBackgroundColor
    {
        get => ColorOption(CalendarOptionKeys.SelectBackgroundColor);
        set => SetColorOption(CalendarOptionKeys.SelectBackgroundColor, value);
    }

    /// <summary>The text of list views without events (option noEventsContent); empty means the default.</summary>
    [Category(AppearanceCategory), DefaultValue(null), Description("The text of list views without events (option noEventsContent); empty means the default.")]
    public string? NoEventsContent
    {
        get => Engine.GetOption(CalendarOptionKeys.NoEventsContent);
        set => Engine.SetOption(CalendarOptionKeys.NoEventsContent, string.IsNullOrEmpty(value) ? null : value);
    }

    private static TimeSpan ToTimeSpan(CalendarDuration d) => TimeSpan.FromSeconds(d.Days * 86400L + d.Seconds);

    private Color ColorOption(CalendarOption<string?> option)
    {
        var text = Engine.GetOption(option);
        if (string.IsNullOrEmpty(text)) return Color.Empty;
        try
        {
            return ColorTranslator.FromHtml(text);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            return Color.Empty;
        }
    }

    // Colors are stored as the reference does, as CSS "#RRGGBB" text; Color.Empty clears the option.
    private void SetColorOption(CalendarOption<string?> option, Color value) =>
        Engine.SetOption(option, value.IsEmpty ? null : $"#{value.R:X2}{value.G:X2}{value.B:X2}");
}
