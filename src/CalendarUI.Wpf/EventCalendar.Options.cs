using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace CalendarUI.Wpf;

// Options as dependency properties, so that they can be set in XAML, styles, bindings and the designer
// (docs/spec/09-designer.md §3, docs/spec/10-wpf.md). Each property writes the engine option of the same name when it
// changes; the defaults are the option defaults. Colors are CSS text ("#3788D8", "red") as in the reference options.
public partial class EventCalendar
{
    /// <summary>Identifies the <see cref="AllDaySlot"/> dependency property.</summary>
    public static readonly DependencyProperty AllDaySlotProperty = DependencyProperty.Register(
        nameof(AllDaySlot), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.AllDaySlot.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="SlotDuration"/> dependency property.</summary>
    public static readonly DependencyProperty SlotDurationProperty = DependencyProperty.Register(
        nameof(SlotDuration), typeof(TimeSpan), typeof(EventCalendar), new PropertyMetadata(ToTimeSpan(CalendarOptionKeys.SlotDuration.DefaultValue), OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="SlotHeight"/> dependency property.</summary>
    public static readonly DependencyProperty SlotHeightProperty = DependencyProperty.Register(
        nameof(SlotHeight), typeof(double), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.SlotHeight.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="SlotWidth"/> dependency property.</summary>
    public static readonly DependencyProperty SlotWidthProperty = DependencyProperty.Register(
        nameof(SlotWidth), typeof(double), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.SlotWidth.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="SlotMinTime"/> dependency property.</summary>
    public static readonly DependencyProperty SlotMinTimeProperty = DependencyProperty.Register(
        nameof(SlotMinTime), typeof(TimeSpan), typeof(EventCalendar), new PropertyMetadata(ToTimeSpan(CalendarOptionKeys.SlotMinTime.DefaultValue), OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="SlotMaxTime"/> dependency property.</summary>
    public static readonly DependencyProperty SlotMaxTimeProperty = DependencyProperty.Register(
        nameof(SlotMaxTime), typeof(TimeSpan), typeof(EventCalendar), new PropertyMetadata(ToTimeSpan(CalendarOptionKeys.SlotMaxTime.DefaultValue), OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="ScrollTime"/> dependency property.</summary>
    public static readonly DependencyProperty ScrollTimeProperty = DependencyProperty.Register(
        nameof(ScrollTime), typeof(TimeSpan), typeof(EventCalendar), new PropertyMetadata(ToTimeSpan(CalendarOptionKeys.ScrollTime.DefaultValue), OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="NowIndicator"/> dependency property.</summary>
    public static readonly DependencyProperty NowIndicatorProperty = DependencyProperty.Register(
        nameof(NowIndicator), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.NowIndicator.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="SlotEventOverlap"/> dependency property.</summary>
    public static readonly DependencyProperty SlotEventOverlapProperty = DependencyProperty.Register(
        nameof(SlotEventOverlap), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.SlotEventOverlap.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="AllDayContent"/> dependency property.</summary>
    public static readonly DependencyProperty AllDayContentProperty = DependencyProperty.Register(
        nameof(AllDayContent), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.AllDayContent.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="Editable"/> dependency property.</summary>
    public static readonly DependencyProperty EditableProperty = DependencyProperty.Register(
        nameof(Editable), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.Editable.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="EventResizableFromStart"/> dependency property.</summary>
    public static readonly DependencyProperty EventResizableFromStartProperty = DependencyProperty.Register(
        nameof(EventResizableFromStart), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.EventResizableFromStart.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="Selectable"/> dependency property.</summary>
    public static readonly DependencyProperty SelectableProperty = DependencyProperty.Register(
        nameof(Selectable), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.Selectable.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="UnselectAuto"/> dependency property.</summary>
    public static readonly DependencyProperty UnselectAutoProperty = DependencyProperty.Register(
        nameof(UnselectAuto), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.UnselectAuto.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="DragScroll"/> dependency property.</summary>
    public static readonly DependencyProperty DragScrollProperty = DependencyProperty.Register(
        nameof(DragScroll), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.DragScroll.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="Pointer"/> dependency property.</summary>
    public static readonly DependencyProperty PointerProperty = DependencyProperty.Register(
        nameof(Pointer), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.Pointer.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="EventColor"/> dependency property.</summary>
    public static readonly DependencyProperty EventColorProperty = DependencyProperty.Register(
        nameof(EventColor), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.EventColor.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="EventTextColor"/> dependency property.</summary>
    public static readonly DependencyProperty EventTextColorProperty = DependencyProperty.Register(
        nameof(EventTextColor), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.EventTextColor.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="SelectBackgroundColor"/> dependency property.</summary>
    public static readonly DependencyProperty SelectBackgroundColorProperty = DependencyProperty.Register(
        nameof(SelectBackgroundColor), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.SelectBackgroundColor.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="NoEventsContent"/> dependency property.</summary>
    public static readonly DependencyProperty NoEventsContentProperty = DependencyProperty.Register(
        nameof(NoEventsContent), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.NoEventsContent.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="DatesAboveResources"/> dependency property.</summary>
    public static readonly DependencyProperty DatesAboveResourcesProperty = DependencyProperty.Register(
        nameof(DatesAboveResources), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.DatesAboveResources.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="FilterEventsWithResources"/> dependency property.</summary>
    public static readonly DependencyProperty FilterEventsWithResourcesProperty = DependencyProperty.Register(
        nameof(FilterEventsWithResources), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.FilterEventsWithResources.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="ResourcesInitiallyExpanded"/> dependency property.</summary>
    public static readonly DependencyProperty ResourcesInitiallyExpandedProperty = DependencyProperty.Register(
        nameof(ResourcesInitiallyExpanded), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.ResourcesInitiallyExpanded.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="FilterResourcesWithEvents"/> dependency property.</summary>
    public static readonly DependencyProperty FilterResourcesWithEventsProperty = DependencyProperty.Register(
        nameof(FilterResourcesWithEvents), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.FilterResourcesWithEvents.DefaultValue, OnOptionPropertyChanged));

    /// <summary>In resource time grids, show the dates above the resources (option datesAboveResources).</summary>
    [Category("Calendar Resources"), Description("In resource time grids, show the dates above the resources (option datesAboveResources).")]
    public bool DatesAboveResources { get => (bool)GetValue(DatesAboveResourcesProperty); set => SetValue(DatesAboveResourcesProperty, value); }

    /// <summary>Hide the events that belong to none of the resources (option filterEventsWithResources).</summary>
    [Category("Calendar Resources"), Description("Hide the events that belong to none of the resources (option filterEventsWithResources).")]
    public bool FilterEventsWithResources { get => (bool)GetValue(FilterEventsWithResourcesProperty); set => SetValue(FilterEventsWithResourcesProperty, value); }

    /// <summary>In resource views, hide the resources without events (option filterResourcesWithEvents).</summary>
    [Category("Calendar Resources"), Description("In resource views, hide the resources without events (option filterResourcesWithEvents).")]
    public bool FilterResourcesWithEvents { get => (bool)GetValue(FilterResourcesWithEventsProperty); set => SetValue(FilterResourcesWithEventsProperty, value); }

    /// <summary>In resource timelines, show the children of resources with children at first; a resource's own Expanded wins (option resourcesInitiallyExpanded).</summary>
    [Category("Calendar Resources"), Description("In resource timelines, show the children of resources with children at first; a resource's own Expanded wins (option resourcesInitiallyExpanded).")]
    public bool ResourcesInitiallyExpanded { get => (bool)GetValue(ResourcesInitiallyExpandedProperty); set => SetValue(ResourcesInitiallyExpandedProperty, value); }

    /// <summary>Show the all-day row (option allDaySlot).</summary>
    [Category("Calendar Time Grid"), Description("Show the all-day row (option allDaySlot).")]
    public bool AllDaySlot { get => (bool)GetValue(AllDaySlotProperty); set => SetValue(AllDaySlotProperty, value); }

    /// <summary>The length of a time slot (option slotDuration).</summary>
    [Category("Calendar Time Grid"), Description("The length of a time slot (option slotDuration).")]
    public TimeSpan SlotDuration { get => (TimeSpan)GetValue(SlotDurationProperty); set => SetValue(SlotDurationProperty, value); }

    /// <summary>The height of a time slot in pixels at 96 DPI (option slotHeight).</summary>
    [Category("Calendar Time Grid"), Description("The height of a time slot in pixels at 96 DPI (option slotHeight).")]
    public double SlotHeight { get => (double)GetValue(SlotHeightProperty); set => SetValue(SlotHeightProperty, value); }

    /// <summary>The width of a time slot in the timeline views, in pixels at 96 DPI (option slotWidth).</summary>
    [Category("Calendar Timeline"), Description("The width of a time slot in the timeline views, in pixels at 96 DPI (option slotWidth).")]
    public double SlotWidth { get => (double)GetValue(SlotWidthProperty); set => SetValue(SlotWidthProperty, value); }

    /// <summary>The first time shown (option slotMinTime).</summary>
    [Category("Calendar Time Grid"), Description("The first time shown (option slotMinTime).")]
    public TimeSpan SlotMinTime { get => (TimeSpan)GetValue(SlotMinTimeProperty); set => SetValue(SlotMinTimeProperty, value); }

    /// <summary>The last time shown (option slotMaxTime); may exceed 24 hours.</summary>
    [Category("Calendar Time Grid"), Description("The last time shown (option slotMaxTime); may exceed 24 hours.")]
    public TimeSpan SlotMaxTime { get => (TimeSpan)GetValue(SlotMaxTimeProperty); set => SetValue(SlotMaxTimeProperty, value); }

    /// <summary>The time scrolled to when a view opens (option scrollTime).</summary>
    [Category("Calendar Time Grid"), Description("The time scrolled to when a view opens (option scrollTime).")]
    public TimeSpan ScrollTime { get => (TimeSpan)GetValue(ScrollTimeProperty); set => SetValue(ScrollTimeProperty, value); }

    /// <summary>Draw a line at the current time (option nowIndicator).</summary>
    [Category("Calendar Time Grid"), Description("Draw a line at the current time (option nowIndicator).")]
    public bool NowIndicator { get => (bool)GetValue(NowIndicatorProperty); set => SetValue(NowIndicatorProperty, value); }

    /// <summary>Let timed events overlap each other (option slotEventOverlap).</summary>
    [Category("Calendar Time Grid"), Description("Let timed events overlap each other (option slotEventOverlap).")]
    public bool SlotEventOverlap { get => (bool)GetValue(SlotEventOverlapProperty); set => SetValue(SlotEventOverlapProperty, value); }

    /// <summary>The text of the all-day row label (option allDayContent); empty means the default.</summary>
    [Category("Calendar Time Grid"), Description("The text of the all-day row label (option allDayContent); empty means the default.")]
    public string? AllDayContent { get => (string?)GetValue(AllDayContentProperty); set => SetValue(AllDayContentProperty, value); }

    /// <summary>Events can be dragged and resized (option editable).</summary>
    [Category("Calendar Interaction"), Description("Events can be dragged and resized (option editable).")]
    public bool Editable { get => (bool)GetValue(EditableProperty); set => SetValue(EditableProperty, value); }

    /// <summary>Events can be resized from their start too (option eventResizableFromStart).</summary>
    [Category("Calendar Interaction"), Description("Events can be resized from their start too (option eventResizableFromStart).")]
    public bool EventResizableFromStart { get => (bool)GetValue(EventResizableFromStartProperty); set => SetValue(EventResizableFromStartProperty, value); }

    /// <summary>Days and times can be selected by dragging (option selectable).</summary>
    [Category("Calendar Interaction"), Description("Days and times can be selected by dragging (option selectable).")]
    public bool Selectable { get => (bool)GetValue(SelectableProperty); set => SetValue(SelectableProperty, value); }

    /// <summary>Clear the selection on a click elsewhere in the calendar (option unselectAuto).</summary>
    [Category("Calendar Interaction"), Description("Clear the selection on a click elsewhere in the calendar (option unselectAuto).")]
    public bool UnselectAuto { get => (bool)GetValue(UnselectAutoProperty); set => SetValue(UnselectAutoProperty, value); }

    /// <summary>Scroll when dragging near the edge (option dragScroll).</summary>
    [Category("Calendar Interaction"), Description("Scroll when dragging near the edge (option dragScroll).")]
    public bool DragScroll { get => (bool)GetValue(DragScrollProperty); set => SetValue(DragScrollProperty, value); }

    /// <summary>Show a pointer event under the mouse in time grids (option pointer).</summary>
    [Category("Calendar Interaction"), Description("Show a pointer event under the mouse in time grids (option pointer).")]
    public bool Pointer { get => (bool)GetValue(PointerProperty); set => SetValue(PointerProperty, value); }

    /// <summary>The default background and border color of events (option eventColor), as CSS text: #3788D8 or red.</summary>
    [Category("Calendar Appearance"), Description("The default background and border color of events (option eventColor), as CSS text: #3788D8 or red.")]
    public string? EventColor { get => (string?)GetValue(EventColorProperty); set => SetValue(EventColorProperty, value); }

    /// <summary>The default text color of events (option eventTextColor), as CSS text.</summary>
    [Category("Calendar Appearance"), Description("The default text color of events (option eventTextColor), as CSS text.")]
    public string? EventTextColor { get => (string?)GetValue(EventTextColorProperty); set => SetValue(EventTextColorProperty, value); }

    /// <summary>The color of the selected range (option selectBackgroundColor), as CSS text.</summary>
    [Category("Calendar Appearance"), Description("The color of the selected range (option selectBackgroundColor), as CSS text.")]
    public string? SelectBackgroundColor { get => (string?)GetValue(SelectBackgroundColorProperty); set => SetValue(SelectBackgroundColorProperty, value); }

    /// <summary>The text of list views without events (option noEventsContent); empty means the default.</summary>
    [Category("Calendar Appearance"), Description("The text of list views without events (option noEventsContent); empty means the default.")]
    public string? NoEventsContent { get => (string?)GetValue(NoEventsContentProperty); set => SetValue(NoEventsContentProperty, value); }

    private static Dictionary<DependencyProperty, Action<EventCalendar>>? s_optionSetters;

    private static Dictionary<DependencyProperty, Action<EventCalendar>> OptionSetters => s_optionSetters ??= CreateOptionSetters();

    private static Dictionary<DependencyProperty, Action<EventCalendar>> CreateOptionSetters()
    {
        var setters = new Dictionary<DependencyProperty, Action<EventCalendar>>();

        void Option<T>(DependencyProperty property, CalendarOption<T> option) =>
            setters.Add(property, c => c.Engine.SetOption(option, (T)c.GetValue(property)));

        void Time(DependencyProperty property, CalendarOption<CalendarDuration> option) =>
            setters.Add(property, c => c.Engine.SetOption(option, CalendarDuration.FromTimeSpan((TimeSpan)c.GetValue(property))));

        // An empty text means the option default (null).
        void Text(DependencyProperty property, CalendarOption<string?> option) =>
            setters.Add(property, c =>
            {
                var value = (string?)c.GetValue(property);
                c.Engine.SetOption(option, string.IsNullOrEmpty(value) ? null : value);
            });

        Option(AllDaySlotProperty, CalendarOptionKeys.AllDaySlot);
        Time(SlotDurationProperty, CalendarOptionKeys.SlotDuration);
        Option(SlotHeightProperty, CalendarOptionKeys.SlotHeight);
        Option(SlotWidthProperty, CalendarOptionKeys.SlotWidth);
        Time(SlotMinTimeProperty, CalendarOptionKeys.SlotMinTime);
        Time(SlotMaxTimeProperty, CalendarOptionKeys.SlotMaxTime);
        Time(ScrollTimeProperty, CalendarOptionKeys.ScrollTime);
        Option(NowIndicatorProperty, CalendarOptionKeys.NowIndicator);
        Option(SlotEventOverlapProperty, CalendarOptionKeys.SlotEventOverlap);
        Text(AllDayContentProperty, CalendarOptionKeys.AllDayContent);
        Option(EditableProperty, CalendarOptionKeys.Editable);
        Option(EventResizableFromStartProperty, CalendarOptionKeys.EventResizableFromStart);
        Option(SelectableProperty, CalendarOptionKeys.Selectable);
        Option(UnselectAutoProperty, CalendarOptionKeys.UnselectAuto);
        Option(DragScrollProperty, CalendarOptionKeys.DragScroll);
        Option(PointerProperty, CalendarOptionKeys.Pointer);
        Text(EventColorProperty, CalendarOptionKeys.EventColor);
        Text(EventTextColorProperty, CalendarOptionKeys.EventTextColor);
        Text(SelectBackgroundColorProperty, CalendarOptionKeys.SelectBackgroundColor);
        Text(NoEventsContentProperty, CalendarOptionKeys.NoEventsContent);
        Option(DatesAboveResourcesProperty, CalendarOptionKeys.DatesAboveResources);
        Option(FilterEventsWithResourcesProperty, CalendarOptionKeys.FilterEventsWithResources);
        Option(FilterResourcesWithEventsProperty, CalendarOptionKeys.FilterResourcesWithEvents);
        Option(ResourcesInitiallyExpandedProperty, CalendarOptionKeys.ResourcesInitiallyExpanded);
        return setters;
    }

    private static TimeSpan ToTimeSpan(CalendarDuration d) => TimeSpan.FromSeconds(d.Days * 86400L + d.Seconds);
}
