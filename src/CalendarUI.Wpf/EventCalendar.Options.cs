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
    public static readonly DependencyProperty AllDaySlotProperty = DependencyProperty.Register(
        nameof(AllDaySlot), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.AllDaySlot.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty SlotDurationProperty = DependencyProperty.Register(
        nameof(SlotDuration), typeof(TimeSpan), typeof(EventCalendar), new PropertyMetadata(ToTimeSpan(CalendarOptionKeys.SlotDuration.DefaultValue), OnOptionPropertyChanged));

    public static readonly DependencyProperty SlotHeightProperty = DependencyProperty.Register(
        nameof(SlotHeight), typeof(double), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.SlotHeight.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty SlotMinTimeProperty = DependencyProperty.Register(
        nameof(SlotMinTime), typeof(TimeSpan), typeof(EventCalendar), new PropertyMetadata(ToTimeSpan(CalendarOptionKeys.SlotMinTime.DefaultValue), OnOptionPropertyChanged));

    public static readonly DependencyProperty SlotMaxTimeProperty = DependencyProperty.Register(
        nameof(SlotMaxTime), typeof(TimeSpan), typeof(EventCalendar), new PropertyMetadata(ToTimeSpan(CalendarOptionKeys.SlotMaxTime.DefaultValue), OnOptionPropertyChanged));

    public static readonly DependencyProperty ScrollTimeProperty = DependencyProperty.Register(
        nameof(ScrollTime), typeof(TimeSpan), typeof(EventCalendar), new PropertyMetadata(ToTimeSpan(CalendarOptionKeys.ScrollTime.DefaultValue), OnOptionPropertyChanged));

    public static readonly DependencyProperty NowIndicatorProperty = DependencyProperty.Register(
        nameof(NowIndicator), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.NowIndicator.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty SlotEventOverlapProperty = DependencyProperty.Register(
        nameof(SlotEventOverlap), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.SlotEventOverlap.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty AllDayContentProperty = DependencyProperty.Register(
        nameof(AllDayContent), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.AllDayContent.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty EditableProperty = DependencyProperty.Register(
        nameof(Editable), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.Editable.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty EventResizableFromStartProperty = DependencyProperty.Register(
        nameof(EventResizableFromStart), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.EventResizableFromStart.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty SelectableProperty = DependencyProperty.Register(
        nameof(Selectable), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.Selectable.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty UnselectAutoProperty = DependencyProperty.Register(
        nameof(UnselectAuto), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.UnselectAuto.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty DragScrollProperty = DependencyProperty.Register(
        nameof(DragScroll), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.DragScroll.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty PointerProperty = DependencyProperty.Register(
        nameof(Pointer), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.Pointer.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty EventColorProperty = DependencyProperty.Register(
        nameof(EventColor), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.EventColor.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty EventTextColorProperty = DependencyProperty.Register(
        nameof(EventTextColor), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.EventTextColor.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty SelectBackgroundColorProperty = DependencyProperty.Register(
        nameof(SelectBackgroundColor), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.SelectBackgroundColor.DefaultValue, OnOptionPropertyChanged));

    public static readonly DependencyProperty NoEventsContentProperty = DependencyProperty.Register(
        nameof(NoEventsContent), typeof(string), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.NoEventsContent.DefaultValue, OnOptionPropertyChanged));

    [Category("Calendar Time Grid")]
    public bool AllDaySlot { get => (bool)GetValue(AllDaySlotProperty); set => SetValue(AllDaySlotProperty, value); }

    [Category("Calendar Time Grid")]
    public TimeSpan SlotDuration { get => (TimeSpan)GetValue(SlotDurationProperty); set => SetValue(SlotDurationProperty, value); }

    [Category("Calendar Time Grid")]
    public double SlotHeight { get => (double)GetValue(SlotHeightProperty); set => SetValue(SlotHeightProperty, value); }

    [Category("Calendar Time Grid")]
    public TimeSpan SlotMinTime { get => (TimeSpan)GetValue(SlotMinTimeProperty); set => SetValue(SlotMinTimeProperty, value); }

    [Category("Calendar Time Grid")]
    public TimeSpan SlotMaxTime { get => (TimeSpan)GetValue(SlotMaxTimeProperty); set => SetValue(SlotMaxTimeProperty, value); }

    [Category("Calendar Time Grid")]
    public TimeSpan ScrollTime { get => (TimeSpan)GetValue(ScrollTimeProperty); set => SetValue(ScrollTimeProperty, value); }

    [Category("Calendar Time Grid")]
    public bool NowIndicator { get => (bool)GetValue(NowIndicatorProperty); set => SetValue(NowIndicatorProperty, value); }

    [Category("Calendar Time Grid")]
    public bool SlotEventOverlap { get => (bool)GetValue(SlotEventOverlapProperty); set => SetValue(SlotEventOverlapProperty, value); }

    [Category("Calendar Time Grid")]
    public string? AllDayContent { get => (string?)GetValue(AllDayContentProperty); set => SetValue(AllDayContentProperty, value); }

    [Category("Calendar Interaction")]
    public bool Editable { get => (bool)GetValue(EditableProperty); set => SetValue(EditableProperty, value); }

    [Category("Calendar Interaction")]
    public bool EventResizableFromStart { get => (bool)GetValue(EventResizableFromStartProperty); set => SetValue(EventResizableFromStartProperty, value); }

    [Category("Calendar Interaction")]
    public bool Selectable { get => (bool)GetValue(SelectableProperty); set => SetValue(SelectableProperty, value); }

    [Category("Calendar Interaction")]
    public bool UnselectAuto { get => (bool)GetValue(UnselectAutoProperty); set => SetValue(UnselectAutoProperty, value); }

    [Category("Calendar Interaction")]
    public bool DragScroll { get => (bool)GetValue(DragScrollProperty); set => SetValue(DragScrollProperty, value); }

    [Category("Calendar Interaction")]
    public bool Pointer { get => (bool)GetValue(PointerProperty); set => SetValue(PointerProperty, value); }

    [Category("Calendar Appearance")]
    public string? EventColor { get => (string?)GetValue(EventColorProperty); set => SetValue(EventColorProperty, value); }

    [Category("Calendar Appearance")]
    public string? EventTextColor { get => (string?)GetValue(EventTextColorProperty); set => SetValue(EventTextColorProperty, value); }

    [Category("Calendar Appearance")]
    public string? SelectBackgroundColor { get => (string?)GetValue(SelectBackgroundColorProperty); set => SetValue(SelectBackgroundColorProperty, value); }

    [Category("Calendar Appearance")]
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
        return setters;
    }

    private static TimeSpan ToTimeSpan(CalendarDuration d) => TimeSpan.FromSeconds(d.Days * 86400L + d.Seconds);
}
