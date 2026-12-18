using System;
using System.Collections.Generic;
using Avalonia;

namespace CalendarUI.Avalonia;

// Options as styled properties, so that they can be set in XAML, styles and the previewer (docs/spec/09-designer.md §3).
// Each property writes the engine option of the same name when it changes; the defaults are the option defaults.
public partial class EventCalendar
{
    // --- time grid

    public static readonly StyledProperty<bool> AllDaySlotProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(AllDaySlot), CalendarOptionKeys.AllDaySlot.DefaultValue);

    public static readonly StyledProperty<TimeSpan> SlotDurationProperty =
        AvaloniaProperty.Register<EventCalendar, TimeSpan>(nameof(SlotDuration), ToTimeSpan(CalendarOptionKeys.SlotDuration.DefaultValue));

    public static readonly StyledProperty<double> SlotHeightProperty =
        AvaloniaProperty.Register<EventCalendar, double>(nameof(SlotHeight), CalendarOptionKeys.SlotHeight.DefaultValue);

    public static readonly StyledProperty<double> SlotWidthProperty =
        AvaloniaProperty.Register<EventCalendar, double>(nameof(SlotWidth), CalendarOptionKeys.SlotWidth.DefaultValue);

    public static readonly StyledProperty<TimeSpan> SlotMinTimeProperty =
        AvaloniaProperty.Register<EventCalendar, TimeSpan>(nameof(SlotMinTime), ToTimeSpan(CalendarOptionKeys.SlotMinTime.DefaultValue));

    public static readonly StyledProperty<TimeSpan> SlotMaxTimeProperty =
        AvaloniaProperty.Register<EventCalendar, TimeSpan>(nameof(SlotMaxTime), ToTimeSpan(CalendarOptionKeys.SlotMaxTime.DefaultValue));

    public static readonly StyledProperty<TimeSpan> ScrollTimeProperty =
        AvaloniaProperty.Register<EventCalendar, TimeSpan>(nameof(ScrollTime), ToTimeSpan(CalendarOptionKeys.ScrollTime.DefaultValue));

    public static readonly StyledProperty<bool> NowIndicatorProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(NowIndicator), CalendarOptionKeys.NowIndicator.DefaultValue);

    public static readonly StyledProperty<bool> SlotEventOverlapProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(SlotEventOverlap), CalendarOptionKeys.SlotEventOverlap.DefaultValue);

    public static readonly StyledProperty<string?> AllDayContentProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(AllDayContent), CalendarOptionKeys.AllDayContent.DefaultValue);

    // --- interaction

    public static readonly StyledProperty<bool> EditableProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(Editable), CalendarOptionKeys.Editable.DefaultValue);

    public static readonly StyledProperty<bool> EventResizableFromStartProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(EventResizableFromStart), CalendarOptionKeys.EventResizableFromStart.DefaultValue);

    public static readonly StyledProperty<bool> SelectableProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(Selectable), CalendarOptionKeys.Selectable.DefaultValue);

    public static readonly StyledProperty<bool> UnselectAutoProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(UnselectAuto), CalendarOptionKeys.UnselectAuto.DefaultValue);

    public static readonly StyledProperty<bool> DragScrollProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(DragScroll), CalendarOptionKeys.DragScroll.DefaultValue);

    public static readonly StyledProperty<bool> DatesAboveResourcesProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(DatesAboveResources), CalendarOptionKeys.DatesAboveResources.DefaultValue);

    public static readonly StyledProperty<bool> FilterEventsWithResourcesProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(FilterEventsWithResources), CalendarOptionKeys.FilterEventsWithResources.DefaultValue);

    public static readonly StyledProperty<bool> ResourcesInitiallyExpandedProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(ResourcesInitiallyExpanded), CalendarOptionKeys.ResourcesInitiallyExpanded.DefaultValue);

    public static readonly StyledProperty<bool> FilterResourcesWithEventsProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(FilterResourcesWithEvents), CalendarOptionKeys.FilterResourcesWithEvents.DefaultValue);

    public static readonly StyledProperty<bool> PointerProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(Pointer), CalendarOptionKeys.Pointer.DefaultValue);

    // --- appearance (colors as CSS text, e.g. "#3788D8" or "red", as the reference options)

    public static readonly StyledProperty<string?> EventColorProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(EventColor), CalendarOptionKeys.EventColor.DefaultValue);

    public static readonly StyledProperty<string?> EventTextColorProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(EventTextColor), CalendarOptionKeys.EventTextColor.DefaultValue);

    public static readonly StyledProperty<string?> SelectBackgroundColorProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(SelectBackgroundColor), CalendarOptionKeys.SelectBackgroundColor.DefaultValue);

    public static readonly StyledProperty<string?> NoEventsContentProperty =
        AvaloniaProperty.Register<EventCalendar, string?>(nameof(NoEventsContent), CalendarOptionKeys.NoEventsContent.DefaultValue);

    public bool AllDaySlot { get => GetValue(AllDaySlotProperty); set => SetValue(AllDaySlotProperty, value); }
    public TimeSpan SlotDuration { get => GetValue(SlotDurationProperty); set => SetValue(SlotDurationProperty, value); }
    public double SlotHeight { get => GetValue(SlotHeightProperty); set => SetValue(SlotHeightProperty, value); }

    /// <summary>The width of a time slot in the timeline views, in pixels at 96 DPI (option slotWidth).</summary>
    public double SlotWidth { get => GetValue(SlotWidthProperty); set => SetValue(SlotWidthProperty, value); }

    public TimeSpan SlotMinTime { get => GetValue(SlotMinTimeProperty); set => SetValue(SlotMinTimeProperty, value); }
    public TimeSpan SlotMaxTime { get => GetValue(SlotMaxTimeProperty); set => SetValue(SlotMaxTimeProperty, value); }
    public TimeSpan ScrollTime { get => GetValue(ScrollTimeProperty); set => SetValue(ScrollTimeProperty, value); }
    public bool NowIndicator { get => GetValue(NowIndicatorProperty); set => SetValue(NowIndicatorProperty, value); }
    public bool SlotEventOverlap { get => GetValue(SlotEventOverlapProperty); set => SetValue(SlotEventOverlapProperty, value); }
    public string? AllDayContent { get => GetValue(AllDayContentProperty); set => SetValue(AllDayContentProperty, value); }
    public bool Editable { get => GetValue(EditableProperty); set => SetValue(EditableProperty, value); }
    public bool EventResizableFromStart { get => GetValue(EventResizableFromStartProperty); set => SetValue(EventResizableFromStartProperty, value); }
    public bool Selectable { get => GetValue(SelectableProperty); set => SetValue(SelectableProperty, value); }
    public bool UnselectAuto { get => GetValue(UnselectAutoProperty); set => SetValue(UnselectAutoProperty, value); }
    public bool DragScroll { get => GetValue(DragScrollProperty); set => SetValue(DragScrollProperty, value); }
    public bool Pointer { get => GetValue(PointerProperty); set => SetValue(PointerProperty, value); }
    /// <summary>In resource time grids, show the dates above the resources (option datesAboveResources).</summary>
    public bool DatesAboveResources { get => GetValue(DatesAboveResourcesProperty); set => SetValue(DatesAboveResourcesProperty, value); }
    /// <summary>Hide the events that belong to none of the resources (option filterEventsWithResources).</summary>
    public bool FilterEventsWithResources { get => GetValue(FilterEventsWithResourcesProperty); set => SetValue(FilterEventsWithResourcesProperty, value); }
    /// <summary>In resource views, hide the resources without events (option filterResourcesWithEvents).</summary>
    public bool FilterResourcesWithEvents { get => GetValue(FilterResourcesWithEventsProperty); set => SetValue(FilterResourcesWithEventsProperty, value); }

    /// <summary>In resource timelines, show the children of resources with children at first; a resource's own Expanded wins (option resourcesInitiallyExpanded).</summary>
    public bool ResourcesInitiallyExpanded { get => GetValue(ResourcesInitiallyExpandedProperty); set => SetValue(ResourcesInitiallyExpandedProperty, value); }
    public string? EventColor { get => GetValue(EventColorProperty); set => SetValue(EventColorProperty, value); }
    public string? EventTextColor { get => GetValue(EventTextColorProperty); set => SetValue(EventTextColorProperty, value); }
    public string? SelectBackgroundColor { get => GetValue(SelectBackgroundColorProperty); set => SetValue(SelectBackgroundColorProperty, value); }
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
