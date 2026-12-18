using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Presenters;
using CalendarUI.Avalonia.Views;

namespace CalendarUI.Avalonia;

/// <summary>
/// The calendar control for Avalonia. The options are in <see cref="Engine"/>; the most used ones are also
/// styled properties here. Include <c>avares://CalendarUI.Avalonia/Themes/Generic.axaml</c> in the app styles.
/// </summary>
[TemplatePart("PART_Toolbar", typeof(CalendarToolbar))]
[TemplatePart("PART_ViewHost", typeof(ContentPresenter))]
public partial class EventCalendar : TemplatedControl
{
    public static readonly StyledProperty<IEnumerable<EventInput>?> EventsProperty =
        AvaloniaProperty.Register<EventCalendar, IEnumerable<EventInput>?>(nameof(Events));

    public static readonly StyledProperty<IEnumerable<ResourceInput>?> CalendarResourcesProperty =
        AvaloniaProperty.Register<EventCalendar, IEnumerable<ResourceInput>?>(nameof(CalendarResources));

    public static readonly StyledProperty<string> ViewProperty =
        AvaloniaProperty.Register<EventCalendar, string>(nameof(View), CalendarOptionKeys.View.DefaultValue);

    public static readonly StyledProperty<DayOfWeek> FirstDayProperty =
        AvaloniaProperty.Register<EventCalendar, DayOfWeek>(nameof(FirstDay));

