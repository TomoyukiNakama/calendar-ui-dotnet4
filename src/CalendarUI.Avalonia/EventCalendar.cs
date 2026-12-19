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
    /// <summary>Identifies the <see cref="Events"/> styled property.</summary>
    public static readonly StyledProperty<IEnumerable<EventInput>?> EventsProperty =
        AvaloniaProperty.Register<EventCalendar, IEnumerable<EventInput>?>(nameof(Events));

    /// <summary>Identifies the <see cref="CalendarResources"/> styled property.</summary>
    public static readonly StyledProperty<IEnumerable<ResourceInput>?> CalendarResourcesProperty =
        AvaloniaProperty.Register<EventCalendar, IEnumerable<ResourceInput>?>(nameof(CalendarResources));

    /// <summary>Identifies the <see cref="View"/> styled property.</summary>
    public static readonly StyledProperty<string> ViewProperty =
        AvaloniaProperty.Register<EventCalendar, string>(nameof(View), CalendarOptionKeys.View.DefaultValue);

    /// <summary>Identifies the <see cref="FirstDay"/> styled property.</summary>
    public static readonly StyledProperty<DayOfWeek> FirstDayProperty =
        AvaloniaProperty.Register<EventCalendar, DayOfWeek>(nameof(FirstDay), CalendarOptionKeys.FirstDay.DefaultValue);

    /// <summary>Identifies the <see cref="DayMaxEvents"/> styled property.</summary>
    public static readonly StyledProperty<bool> DayMaxEventsProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(DayMaxEvents), CalendarOptionKeys.DayMaxEvents.DefaultValue);

    /// <summary>Identifies the <see cref="WeekNumbers"/> styled property.</summary>
    public static readonly StyledProperty<bool> WeekNumbersProperty =
        AvaloniaProperty.Register<EventCalendar, bool>(nameof(WeekNumbers), CalendarOptionKeys.WeekNumbers.DefaultValue);

    /// <summary>Identifies the <see cref="Culture"/> styled property.</summary>
    public static readonly StyledProperty<CultureInfo?> CultureProperty =
        AvaloniaProperty.Register<EventCalendar, CultureInfo?>(nameof(Culture));

    /// <summary>Identifies the <see cref="HeaderToolbar"/> styled property.</summary>
    public static readonly StyledProperty<HeaderToolbar> HeaderToolbarProperty =
        AvaloniaProperty.Register<EventCalendar, HeaderToolbar>(nameof(HeaderToolbar), HeaderToolbar.Default);

    /// <summary>Identifies the <see cref="CalendarTheme"/> styled property.</summary>
    public static readonly StyledProperty<CalendarTheme> CalendarThemeProperty =
        AvaloniaProperty.Register<EventCalendar, CalendarTheme>(nameof(CalendarTheme), CalendarTheme.Light,
            coerce: (_, theme) => theme ?? CalendarTheme.Light);   // null means the default theme, as in the WPF control

    private CalendarToolbar? _toolbar;
    private ContentPresenter? _viewHost;
    private DayGridView? _dayGridView;
    private TimeGridView? _timeGridView;
    private ListView? _listView;
    private TimelineView? _timelineView;
    private INotifyCollectionChanged? _observedEvents;
    private INotifyCollectionChanged? _observedResources;
    private bool _syncingFromEngine;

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
        SyncFromEngine();
    }

    /// <summary>The engine with all options, events and navigation.</summary>
    public CalendarEngine Engine { get; }

    /// <summary>The user's options (the <see cref="CalendarEngine.Options"/> of <see cref="Engine"/>), including those without a property on the control.</summary>
    public CalendarOptions Options => Engine.Options;

    /// <summary>Raised when the visible range changes (callback datesSet).</summary>
    public event EventHandler<DatesSetEventArgs>? DatesSet;

    /// <summary>Raised when a day or a time is clicked (callback dateClick).</summary>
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
    public IEnumerable<EventInput>? Events { get => GetValue(EventsProperty); set => SetValue(EventsProperty, value); }

    /// <summary>The resources of the resource views (option resources); an ObservableCollection is followed.</summary>
    public IEnumerable<ResourceInput>? CalendarResources { get => GetValue(CalendarResourcesProperty); set => SetValue(CalendarResourcesProperty, value); }
    /// <summary>The view shown (option view): dayGridMonth, timeGridWeek, listWeek, …</summary>
    public string View { get => GetValue(ViewProperty); set => SetValue(ViewProperty, value); }
    /// <summary>The first day of the week (option firstDay).</summary>
    public DayOfWeek FirstDay { get => GetValue(FirstDayProperty); set => SetValue(FirstDayProperty, value); }
    /// <summary>Limit the events of a day cell to its height and show "+N more" (option dayMaxEvents).</summary>
    public bool DayMaxEvents { get => GetValue(DayMaxEventsProperty); set => SetValue(DayMaxEventsProperty, value); }
    /// <summary>Show week numbers (option weekNumbers).</summary>
    public bool WeekNumbers { get => GetValue(WeekNumbersProperty); set => SetValue(WeekNumbersProperty, value); }
    /// <summary>The culture of texts and formats (option locale); empty means the current culture.</summary>
    public CultureInfo? Culture { get => GetValue(CultureProperty); set => SetValue(CultureProperty, value); }
    /// <summary>The toolbar items (option headerToolbar) as "start | center | end": title, prev, next, today, view names and custom buttons; commas join a button group.</summary>
    public HeaderToolbar HeaderToolbar { get => GetValue(HeaderToolbarProperty); set => SetValue(HeaderToolbarProperty, value); }
    /// <summary>The colors: Light or Dark (other themes are set from code).</summary>
    public CalendarTheme CalendarTheme { get => GetValue(CalendarThemeProperty); set => SetValue(CalendarThemeProperty, value); }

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
    public DateTime? PopupDate => _dayGridView?.PopupDate;

    /// <summary>Open the "+N more" popup of a day (as clicking its link does); ignored when the day is not shown.</summary>
    public void OpenPopup(DateTime date)
    {
        UpdateLayout();
        var cell = _dayGridView?.Layout?.Cells.FirstOrDefault(c => c.Date == date.Date);
        if (cell != null) _dayGridView!.OpenPopup(cell);
    }

    /// <summary>Close the "+N more" popup; ignored when none is open.</summary>
    public void ClosePopup() => _dayGridView?.ClosePopup();

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _toolbar = e.NameScope.Find<CalendarToolbar>("PART_Toolbar");
        _viewHost = e.NameScope.Find<ContentPresenter>("PART_ViewHost");
        if (_toolbar != null) _toolbar.Engine = Engine;
        UpdateView();
    }

    /// <inheritdoc/>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Engine.Initialize();
    }

    /// <inheritdoc/>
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
