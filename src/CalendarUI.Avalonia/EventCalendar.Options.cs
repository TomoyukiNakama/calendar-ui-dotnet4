using System;
using System.Collections.Generic;
using Avalonia;

namespace CalendarUI.Avalonia;

// Options as styled properties, so that they can be set in XAML, styles and the previewer (docs/spec/09-designer.md §3).
// Each property writes the engine option of the same name when it changes; the defaults are the option defaults.
public partial class EventCalendar
{
    // --- time grid

    /// <summary>Identifies the <see cref="AllDaySlot"/> styled property.</summary>
    public static readonly StyledProperty<bool> AllDaySlotProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(AllDaySlot), CalendarOptionKeys.AllDaySlot.DefaultValue);

    /// <summary>Identifies the <see cref="SlotDuration"/> styled property.</summary>
    public static readonly StyledProperty<TimeSpan> SlotDurationProperty =
        AvaloniaProperty.Register<EventCalendar, TimeSpan>(nameof(SlotDuration), ToTimeSpan(CalendarOptionKeys.SlotDuration.DefaultValue));

    /// <summary>Identifies the <see cref="SlotHeight"/> styled property.</summary>
    public static readonly StyledProperty<double> SlotHeightProperty =
        AvaloniaProperty.Register<EventCalendar, double>(nameof(SlotHeight), CalendarOptionKeys.SlotHeight.DefaultValue);

    /// <summary>Identifies the <see cref="SlotWidth"/> styled property.</summary>
    public static readonly StyledProperty<double> SlotWidthProperty =
        AvaloniaProperty.Register<EventCalendar, double>(nameof(SlotWidth), CalendarOptionKeys.SlotWidth.DefaultValue);

    /// <summary>Identifies the <see cref="SlotMinTime"/> styled property.</summary>
    public static readonly StyledProperty<TimeSpan> SlotMinTimeProperty =
        AvaloniaProperty.Register<EventCalendar, TimeSpan>(nameof(SlotMinTime), ToTimeSpan(CalendarOptionKeys.SlotMinTime.DefaultValue));

    /// <summary>Identifies the <see cref="SlotMaxTime"/> styled property.</summary>
    public static readonly StyledProperty<TimeSpan> SlotMaxTimeProperty =
        AvaloniaProperty.Register<EventCalendar, TimeSpan>(nameof(SlotMaxTime), ToTimeSpan(CalendarOptionKeys.SlotMaxTime.DefaultValue));

    /// <summary>Identifies the <see cref="ScrollTime"/> styled property.</summary>
    public static readonly StyledProperty<TimeSpan> ScrollTimeProperty =
        AvaloniaProperty.Register<EventCalendar, TimeSpan>(nameof(ScrollTime), ToTimeSpan(CalendarOptionKeys.ScrollTime.DefaultValue));

    /// <summary>Identifies the <see cref="NowIndicator"/> styled property.</summary>
    public static readonly StyledProperty<bool> NowIndicatorProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(NowIndicator), CalendarOptionKeys.NowIndicator.DefaultValue);

    /// <summary>Identifies the <see cref="SlotEventOverlap"/> styled property.</summary>
    public static readonly StyledProperty<bool> SlotEventOverlapProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(SlotEventOverlap), CalendarOptionKeys.SlotEventOverlap.DefaultValue);

    /// <summary>Identifies the <see cref="AllDayContent"/> styled property.</summary>
    public static readonly StyledProperty<string?> AllDayContentProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(AllDayContent), CalendarOptionKeys.AllDayContent.DefaultValue);

    // --- interaction

    /// <summary>Identifies the <see cref="Editable"/> styled property.</summary>
    public static readonly StyledProperty<bool> EditableProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(Editable), CalendarOptionKeys.Editable.DefaultValue);

    /// <summary>Identifies the <see cref="EventResizableFromStart"/> styled property.</summary>
    public static readonly StyledProperty<bool> EventResizableFromStartProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(EventResizableFromStart), CalendarOptionKeys.EventResizableFromStart.DefaultValue);

    /// <summary>Identifies the <see cref="Selectable"/> styled property.</summary>
    public static readonly StyledProperty<bool> SelectableProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(Selectable), CalendarOptionKeys.Selectable.DefaultValue);

    /// <summary>Identifies the <see cref="UnselectAuto"/> styled property.</summary>
    public static readonly StyledProperty<bool> UnselectAutoProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(UnselectAuto), CalendarOptionKeys.UnselectAuto.DefaultValue);

    /// <summary>Identifies the <see cref="DragScroll"/> styled property.</summary>
    public static readonly StyledProperty<bool> DragScrollProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(DragScroll), CalendarOptionKeys.DragScroll.DefaultValue);

    /// <summary>Identifies the <see cref="DatesAboveResources"/> styled property.</summary>
    public static readonly StyledProperty<bool> DatesAboveResourcesProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(DatesAboveResources), CalendarOptionKeys.DatesAboveResources.DefaultValue);

    /// <summary>Identifies the <see cref="FilterEventsWithResources"/> styled property.</summary>
    public static readonly StyledProperty<bool> FilterEventsWithResourcesProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(FilterEventsWithResources), CalendarOptionKeys.FilterEventsWithResources.DefaultValue);

    /// <summary>Identifies the <see cref="ResourcesInitiallyExpanded"/> styled property.</summary>
    public static readonly StyledProperty<bool> ResourcesInitiallyExpandedProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(ResourcesInitiallyExpanded), CalendarOptionKeys.ResourcesInitiallyExpanded.DefaultValue);

    /// <summary>Identifies the <see cref="FilterResourcesWithEvents"/> styled property.</summary>
    public static readonly StyledProperty<bool> FilterResourcesWithEventsProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(FilterResourcesWithEvents), CalendarOptionKeys.FilterResourcesWithEvents.DefaultValue);

    /// <summary>Identifies the <see cref="Pointer"/> styled property.</summary>
    public static readonly StyledProperty<bool> PointerProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(Pointer), CalendarOptionKeys.Pointer.DefaultValue);

    // --- appearance (colors as CSS text, e.g. "#3788D8" or "red", as the reference options)

    /// <summary>Identifies the <see cref="EventColor"/> styled property.</summary>
    public static readonly StyledProperty<string?> EventColorProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(EventColor), CalendarOptionKeys.EventColor.DefaultValue);

    /// <summary>Identifies the <see cref="EventTextColor"/> styled property.</summary>
    public static readonly StyledProperty<string?> EventTextColorProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(EventTextColor), CalendarOptionKeys.EventTextColor.DefaultValue);

    /// <summary>Identifies the <see cref="SelectBackgroundColor"/> styled property.</summary>
    public static readonly StyledProperty<string?> SelectBackgroundColorProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(SelectBackgroundColor), CalendarOptionKeys.SelectBackgroundColor.DefaultValue);

    /// <summary>Identifies the <see cref="NoEventsContent"/> styled property.</summary>
    public static readonly StyledProperty<string?> NoEventsContentProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(NoEventsContent), CalendarOptionKeys.NoEventsContent.DefaultValue);

    /// <summary>Show the all-day row (option allDaySlot).</summary>
    public bool AllDaySlot { get => GetValue(AllDaySlotProperty); set => SetValue(AllDaySlotProperty, value); }
    /// <summary>The length of a time slot (option slotDuration).</summary>
    public TimeSpan SlotDuration { get => GetValue(SlotDurationProperty); set => SetValue(SlotDurationProperty, value); }
    /// <summary>The height of a time slot in pixels at 96 DPI (option slotHeight).</summary>
    public double SlotHeight { get => GetValue(SlotHeightProperty); set => SetValue(SlotHeightProperty, value); }

    /// <summary>The width of a time slot in the timeline views, in pixels at 96 DPI (option slotWidth).</summary>
    public double SlotWidth { get => GetValue(SlotWidthProperty); set => SetValue(SlotWidthProperty, value); }

    /// <summary>The first time shown (option slotMinTime).</summary>
    public TimeSpan SlotMinTime { get => GetValue(SlotMinTimeProperty); set => SetValue(SlotMinTimeProperty, value); }
    /// <summary>The last time shown (option slotMaxTime); may exceed 24 hours.</summary>
    public TimeSpan SlotMaxTime { get => GetValue(SlotMaxTimeProperty); set => SetValue(SlotMaxTimeProperty, value); }
    /// <summary>The time scrolled to when a view opens (option scrollTime).</summary>
    public TimeSpan ScrollTime { get => GetValue(ScrollTimeProperty); set => SetValue(ScrollTimeProperty, value); }
    /// <summary>Draw a line at the current time (option nowIndicator).</summary>
    public bool NowIndicator { get => GetValue(NowIndicatorProperty); set => SetValue(NowIndicatorProperty, value); }
    /// <summary>Let timed events overlap each other (option slotEventOverlap).</summary>
    public bool SlotEventOverlap { get => GetValue(SlotEventOverlapProperty); set => SetValue(SlotEventOverlapProperty, value); }
    /// <summary>The text of the all-day row label (option allDayContent); empty means the default.</summary>
    public string? AllDayContent { get => GetValue(AllDayContentProperty); set => SetValue(AllDayContentProperty, value); }
    /// <summary>Events can be dragged and resized (option editable).</summary>
    public bool Editable { get => GetValue(EditableProperty); set => SetValue(EditableProperty, value); }
    /// <summary>Events can be resized from their start too (option eventResizableFromStart).</summary>
    public bool EventResizableFromStart { get => GetValue(EventResizableFromStartProperty); set => SetValue(EventResizableFromStartProperty, value); }
    /// <summary>Days and times can be selected by dragging (option selectable).</summary>
    public bool Selectable { get => GetValue(SelectableProperty); set => SetValue(SelectableProperty, value); }
    /// <summary>Clear the selection on a click elsewhere in the calendar (option unselectAuto).</summary>
    public bool UnselectAuto { get => GetValue(UnselectAutoProperty); set => SetValue(UnselectAutoProperty, value); }
    /// <summary>Scroll when dragging near the edge (option dragScroll).</summary>
    public bool DragScroll { get => GetValue(DragScrollProperty); set => SetValue(DragScrollProperty, value); }
    /// <summary>Show a pointer event under the mouse in time grids (option pointer).</summary>
    public bool Pointer { get => GetValue(PointerProperty); set => SetValue(PointerProperty, value); }
    /// <summary>In resource time grids, show the dates above the resources (option datesAboveResources).</summary>
    public bool DatesAboveResources { get => GetValue(DatesAboveResourcesProperty); set => SetValue(DatesAboveResourcesProperty, value); }
    /// <summary>Hide the events that belong to none of the resources (option filterEventsWithResources).</summary>
    public bool FilterEventsWithResources { get => GetValue(FilterEventsWithResourcesProperty); set => SetValue(FilterEventsWithResourcesProperty, value); }
    /// <summary>In resource views, hide the resources without events (option filterResourcesWithEvents).</summary>
    public bool FilterResourcesWithEvents { get => GetValue(FilterResourcesWithEventsProperty); set => SetValue(FilterResourcesWithEventsProperty, value); }

    /// <summary>In resource timelines, show the children of resources with children at first; a resource's own Expanded wins (option resourcesInitiallyExpanded).</summary>
    public bool ResourcesInitiallyExpanded { get => GetValue(ResourcesInitiallyExpandedProperty); set => SetValue(ResourcesInitiallyExpandedProperty, value); }
    /// <summary>The default background and border color of events (option eventColor), as CSS text: #3788D8 or red.</summary>
    public string? EventColor { get => GetValue(EventColorProperty); set => SetValue(EventColorProperty, value); }
    /// <summary>The default text color of events (option eventTextColor), as CSS text.</summary>
    public string? EventTextColor { get => GetValue(EventTextColorProperty); set => SetValue(EventTextColorProperty, value); }
    /// <summary>The color of the selected range (option selectBackgroundColor), as CSS text.</summary>
    public string? SelectBackgroundColor { get => GetValue(SelectBackgroundColorProperty); set => SetValue(SelectBackgroundColorProperty, value); }
    /// <summary>The text of list views without events (option noEventsContent); empty means the default.</summary>
    public string? NoEventsContent { get => GetValue(NoEventsContentProperty); set => SetValue(NoEventsContentProperty, value); }

    private static Dictionary<AvaloniaProperty, Action<EventCalendar>>? s_optionSetters;

    private static Dictionary<AvaloniaProperty, Action<EventCalendar>> OptionSetters => s_optionSetters ??= CreateOptionSetters();

    private static Dictionary<AvaloniaProperty, Action<EventCalendar>> CreateOptionSetters()
    {
        var setters = new Dictionary<AvaloniaProperty, Action<EventCalendar>>();

        void Option<T>(StyledProperty<T> property, CalendarOption<T> option) =>
            setters.Add(property, c => c.Engine.SetOption(option, c.GetValue(property)));

        void Time(StyledProperty<TimeSpan> property, CalendarOption<CalendarDuration> option) =>
            setters.Add(property, c => c.Engine.SetOption(option, CalendarDuration.FromTimeSpan(c.GetValue(property))));

        // An empty text means the option default (null).
        void Text(StyledProperty<string?> property, CalendarOption<string?> option) =>
            setters.Add(property, c =>
            {
                var value = c.GetValue(property);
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