    public static readonly StyledProperty<bool> DayMaxEventsProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(DayMaxEvents));

    public static readonly StyledProperty<bool> WeekNumbersProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(WeekNumbers));

    public static readonly StyledProperty<CultureInfo?> CultureProperty =
        AvaloniaProperty.Register<EventCalendar, CultureInfo?>(nameof(Culture));

    public static readonly StyledProperty<HeaderToolbar> HeaderToolbarProperty =
        AvaloniaProperty.Register<EventCalendar, HeaderToolbar>(nameof(HeaderToolbar), HeaderToolbar.Default);

    public static readonly StyledProperty<CalendarTheme> CalendarThemeProperty =
        AvaloniaProperty.Register<EventCalendar, CalendarTheme>(nameof(CalendarTheme), CalendarTheme.Light);

    private CalendarToolbar? _toolbar;
    private ContentPresenter? _viewHost;
    private DayGridView? _dayGridView;
    private TimeGridView? _timeGridView;
    private ListView? _listView;
    private TimelineView? _timelineView;
    private INotifyCollectionChanged? _observedEvents;
    private INotifyCollectionChanged? _observedResources;
    private bool _syncingFromEngine;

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
        SyncFromEngine();
    }

    /// <summary>The engine with all options, events and navigation.</summary>
    public CalendarEngine Engine { get; }

    public CalendarOptions Options => Engine.Options;

    /// <summary>Raised when the visible range changes (reference datesSet).</summary>
    public event EventHandler<DatesSetEventArgs>? DatesSet;

    /// <summary>A day or time was clicked (reference dateClick). The other notifications are on <see cref="Engine"/>.</summary>
    public event EventHandler<DateClickEventArgs>? DateClick;

    /// <summary>
    /// Raised before an event is drawn; draw it yourself and set <see cref="EventDrawingEventArgs.Handled"/> to replace
    /// the built-in drawing (custom drawing, docs/spec/05). Call InvalidateVisual on the views after changing what it draws.
    /// </summary>
    public event EventHandler<EventDrawingEventArgs>? CustomDrawEvent;

    private bool RaiseDrawEvent(EventDrawingEventArgs e)
    {
        if (CustomDrawEvent == null) return false;
        CustomDrawEvent(this, e);
        return e.Handled;
    }

    /// <summary>An event was clicked (eventClick).</summary>
    public event EventHandler<CalendarEventEventArgs>? EventClick;

    /// <summary>An event was dragged to a new place (eventDrop).</summary>
    public event EventHandler<EventChangeEventArgs>? EventDrop;

    /// <summary>A resource of a resource timeline was expanded or collapsed with its expander (resourceExpand).</summary>
    public event EventHandler<ResourceExpandEventArgs>? ResourceExpandChanged;

    /// <summary>An event was resized (eventResize).</summary>
    public event EventHandler<EventChangeEventArgs>? EventResize;

    /// <summary>A range of days or times was selected (select).</summary>
    public event EventHandler<SelectEventArgs>? Select;

    public IEnumerable<EventInput>? Events { get => GetValue(EventsProperty); set => SetValue(EventsProperty, value); }

    /// <summary>The resources of the resource views (option resources; named so because the control has Resources). An <see cref="INotifyCollectionChanged"/> collection is followed.</summary>
    public IEnumerable<ResourceInput>? CalendarResources { get => GetValue(CalendarResourcesProperty); set => SetValue(CalendarResourcesProperty, value); }
    public string View { get => GetValue(ViewProperty); set => SetValue(ViewProperty, value); }
    public DayOfWeek FirstDay { get => GetValue(FirstDayProperty); set => SetValue(FirstDayProperty, value); }
    public bool DayMaxEvents { get => GetValue(DayMaxEventsProperty); set => SetValue(DayMaxEventsProperty, value); }
    public bool WeekNumbers { get => GetValue(WeekNumbersProperty); set => SetValue(WeekNumbersProperty, value); }
    public CultureInfo? Culture { get => GetValue(CultureProperty); set => SetValue(CultureProperty, value); }
    public HeaderToolbar HeaderToolbar { get => GetValue(HeaderToolbarProperty); set => SetValue(HeaderToolbarProperty, value); }
    public CalendarTheme CalendarTheme { get => GetValue(CalendarThemeProperty); set => SetValue(CalendarThemeProperty, value); }

    // --- methods (docs/spec/02-api.md §4)

    public void Next() => Engine.Next();
    public void Prev() => Engine.Prev();
    public void GotoDate(DateTime? date = null) => Engine.GotoDate(date);
    public void GotoToday() => Engine.GotoToday();
    public CalendarEvent? AddEvent(EventInput input) => Engine.AddEvent(input);
    public CalendarEvent? UpdateEvent(EventInput input) => Engine.UpdateEvent(input);
    public CalendarEvent? GetEventById(string id) => Engine.GetEventById(id);
    public IReadOnlyList<CalendarEvent> GetEvents() => Engine.GetEvents();
    public void RemoveEventById(string id) => Engine.RemoveEventById(id);

    /// <summary>The day whose "+N more" popup is open.</summary>
    public DateTime? PopupDate => _dayGridView?.PopupDate;

    /// <summary>Open the "+N more" popup of a day (as clicking its link does); ignored when the day is not shown.</summary>
    public void OpenPopup(DateTime date)
    {
        UpdateLayout();
        var cell = _dayGridView?.Layout?.Cells.FirstOrDefault(c => c.Date == date.Date);
        if (cell != null) _dayGridView!.OpenPopup(cell);
    }

    public void ClosePopup() => _dayGridView?.ClosePopup();

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _toolbar = e.NameScope.Find<CalendarToolbar>("PART_Toolbar");
        _viewHost = e.NameScope.Find<ContentPresenter>("PART_ViewHost");
        if (_toolbar != null) _toolbar.Engine = Engine;
        UpdateView();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Engine.Initialize();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (_syncingFromEngine) return;
        var p = change.Property;
        if (p == EventsProperty) SetEvents(change.GetNewValue<IEnumerable<EventInput>?>());
        else if (p == CalendarResourcesProperty) SetResources(change.GetNewValue<IEnumerable<ResourceInput>?>());
        else if (p == ViewProperty) Engine.SetOption(CalendarOptionKeys.View, View);
        else if (p == FirstDayProperty) Engine.SetOption(CalendarOptionKeys.FirstDay, FirstDay);
        else if (p == DayMaxEventsProperty) Engine.SetOption(CalendarOptionKeys.DayMaxEvents, DayMaxEvents);
        else if (p == WeekNumbersProperty) Engine.SetOption(CalendarOptionKeys.WeekNumbers, WeekNumbers);
        else if (p == CultureProperty) Engine.SetOption(CalendarOptionKeys.Culture, Culture);
        else if (p == HeaderToolbarProperty) Engine.SetOption(CalendarOptionKeys.HeaderToolbar, HeaderToolbar ?? HeaderToolbar.None);
        else if (OptionSetters.TryGetValue(p, out var setOption)) setOption(this);
        else if (p == CalendarThemeProperty)
        {
            ApplyThemeResources();
            _dayGridView?.SetTheme(CalendarTheme);
            _timeGridView?.SetTheme(CalendarTheme);
            _listView?.SetTheme(CalendarTheme);
            _timelineView?.SetTheme(CalendarTheme);
        }
    }

    /// <summary>
    /// The theme colors as brushes in the control's resources (EcBackgroundBrush, EcTextBrush, EcBorderBrush, EcButton…Brush),
    /// used by the toolbar and frame styles of Generic.axaml; app styles can use them too.
    /// </summary>
    private void ApplyThemeResources()
    {
        var theme = CalendarTheme;
        void Set(string key, string color)
        {
            if (global::Avalonia.Media.Color.TryParse(color, out var c)) Resources[key] = new global::Avalonia.Media.Immutable.ImmutableSolidColorBrush(c);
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
        switch (Engine.ViewDefinition.Family)
        {
            case ViewFamily.DayGrid:
                _dayGridView ??= new DayGridView(Engine, CalendarTheme) { CustomDraw = RaiseDrawEvent };
                if (!ReferenceEquals(_viewHost.Content, _dayGridView)) _viewHost.Content = _dayGridView;
                _dayGridView.Refresh();
                break;
            case ViewFamily.TimeGrid:
                _timeGridView ??= new TimeGridView(Engine, CalendarTheme) { CustomDraw = RaiseDrawEvent };
                if (!ReferenceEquals(_viewHost.Content, _timeGridView)) _viewHost.Content = _timeGridView;
                _timeGridView.Refresh();
                break;
            case ViewFamily.Timeline:
                _timelineView ??= new TimelineView(Engine, CalendarTheme) { CustomDraw = RaiseDrawEvent };
                if (!ReferenceEquals(_viewHost.Content, _timelineView)) _viewHost.Content = _timelineView;
                _timelineView.Refresh();
                break;
            default:
                _listView ??= new ListView(Engine, CalendarTheme) { CustomDraw = RaiseDrawEvent };
                if (!ReferenceEquals(_viewHost.Content, _listView)) _viewHost.Content = _listView;
                _listView.Refresh();
                break;
        }
    }
}
