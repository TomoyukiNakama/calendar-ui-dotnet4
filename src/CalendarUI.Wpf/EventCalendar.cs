using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CalendarUI.Wpf.Views;
using ListView = CalendarUI.Wpf.Views.ListView;

namespace CalendarUI.Wpf;

/// <summary>
/// The calendar control for WPF. The options are in <see cref="Engine"/>; the most used ones are also dependency
/// properties here (settable in XAML and the designer). The default style is in Themes/Generic.xaml of this assembly.
/// </summary>
[TemplatePart(Name = "PART_Toolbar", Type = typeof(CalendarToolbar))]
[TemplatePart(Name = "PART_ViewHost", Type = typeof(ContentPresenter))]
[DefaultEvent(nameof(DatesSet))]
public partial class EventCalendar : Control
{
    private const string CalendarCategory = "Calendar";

    /// <summary>Identifies the <see cref="Events"/> dependency property.</summary>
    public static readonly DependencyProperty EventsProperty = DependencyProperty.Register(
        nameof(Events), typeof(IEnumerable<EventInput>), typeof(EventCalendar), new PropertyMetadata(null, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="CalendarResources"/> dependency property.</summary>
    public static readonly DependencyProperty CalendarResourcesProperty = DependencyProperty.Register(
        nameof(CalendarResources), typeof(IEnumerable<ResourceInput>), typeof(EventCalendar), new PropertyMetadata(null, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="View"/> dependency property.</summary>
    public static readonly DependencyProperty ViewProperty = DependencyProperty.Register(
        nameof(View), typeof(string), typeof(EventCalendar),
        new FrameworkPropertyMetadata(CalendarOptionKeys.View.DefaultValue, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="FirstDay"/> dependency property.</summary>
    public static readonly DependencyProperty FirstDayProperty = DependencyProperty.Register(
        nameof(FirstDay), typeof(DayOfWeek), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.FirstDay.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="DayMaxEvents"/> dependency property.</summary>
    public static readonly DependencyProperty DayMaxEventsProperty = DependencyProperty.Register(
        nameof(DayMaxEvents), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.DayMaxEvents.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="WeekNumbers"/> dependency property.</summary>
    public static readonly DependencyProperty WeekNumbersProperty = DependencyProperty.Register(
        nameof(WeekNumbers), typeof(bool), typeof(EventCalendar), new PropertyMetadata(CalendarOptionKeys.WeekNumbers.DefaultValue, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="Culture"/> dependency property.</summary>
    public static readonly DependencyProperty CultureProperty = DependencyProperty.Register(
        nameof(Culture), typeof(CultureInfo), typeof(EventCalendar), new PropertyMetadata(null, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="HeaderToolbar"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderToolbarProperty = DependencyProperty.Register(
        nameof(HeaderToolbar), typeof(HeaderToolbar), typeof(EventCalendar), new PropertyMetadata(HeaderToolbar.Default, OnOptionPropertyChanged));

    /// <summary>Identifies the <see cref="CalendarTheme"/> dependency property.</summary>
    public static readonly DependencyProperty CalendarThemeProperty = DependencyProperty.Register(
        nameof(CalendarTheme), typeof(CalendarTheme), typeof(EventCalendar), new PropertyMetadata(CalendarTheme.Light, OnOptionPropertyChanged));

    private CalendarToolbar? _toolbar;
    private ContentPresenter? _viewHost;
    private DayGridView? _dayGridView;
    private TimeGridView? _timeGridView;
    private ListView? _listView;
    private TimelineView? _timelineView;
    private INotifyCollectionChanged? _observedEvents;
    private INotifyCollectionChanged? _observedResources;
    private bool _syncingFromEngine;

    static EventCalendar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(EventCalendar), new FrameworkPropertyMetadata(typeof(EventCalendar)));
    }

    /// <summary>Create the control with a new engine.</summary>
    public EventCalendar()
        : this(new CalendarEngine())
    {
    }

    /// <summary>Create the control around an existing engine (e.g. one with a test clock).</summary>
    public EventCalendar(CalendarEngine engine)
    {
        Engine = engine ?? throw new ArgumentNullException(nameof(engine));
        ApplyThemeResources();
        Engine.StateChanged += (_, _) => OnEngineStateChanged();
        Engine.DatesSet += (_, e) => DatesSet?.Invoke(this, e);
        Engine.DateClick += (_, e) => DateClick?.Invoke(this, e);
        Engine.EventClick += (_, e) => EventClick?.Invoke(this, e);
        Engine.EventDrop += (_, e) => EventDrop?.Invoke(this, e);
        Engine.ResourceExpandChanged += (_, e) => ResourceExpandChanged?.Invoke(this, e);
        Engine.EventResize += (_, e) => EventResize?.Invoke(this, e);
        Engine.Select += (_, e) => Select?.Invoke(this, e);
        Loaded += (_, _) => Engine.Initialize();
        SyncFromEngine();
    }

    /// <summary>The engine with all options, events and navigation.</summary>
    [Browsable(false)]
    public CalendarEngine Engine { get; }

    /// <summary>The user's options (the <see cref="CalendarEngine.Options"/> of <see cref="Engine"/>), including those without a property on the control.</summary>
    [Browsable(false)]
    public CalendarOptions Options => Engine.Options;

    /// <summary>Raised when the visible range changes (callback datesSet).</summary>
    public event EventHandler<DatesSetEventArgs>? DatesSet;

    /// <summary>Raised when a day or a time is clicked (callback dateClick).</summary>
    public event EventHandler<DateClickEventArgs>? DateClick;

    /// <summary>
    /// Raised before an event is drawn; draw it yourself and set <see cref="EventDrawingEventArgs.Handled"/> to replace
    /// the built-in drawing (custom drawing). Call <see cref="Redraw"/> after changing what it draws.
    /// </summary>
    public event EventHandler<EventDrawingEventArgs>? CustomDrawEvent;

    /// <summary>Raised when an event is clicked without being dragged (callback eventClick).</summary>
    public event EventHandler<CalendarEventEventArgs>? EventClick;

    /// <summary>Raised when an event was dragged to a new place; <c>Revert()</c> of the args undoes the move (callback eventDrop).</summary>
    public event EventHandler<EventChangeEventArgs>? EventDrop;

    /// <summary>Raised when a resource of a resource timeline was expanded or collapsed with its expander (reference resourceExpand).</summary>
    public event EventHandler<ResourceExpandEventArgs>? ResourceExpandChanged;

    /// <summary>Raised when an event was resized; <c>Revert()</c> of the args undoes the change (callback eventResize).</summary>
    public event EventHandler<EventChangeEventArgs>? EventResize;

    /// <summary>Raised when a range of days or times was selected (callback select).</summary>
    public event EventHandler<SelectEventArgs>? Select;

    /// <summary>The events (option events); an ObservableCollection is followed.</summary>
    [Category(CalendarCategory), Description("The events (option events); an ObservableCollection is followed.")]
    public IEnumerable<EventInput>? Events { get => (IEnumerable<EventInput>?)GetValue(EventsProperty); set => SetValue(EventsProperty, value); }

    /// <summary>The resources of the resource views (option resources); an ObservableCollection is followed.</summary>
    [Category("Calendar Resources"), Description("The resources of the resource views (option resources); an ObservableCollection is followed.")]
    public IEnumerable<ResourceInput>? CalendarResources { get => (IEnumerable<ResourceInput>?)GetValue(CalendarResourcesProperty); set => SetValue(CalendarResourcesProperty, value); }

    /// <summary>The view shown (option view): dayGridMonth, timeGridWeek, listWeek, …</summary>
    [Category(CalendarCategory), TypeConverter(typeof(ViewNameConverter)), Description("The view shown (option view): dayGridMonth, timeGridWeek, listWeek, …")]
    public string View { get => (string)GetValue(ViewProperty); set => SetValue(ViewProperty, value); }

    /// <summary>The first day of the week (option firstDay).</summary>
    [Category(CalendarCategory), Description("The first day of the week (option firstDay).")]
    public DayOfWeek FirstDay { get => (DayOfWeek)GetValue(FirstDayProperty); set => SetValue(FirstDayProperty, value); }

    /// <summary>Limit the events of a day cell to its height and show "+N more" (option dayMaxEvents).</summary>
    [Category(CalendarCategory), Description("Limit the events of a day cell to its height and show \"+N more\" (option dayMaxEvents).")]
    public bool DayMaxEvents { get => (bool)GetValue(DayMaxEventsProperty); set => SetValue(DayMaxEventsProperty, value); }

    /// <summary>Show week numbers (option weekNumbers).</summary>
    [Category(CalendarCategory), Description("Show week numbers (option weekNumbers).")]
    public bool WeekNumbers { get => (bool)GetValue(WeekNumbersProperty); set => SetValue(WeekNumbersProperty, value); }

    /// <summary>The culture of texts and formats (option locale); empty means the current culture.</summary>
    [Category(CalendarCategory), Description("The culture of texts and formats (option locale); empty means the current culture.")]
    public CultureInfo? Culture { get => (CultureInfo?)GetValue(CultureProperty); set => SetValue(CultureProperty, value); }

    /// <summary>The toolbar items (option headerToolbar) as "start | center | end": title, prev, next, today, view names and custom buttons; commas join a button group.</summary>
    [Category(CalendarCategory), Description("The toolbar items (option headerToolbar) as \"start | center | end\": title, prev, next, today, view names and custom buttons; commas join a button group.")]
    public HeaderToolbar HeaderToolbar { get => (HeaderToolbar)GetValue(HeaderToolbarProperty); set => SetValue(HeaderToolbarProperty, value); }

    /// <summary>The colors: Light or Dark (other themes are set from code).</summary>
    [Category("Calendar Appearance"), Description("The colors: Light or Dark (other themes are set from code).")]
    public CalendarTheme CalendarTheme { get => (CalendarTheme)GetValue(CalendarThemeProperty); set => SetValue(CalendarThemeProperty, value); }

    // --- methods (docs/spec/02-api.md §4)

    /// <summary>Go forward by one step: the dateIncrement option, or else the duration of the view (method next).</summary>
    public void Next() => Engine.Next();
    /// <summary>Go back by one step: the dateIncrement option, or else the duration of the view (method prev).</summary>
    public void Prev() => Engine.Prev();
    /// <summary>Go to the date, today when null (sets option date).</summary>
    public void GotoDate(DateTime? date = null) => Engine.GotoDate(date);
    /// <summary>Go to today.</summary>
    public void GotoToday() => Engine.GotoToday();
    /// <summary>Add an event (method addEvent); null when the input has no start.</summary>
    public CalendarEvent? AddEvent(EventInput input) => Engine.AddEvent(input);
    /// <summary>Replace the event with the same id (method updateEvent); null when there is none or the input has no start.</summary>
    public CalendarEvent? UpdateEvent(EventInput input) => Engine.UpdateEvent(input);
    /// <summary>The event with the id (method getEventById); null when there is none.</summary>
    public CalendarEvent? GetEventById(string id) => Engine.GetEventById(id);
    /// <summary>A snapshot of the events the calendar holds (method getEvents).</summary>
    public IReadOnlyList<CalendarEvent> GetEvents() => Engine.GetEvents();
    /// <summary>Remove the event with the id (method removeEventById); ignored when there is none.</summary>
    public void RemoveEventById(string id) => Engine.RemoveEventById(id);

    /// <summary>The day whose "+N more" popup is open.</summary>
    [Browsable(false)]
    public DateTime? PopupDate => _dayGridView?.PopupDate;

    /// <summary>The view element shown: a DayGridView, TimeGridView, ListView or TimelineView.</summary>
    [Browsable(false)]
    public FrameworkElement? CurrentView => _viewHost?.Content as FrameworkElement;

    /// <summary>Open the "+N more" popup of a day (as clicking its link does); ignored when the day is not shown.</summary>
    public void OpenPopup(DateTime date)
    {
        UpdateLayout();
        var cell = _dayGridView?.Layout?.Cells.FirstOrDefault(c => c.Date == date.Date);
        if (cell != null) _dayGridView!.OpenPopup(cell);
    }

    /// <summary>Close the "+N more" popup; ignored when none is open.</summary>
    public void ClosePopup() => _dayGridView?.ClosePopup();

    /// <summary>Click a toolbar item by name (for tests and keyboard shortcuts of the host); false when it is not shown or disabled.</summary>
    public bool ClickToolbarItem(string name)
    {
        var item = Engine.Toolbar.Sections.SelectMany(s => s).SelectMany(g => g.Items).FirstOrDefault(i => i.Name == name);
        if (item == null || !item.IsEnabled || item.Kind == ToolbarItemKind.Title) return false;
        Engine.InvokeToolbarItem(item);
        return true;
    }

    /// <summary>Draw the views again (e.g. after changing what a <see cref="CustomDrawEvent"/> handler draws).</summary>
    public void Redraw()
    {
        _dayGridView?.Refresh();
        _timeGridView?.Refresh();
        _listView?.Refresh();
        _timelineView?.Refresh();
    }

    /// <inheritdoc/>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _toolbar = GetTemplateChild("PART_Toolbar") as CalendarToolbar;
        _viewHost = GetTemplateChild("PART_ViewHost") as ContentPresenter;
        if (_toolbar != null) _toolbar.Engine = Engine;
        UpdateView();
    }

    private bool RaiseDrawEvent(EventDrawingEventArgs e)
    {
        if (CustomDrawEvent == null) return false;
        CustomDrawEvent(this, e);
        return e.Handled;
    }

    private static void OnOptionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((EventCalendar)d).OnOptionPropertyChanged(e);

    private void OnOptionPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        if (_syncingFromEngine) return;
        var p = e.Property;
        if (p == EventsProperty) SetEvents((IEnumerable<EventInput>?)e.NewValue);
        else if (p == CalendarResourcesProperty) SetResources((IEnumerable<ResourceInput>?)e.NewValue);
        else if (p == ViewProperty) Engine.SetOption(CalendarOptionKeys.View, View);
        else if (p == FirstDayProperty) Engine.SetOption(CalendarOptionKeys.FirstDay, FirstDay);
        else if (p == DayMaxEventsProperty) Engine.SetOption(CalendarOptionKeys.DayMaxEvents, DayMaxEvents);
        else if (p == WeekNumbersProperty) Engine.SetOption(CalendarOptionKeys.WeekNumbers, WeekNumbers);
        else if (p == CultureProperty) Engine.SetOption(CalendarOptionKeys.Culture, Culture);
        else if (p == HeaderToolbarProperty) Engine.SetOption(CalendarOptionKeys.HeaderToolbar, HeaderToolbar ?? HeaderToolbar.None);
        else if (p == CalendarThemeProperty)
        {
            if (e.NewValue == null)
            {
                SetCurrentValue(CalendarThemeProperty, CalendarTheme.Light);
                return;
            }
            ApplyThemeResources();
            _dayGridView?.SetTheme(CalendarTheme);
            _timeGridView?.SetTheme(CalendarTheme);
            _listView?.SetTheme(CalendarTheme);
            _timelineView?.SetTheme(CalendarTheme);
        }
        else if (OptionSetters.TryGetValue(p, out var setOption)) setOption(this);
    }

    /// <summary>
    /// The theme colors as brushes in the control's resources (EcBackgroundBrush, EcTextBrush, EcBorderBrush, EcButton…Brush),
    /// used by the toolbar and frame styles of Generic.xaml; app styles can use them too.
    /// </summary>
    private void ApplyThemeResources()
    {
        var theme = CalendarTheme;
        void Set(string key, string color)
        {
            if (CalendarDrawing.ParseColor(color) is { } c) Resources[key] = CalendarDrawing.Freeze(new SolidColorBrush(c));
        }
        Set("EcBackgroundBrush", theme.Background);
        Set("EcTextBrush", theme.Text);
        Set("EcBorderBrush", theme.Border);
        Set("EcButtonBackgroundBrush", theme.ButtonBackground);
        Set("EcButtonBorderBrush", theme.ButtonBorder);
        Set("EcButtonActiveBackgroundBrush", theme.ButtonActiveBackground);
        Set("EcButtonActiveBorderBrush", theme.ButtonActiveBorder);
    }

    private void SetEvents(IEnumerable<EventInput>? events)
    {
        if (_observedEvents != null) _observedEvents.CollectionChanged -= OnEventsCollectionChanged;
        _observedEvents = events as INotifyCollectionChanged;
        if (_observedEvents != null) _observedEvents.CollectionChanged += OnEventsCollectionChanged;
        Engine.SetOption(CalendarOptionKeys.Events, events?.ToArray() ?? Array.Empty<EventInput>());
    }

    private void SetResources(IEnumerable<ResourceInput>? resources)
    {
        if (_observedResources != null) _observedResources.CollectionChanged -= OnResourcesCollectionChanged;
        _observedResources = resources as INotifyCollectionChanged;
        if (_observedResources != null) _observedResources.CollectionChanged += OnResourcesCollectionChanged;
        Engine.SetOption(CalendarOptionKeys.Resources, resources?.ToArray() ?? Array.Empty<ResourceInput>());
    }

    private void OnResourcesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        Engine.SetOption(CalendarOptionKeys.Resources, ((IEnumerable)sender!).Cast<ResourceInput>().ToArray());

    private void OnEventsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        Engine.SetOption(CalendarOptionKeys.Events, ((IEnumerable)sender!).Cast<EventInput>().ToArray());

    private void OnEngineStateChanged()
    {
        SyncFromEngine();
        UpdateView();
    }

    /// <summary>Reflect options changed by the engine itself (e.g. the view buttons) in the properties.</summary>
    private void SyncFromEngine()
    {
        _syncingFromEngine = true;
        try
        {
            SetCurrentValue(ViewProperty, Engine.Options.View);
        }
        finally
        {
            _syncingFromEngine = false;
        }
    }

    private void UpdateView()
    {
        _toolbar?.Refresh();
        if (_viewHost == null) return;
        FrameworkElement view;
        switch (Engine.ViewDefinition.Family)
        {
            case ViewFamily.DayGrid:
                _dayGridView ??= new DayGridView(Engine, CalendarTheme) { CustomDraw = RaiseDrawEvent };
                _dayGridView.Refresh();
                view = _dayGridView;
                break;
            case ViewFamily.TimeGrid:
                _timeGridView ??= new TimeGridView(Engine, CalendarTheme) { CustomDraw = RaiseDrawEvent };
                _timeGridView.Refresh();
                view = _timeGridView;
                break;
            case ViewFamily.Timeline:
                _timelineView ??= new TimelineView(Engine, CalendarTheme) { CustomDraw = RaiseDrawEvent };
                _timelineView.Refresh();
                view = _timelineView;
                break;
            default:
                _listView ??= new ListView(Engine, CalendarTheme) { CustomDraw = RaiseDrawEvent };
                _listView.Refresh();
                view = _listView;
                break;
        }
        if (!ReferenceEquals(_viewHost.Content, view)) _viewHost.Content = view;
    }
}
