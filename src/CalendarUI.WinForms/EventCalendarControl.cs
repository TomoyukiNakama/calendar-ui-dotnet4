using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace CalendarUI.WinForms;

/// <summary>
/// The owner-drawn calendar control for WinForms. The options are in <see cref="Engine"/>; the most used
/// ones are also properties here. Everything is drawn from the Core layouts (docs/spec/06-winforms.md).
/// </summary>
[ToolboxItem(true)]
[DesignerCategory("Code")]
[Designer(typeof(Design.EventCalendarControlDesigner))]
[ToolboxBitmap(typeof(MonthCalendar))]
[DefaultEvent(nameof(DatesSet))]
public partial class EventCalendarControl : Control
{
    private readonly VScrollBar _scrollBar;
    private readonly ToolTip _toolTip = new();
    private IEnumerable<EventInput>? _events;
    private INotifyCollectionChanged? _observedEvents;
    private IEnumerable<ResourceInput>? _resourcesInput;
    private INotifyCollectionChanged? _observedResources;
    private CalendarTheme _theme = CalendarTheme.Light;

    // Layout of the last pass, in client coordinates
    private readonly List<ToolbarHit> _toolbarHits = new();
    private Rectangle _toolbarBounds;
    private Rectangle _viewBounds;
    private Rectangle _headerBounds;
    private Rectangle _bodyViewport;
    private bool _layoutValid;

    private ToolbarHit? _hoverItem;
    private ToolbarHit? _pressedItem;
    private DateTime? _popupDate;
    private Rectangle _popupBounds;
    private Rectangle _popupCloseBounds;

    /// <summary>Create the control with a new engine and the default options (the constructor the designer uses).</summary>
    public EventCalendarControl()
        : this(new CalendarEngine())
    {
    }

    /// <summary>Create the control around an existing engine (e.g. one with a test clock).</summary>
    public EventCalendarControl(CalendarEngine engine)
    {
        Engine = engine ?? throw new ArgumentNullException(nameof(engine));
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.UserPaint | ControlStyles.Selectable, true);
        _scrollBar = new VScrollBar { Visible = false, TabStop = false };
        _dragScrollTimer.Tick += DragScrollTick;
        _scrollBar.ValueChanged += (_, _) => Invalidate();
        Controls.Add(_scrollBar);
        InitTimeline();
        Engine.StateChanged += (_, _) => OnEngineStateChanged();
        Engine.DatesSet += (_, e) => DatesSet?.Invoke(this, e);
        Engine.DateClick += (_, e) => DateClick?.Invoke(this, e);
        Engine.EventClick += (_, e) => EventClick?.Invoke(this, e);
        Engine.EventDrop += (_, e) => EventDrop?.Invoke(this, e);
        Engine.ResourceExpandChanged += (_, e) => ResourceExpandChanged?.Invoke(this, e);
        Engine.EventResize += (_, e) => EventResize?.Invoke(this, e);
        Engine.Select += (_, e) => DatesSelected?.Invoke(this, e);
    }

    /// <summary>The engine with all options, events and navigation.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CalendarEngine Engine { get; }

    /// <summary>The options set on the engine, as typed properties (same as <c>Engine.Options</c>); use it for the options that have no property on this control.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public CalendarOptions Options => Engine.Options;

    /// <summary>The current day grid layout; null in other views or before the first layout.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DayGridLayout? DayGridLayout { get; private set; }

    /// <summary>Raised when the visible range changes (callback datesSet).</summary>
    [Category("Calendar")]
    public event EventHandler<DatesSetEventArgs>? DatesSet;

    /// <summary>Raised when a day or a time is clicked (callback dateClick).</summary>
    public event EventHandler<DateClickEventArgs>? DateClick;

    /// <summary>
    /// Raised before an event is drawn; draw it yourself and set <see cref="EventDrawingEventArgs.Handled"/> to replace
    /// the built-in drawing (custom drawing, docs/spec/06). Call Invalidate after changing what it draws.
    /// </summary>
    public event EventHandler<EventDrawingEventArgs>? CustomDrawEvent;

    private bool RaiseCustomDrawEvent(EventDrawingEventArgs e)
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

    /// <summary>Raised when a range of days or times was selected (callback select). The Avalonia and WPF controls name it Select.</summary>
    public event EventHandler<SelectEventArgs>? DatesSelected;

    /// <summary>The events (option "events"; named so because <c>Component.Events</c> exists). An <see cref="INotifyCollectionChanged"/> collection is followed.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IEnumerable<EventInput>? CalendarEvents
    {
        get => _events;
        set
        {
            if (_observedEvents != null) _observedEvents.CollectionChanged -= OnEventsCollectionChanged;
            _events = value;
            _observedEvents = value as INotifyCollectionChanged;
            if (_observedEvents != null) _observedEvents.CollectionChanged += OnEventsCollectionChanged;
            Engine.SetOption(CalendarOptionKeys.Events, value?.ToArray() ?? Array.Empty<EventInput>());
        }
    }

    /// <summary>The resources of the resource views (option resources; named as <see cref="CalendarEvents"/>). An <see cref="INotifyCollectionChanged"/> collection is followed.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IEnumerable<ResourceInput>? CalendarResources
    {
        get => _resourcesInput;
        set
        {
            if (_observedResources != null) _observedResources.CollectionChanged -= OnResourcesCollectionChanged;
            _resourcesInput = value;
            _observedResources = value as INotifyCollectionChanged;
            if (_observedResources != null) _observedResources.CollectionChanged += OnResourcesCollectionChanged;
            Engine.SetOption(CalendarOptionKeys.Resources, value?.ToArray() ?? Array.Empty<ResourceInput>());
        }
    }

    private void OnResourcesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        Engine.SetOption(CalendarOptionKeys.Resources, ((IEnumerable)sender!).Cast<ResourceInput>().ToArray());

    /// <summary>The view shown (option view): dayGridMonth, timeGridWeek, listWeek, …</summary>
    [Category("Calendar"), DefaultValue("dayGridMonth"), TypeConverter(typeof(ViewNameConverter))]
    [Description("The view shown (option view): dayGridMonth, timeGridWeek, listWeek, …")]
    public string View
    {
        get => Engine.Options.View;
        set => Engine.SetOption(CalendarOptionKeys.View, value);
    }

    /// <summary>The first day of the week (option firstDay).</summary>
    [Category("Calendar"), DefaultValue(DayOfWeek.Sunday), Description("The first day of the week (option firstDay).")]
    public DayOfWeek FirstDay
    {
        get => Engine.GetOption(CalendarOptionKeys.FirstDay);
        set => Engine.SetOption(CalendarOptionKeys.FirstDay, value);
    }

    /// <summary>Limit the events of a day cell to its height and show "+N more" (option dayMaxEvents).</summary>
    [Category("Calendar"), DefaultValue(false), Description("Limit the events of a day cell to its height and show \"+N more\" (option dayMaxEvents).")]
    public bool DayMaxEvents
    {
        get => Engine.GetOption(CalendarOptionKeys.DayMaxEvents);
        set => Engine.SetOption(CalendarOptionKeys.DayMaxEvents, value);
    }

    /// <summary>Show week numbers (option weekNumbers).</summary>
    [Category("Calendar"), DefaultValue(false), Description("Show week numbers (option weekNumbers).")]
    public bool WeekNumbers
    {
        get => Engine.GetOption(CalendarOptionKeys.WeekNumbers);
        set => Engine.SetOption(CalendarOptionKeys.WeekNumbers, value);
    }

    /// <summary>The culture of texts and formats (option locale); empty means the current culture.</summary>
    [Category("Calendar"), DefaultValue(null), Description("The culture of texts and formats (option locale); empty means the current culture.")]
    public CultureInfo? Culture
    {
        get => Engine.GetOption(CalendarOptionKeys.Culture);
        set => Engine.SetOption(CalendarOptionKeys.Culture, value);
    }

    /// <summary>The toolbar items (option headerToolbar) as "start | center | end": title, prev, next, today, view names and custom buttons; commas join a button group.</summary>
    [Category("Calendar"), Description("The toolbar items (option headerToolbar) as \"start | center | end\": title, prev, next, today, view names and custom buttons; commas join a button group.")]
    public HeaderToolbar HeaderToolbar
    {
        get => Engine.GetOption(CalendarOptionKeys.HeaderToolbar);
        set => Engine.SetOption(CalendarOptionKeys.HeaderToolbar, value ?? HeaderToolbar.None);
    }

    private bool ShouldSerializeHeaderToolbar() => HeaderToolbar != HeaderToolbar.Default;

    private void ResetHeaderToolbar() => HeaderToolbar = HeaderToolbar.Default;

    /// <summary>The colors: Light or Dark (other themes are set from code).</summary>
    [Category("Calendar Appearance"), Description("The colors: Light or Dark (other themes are set from code).")]
    public CalendarTheme CalendarTheme
    {
        get => _theme;
        set
        {
            _theme = value ?? throw new ArgumentNullException(nameof(value));
            InvalidateLayout();
        }
    }

    /// <summary>The client area showing the scrolling body of the view (body layout coordinates are relative to it, plus the scroll offset).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Rectangle BodyBounds => _bodyViewport;

    /// <summary>The vertical scroll offset of the body, in pixels.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int ScrollOffset
    {
        get => ScrollY;
        set
        {
            if (!_layoutValid) PerformCalendarLayout();
            if (!_scrollBar.Visible) return;
            _scrollBar.Value = Math.Max(0, Math.Min(Math.Max(0, _scrollBar.Maximum - _scrollBar.LargeChange + 1), value));
        }
    }

    /// <summary>The day whose "+N more" popup is open.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime? PopupDate => _popupDate;

    // --- methods (docs/spec/02-api.md §4)

    /// <summary>Move forward by the dateIncrement option, or by the duration of the view when it is not set (method next).</summary>
    public void Next() => Engine.Next();
    /// <summary>Move backward by the dateIncrement option, or by the duration of the view when it is not set (method prev).</summary>
    public void Prev() => Engine.Prev();
    /// <summary>Show the range that contains the date (method gotoDate; sets the option date).</summary>
    /// <param name="date">The date to show; null means today.</param>
    public void GotoDate(DateTime? date = null) => Engine.GotoDate(date);
    /// <summary>Show the range that contains today.</summary>
    public void GotoToday() => Engine.GotoToday();
    /// <summary>Add an event to the calendar (method addEvent).</summary>
    /// <returns>The added event; null when the input has no start.</returns>
    public CalendarEvent? AddEvent(EventInput input) => Engine.AddEvent(input);
    /// <summary>Replace the event that has the same id as the input (method updateEvent).</summary>
    /// <returns>The new event; null when there is no event with that id or the input has no start.</returns>
    public CalendarEvent? UpdateEvent(EventInput input) => Engine.UpdateEvent(input);
    /// <summary>The event with the id, or null when there is none (method getEventById).</summary>
    public CalendarEvent? GetEventById(string id) => Engine.GetEventById(id);
    /// <summary>A copy of the list of the events in the calendar (method getEvents).</summary>
    public IReadOnlyList<CalendarEvent> GetEvents() => Engine.GetEvents();
    /// <summary>Remove the event with the id; does nothing when there is none (method removeEventById).</summary>
    public void RemoveEventById(string id) => Engine.RemoveEventById(id);

    /// <summary>The size of a newly created control: 800 x 600 pixels.</summary>
    protected override Size DefaultSize => new(800, 600);

    // ---------------------------------------------------------------------------------------------
    // State
    // ---------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Engine.Initialize();
    }

    private void OnEventsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        Engine.SetOption(CalendarOptionKeys.Events, ((IEnumerable)sender!).Cast<EventInput>().ToArray());

    private void OnEngineStateChanged()
    {
        InvalidateLayout();
    }

    private void InvalidateLayout()
    {
        _layoutValid = false;
        Invalidate();
    }

    /// <inheritdoc/>
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        InvalidateLayout();
    }

    /// <inheritdoc/>
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        InvalidateLayout();
    }

    /// <inheritdoc/>
    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        InvalidateLayout();
    }

    /// <summary>Lay out the toolbar and the view for the current size (called before painting).</summary>
    public void PerformCalendarLayout()
    {
        using var d = new GdiDrawing(this, _theme);
        LayoutCalendar(d);
    }

    private void LayoutCalendar(GdiDrawing d)
    {
        var client = ClientRectangle;
        LayoutToolbar(d, client);
        var top = _toolbarBounds.Height > 0 ? _toolbarBounds.Bottom + d.Px(16) : client.Top;
        _viewBounds = Rectangle.FromLTRB(client.Left, top, client.Right, client.Bottom);
        DayGridLayout = null;

        if (Engine.ViewDefinition.Family == ViewFamily.DayGrid && _viewBounds.Width > 2 && _viewBounds.Height > 2)
        {
            var inner = Rectangle.Inflate(_viewBounds, -1, -1);
            var m = d.Metrics;
            var headerHeight = (int)Math.Ceiling(m.HeaderHeight);
            _headerBounds = new Rectangle(inner.X, inner.Y, inner.Width, headerHeight);
            _bodyViewport = Rectangle.FromLTRB(inner.X, inner.Y + headerHeight, inner.Right, inner.Bottom);
            var layout = CalendarUI.DayGridLayout.Build(Engine, _bodyViewport.Width, _bodyViewport.Height, m);
            var scrollWidth = SystemInformation.VerticalScrollBarWidth;
            if (layout.BodyHeight > _bodyViewport.Height + 0.5 && _bodyViewport.Width > scrollWidth)
            {
                _bodyViewport.Width -= scrollWidth;
                _headerBounds.Width -= scrollWidth;
                layout = CalendarUI.DayGridLayout.Build(Engine, _bodyViewport.Width, _bodyViewport.Height, m);
                ShowScrollBar(layout.BodyHeight, (int)m.EventHeight);
            }
            else
            {
                _scrollBar.Visible = false;
                _scrollBar.Value = 0;
            }
            DayGridLayout = layout;
        }
        else if (Engine.ViewDefinition.Family == ViewFamily.TimeGrid && _viewBounds.Width > 2 && _viewBounds.Height > 2)
        {
            LayoutTimeGrid(d, Rectangle.Inflate(_viewBounds, -1, -1));
        }
        else if (Engine.ViewDefinition.Family == ViewFamily.List && _viewBounds.Width > 2 && _viewBounds.Height > 2)
        {
            LayoutList(d, Rectangle.Inflate(_viewBounds, -1, -1));
        }
        else if (Engine.ViewDefinition.Family == ViewFamily.Timeline && _viewBounds.Width > 2 && _viewBounds.Height > 2)
        {
            LayoutTimeline(d, Rectangle.Inflate(_viewBounds, -1, -1));
        }
        else
        {
            _scrollBar.Visible = false;
        }
        if (Engine.ViewDefinition.Family != ViewFamily.Timeline)
        {
            TimelineLayout = null;
            _hScrollBar.Visible = false;
            _hScrollBar.Value = 0;
        }
        if (Engine.ViewDefinition.Family != ViewFamily.TimeGrid) TimeGridLayout = null;
        if (Engine.ViewDefinition.Family != ViewFamily.List) ListLayout = null;

        if (_popupDate != null && PopupCell == null) _popupDate = null;
        LayoutPopup(d);
        _layoutValid = true;
    }

    private int ScrollY => _scrollBar.Visible ? _scrollBar.Value : 0;

    /// <summary>Show the scroll bar at the end of the body viewport for a body of the given height.</summary>
    private void ShowScrollBar(double bodyHeight, int smallChange)
    {
        _scrollBar.SetBounds(_bodyViewport.Right, _bodyViewport.Y, SystemInformation.VerticalScrollBarWidth, _bodyViewport.Height);
        _scrollBar.Maximum = (int)Math.Ceiling(bodyHeight);
        _scrollBar.LargeChange = Math.Max(1, _bodyViewport.Height);
        _scrollBar.SmallChange = Math.Max(1, smallChange);
        _scrollBar.Value = Math.Min(_scrollBar.Value, Math.Max(0, _scrollBar.Maximum - _scrollBar.LargeChange + 1));
        _scrollBar.Visible = true;
    }

    // ---------------------------------------------------------------------------------------------
    // Toolbar (Toolbar.svelte, toolbar.css)
    // ---------------------------------------------------------------------------------------------

    private sealed class ToolbarHit
    {
        public ToolbarItem Item = null!;
        public Rectangle Bounds;
        public string Position = "";  // single, first, middle, last
    }

    private void LayoutToolbar(GdiDrawing d, Rectangle client)
    {
        _toolbarHits.Clear();
        var model = Engine.Toolbar;
        if (model.IsEmpty)
        {
            _toolbarBounds = new Rectangle(client.X, client.Y, client.Width, 0);
            return;
        }
        var buttonHeight = d.LineHeight + 2 * d.Px(6) + 2;
        var titleHeight = GdiDrawing.MeasureText("Ag", d.TitleFont).Height;
        var height = Math.Max(buttonHeight, titleHeight);
        _toolbarBounds = new Rectangle(client.X, client.Y, client.Width, height);
        var gap = d.Px(12);

        int Width(ToolbarItem item) => item.Kind switch
        {
            ToolbarItemKind.Title => GdiDrawing.MeasureText(item.Text, d.TitleFont).Width,
            ToolbarItemKind.Prev or ToolbarItemKind.Next => GdiDrawing.MeasureText(item.Text, d.ArrowFont).Width + 2 * d.Px(12),
            _ => GdiDrawing.MeasureText(item.Text, d.Font).Width + 2 * d.Px(12) + 2,
        };

        List<ToolbarHit> Section(IReadOnlyList<ToolbarGroup> groups, out int width)
        {
            var hits = new List<ToolbarHit>();
            var x = 0;
            foreach (var group in groups)
            {
                if (hits.Count > 0) x += gap;
                for (var i = 0; i < group.Items.Count; i++)
                {
                    var item = group.Items[i];
                    var w = Width(item);
                    var h = item.Kind == ToolbarItemKind.Title ? titleHeight : buttonHeight;
                    hits.Add(new ToolbarHit
                    {
                        Item = item,
                        Bounds = new Rectangle(x, (height - h) / 2, w, h),
                        Position = group.Items.Count == 1 ? "single" : i == 0 ? "first" : i == group.Items.Count - 1 ? "last" : "middle",
                    });
                    x += w - (i < group.Items.Count - 1 ? 1 : 0);  // grouped buttons share their border
                }
            }
            width = x;
            return hits;
        }

        void Place(List<ToolbarHit> hits, int offsetX)
        {
            foreach (var hit in hits)
            {
                hit.Bounds.Offset(client.X + offsetX, client.Y);
                _toolbarHits.Add(hit);
            }
        }

        var start = Section(model.Start, out _);
        var center = Section(model.Center, out var centerWidth);
        var end = Section(model.End, out var endWidth);
        Place(start, 0);
        Place(center, (client.Width - centerWidth) / 2);
        Place(end, client.Width - endWidth);
    }

    private void PaintToolbar(Graphics g, GdiDrawing d)
    {
        var theme = d.Theme;
        var radius = d.Px(4);
        foreach (var hit in _toolbarHits)
        {
            var item = hit.Item;
            if (item.Kind == ToolbarItemKind.Title)
            {
                GdiDrawing.DrawText(g, item.Text, d.TitleFont, hit.Bounds, d.Text, TextFormatFlags.VerticalCenter);
                continue;
            }
            var hot = item.IsEnabled && (item.IsActive || hit == _hoverItem);
            var fill = d.ColorOf(hot ? theme.ButtonActiveBackground : theme.ButtonBackground);
            var border = d.ColorOf(hot ? theme.ButtonActiveBorder : theme.ButtonBorder);
            float tl = radius, tr = radius, br = radius, bl = radius;
            if (hit.Position is "first" or "middle") tr = br = 0;
            if (hit.Position is "last" or "middle") tl = bl = 0;
            var r = new RectangleF(hit.Bounds.X + 0.5f, hit.Bounds.Y + 0.5f, hit.Bounds.Width - 1, hit.Bounds.Height - 1);
            using (var path = GdiDrawing.RoundedRect(r, tl, tr, br, bl))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
            var textColor = item.IsEnabled ? d.Text : GdiDrawing.Blend(d.Text, fill, 0.4);
            var font = item.Kind is ToolbarItemKind.Prev or ToolbarItemKind.Next ? d.ArrowFont : d.Font;
            GdiDrawing.DrawText(g, item.Text, font, hit.Bounds, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // Painting
    // ---------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnPaint(PaintEventArgs e)
    {
        using var d = new GdiDrawing(this, _theme);
        if (!_layoutValid) LayoutCalendar(d);
        var g = e.Graphics;
        g.Clear(d.ColorOf(_theme.Background));
        g.SmoothingMode = SmoothingMode.AntiAlias;
        PaintToolbar(g, d);

        using (var pen = new Pen(d.Border))
        {
            g.DrawRectangle(pen, _viewBounds.X, _viewBounds.Y, _viewBounds.Width - 1, _viewBounds.Height - 1);
        }
        if (DayGridLayout is { } layout)
        {
            PaintHeader(g, d, layout);
            var state = g.Save();
            g.SetClip(_bodyViewport);
            g.TranslateTransform(_bodyViewport.X, _bodyViewport.Y - ScrollY);
            PaintBody(g, d, layout);
            g.Restore(state);
            PaintPopup(g, d, layout);
        }
        else if (TimeGridLayout is { } timeLayout)
        {
            PaintTimeGrid(g, d, timeLayout);
        }
        else if (ListLayout is { } listLayout)
        {
            PaintList(g, d, listLayout);
        }
        else if (TimelineLayout is { } timelineLayout)
        {
            PaintTimeline(g, d, timelineLayout);
        }
        else if (_viewBounds.Height > 0)
        {
            GdiDrawing.DrawText(g, $"{Engine.View.Type}: not implemented yet", Font, _viewBounds, d.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    private void PaintHeader(Graphics g, GdiDrawing d, DayGridLayout layout)
    {
        using var pen = new Pen(d.Border);
        for (var i = 0; i < layout.HeaderCells.Count; i++)
        {
            var cell = layout.HeaderCells[i];
            var r = GdiDrawing.ToRectangle(cell.Bounds);
            r.Offset(_headerBounds.X, _headerBounds.Y);
            GdiDrawing.DrawText(g, cell.Text, Font, new Rectangle(r.X + 3, r.Y, r.Width - 6, r.Height - 1), d.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            g.DrawLine(pen, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
            if (i < layout.HeaderCells.Count - 1) g.DrawLine(pen, r.Right - 1, r.Y, r.Right - 1, r.Bottom);
        }
    }

    private void PaintBody(Graphics g, GdiDrawing d, DayGridLayout layout)
    {
        var theme = d.Theme;
        var m = layout.Metrics;
        var pad = (int)m.EventColumnGap;
        using var borderPen = new Pen(d.Border);

        foreach (var cell in layout.Cells)
        {
            var r = GdiDrawing.ToRectangle(cell.Bounds);
            var fill = d.ColorOf(cell.IsHighlighted ? theme.HighlightBackground : cell.IsToday ? theme.TodayBackground : theme.Background);
            if (cell.IsDisabled) fill = GdiDrawing.Blend(d.ColorOf(theme.BackgroundEvent), fill, theme.BackgroundEventOpacity);
            using (var brush = new SolidBrush(fill)) g.FillRectangle(brush, r);
            if (!cell.IsLastColumn) g.DrawLine(borderPen, r.Right - 1, r.Y, r.Right - 1, r.Bottom);
            if (!cell.IsLastRow) g.DrawLine(borderPen, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);

            var head = new Rectangle(r.X + pad, r.Y, r.Width - 2 * pad, (int)m.DayHeadHeight);
            var dayColor = cell.IsOtherMonth ? GdiDrawing.Blend(d.Text, fill, theme.OtherMonthOpacity) : d.Text;
            GdiDrawing.DrawText(g, cell.DayText, Font, head, dayColor, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            if (cell.WeekNumberText != null)
            {
                GdiDrawing.DrawText(g, cell.WeekNumberText, d.SmallFont, head, d.ColorOf(theme.ButtonActiveBorder),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
        }

        foreach (var box in layout.BackgroundEvents)
        {
            var color = d.TryColor(box.BackgroundColor) ?? d.ColorOf(theme.BackgroundEvent);
            using var brush = new SolidBrush(Color.FromArgb((int)(theme.BackgroundEventOpacity * 255), color));
            g.FillRectangle(brush, GdiDrawing.ToRectangle(box.Bounds));
        }

        PaintSelection(g, d, layout.Selection, layout.SelectionColor);
        foreach (var box in layout.Events)
        {
            if (box.IsHidden) continue;
            DrawEvent(g, d, GdiDrawing.ToRectangle(box.Bounds), box.Event, box.Title, box.TimeText, box.StartClipped,
                box.EndClipped, box.BackgroundColor, box.TextColor, OpacityOf(box.IsGhost, box.IsPreview));
        }

        foreach (var cell in layout.Cells)
        {
            if (cell.MoreLinkBounds is not { } bounds || cell.MoreLinkText == null) continue;
            GdiDrawing.DrawText(g, cell.MoreLinkText, d.SmallFont, GdiDrawing.ToRectangle(bounds), d.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }

    /// <summary>An event bar: rounded background, then the time and the title on one line (BaseEvent.svelte).</summary>
    private void DrawEvent(Graphics g, GdiDrawing d, Rectangle r, CalendarEvent ev, string title, string timeText,
        bool startClipped, bool endClipped, string? backgroundColor, string? textColor, double opacity = 1, int textLeft = int.MinValue)
    {
        if (r.Width <= 0 || r.Height <= 0) return;
        var fill = Faded(d, d.TryColor(backgroundColor) ?? d.ColorOf(d.Theme.EventBackground), opacity);
        var color = Faded(d, d.TryColor(textColor) ?? d.ColorOf(d.Theme.EventText), opacity);
        if (RaiseCustomDrawEvent(new EventDrawingEventArgs(g, r, ev, title, timeText, fill, color, false))) return;
        var radius = 3 * d.Scale;
        using (var path = GdiDrawing.RoundedRect(new RectangleF(r.X, r.Y, r.Width, r.Height),
                   startClipped ? 0 : radius, endClipped ? 0 : radius, endClipped ? 0 : radius, startClipped ? 0 : radius))
        using (var brush = new SolidBrush(fill))
        {
            g.FillPath(brush, path);
        }
        // Timelines keep the text in sight when the event starts left of the view (events.css sticky .ec-event-title)
        var x = Math.Max(r.X, textLeft) + 2;
        var right = r.Right - 2;
        if (timeText.Length > 0)
        {
            var w = Math.Min(GdiDrawing.MeasureText(timeText, d.SmallFont).Width, right - x);
            GdiDrawing.DrawText(g, timeText, d.SmallFont, new Rectangle(x, r.Y, w, r.Height), color, TextFormatFlags.VerticalCenter);
            x += w + 3;
        }
        if (right - x > 4 && title.Length > 0)
        {
            GdiDrawing.DrawText(g, title, d.SmallFont, Rectangle.FromLTRB(x, r.Y, right, r.Bottom), color, TextFormatFlags.VerticalCenter);
        }
    }

    // ---------------------------------------------------------------------------------------------
    // "+N more" popup (Popup.svelte)
    // ---------------------------------------------------------------------------------------------

    private DayGridCell? PopupCell =>
        _popupDate is { } date ? DayGridLayout?.Cells.FirstOrDefault(c => c.Date == date) : null;

    private void LayoutPopup(GdiDrawing d)
    {
        _popupBounds = Rectangle.Empty;
        if (DayGridLayout is not { } layout || PopupCell is not { } cell) return;
        var pad = d.Px(6);
        var titleHeight = d.LineHeight + 2 * pad;
        var count = layout.GetPopupEvents(cell).Count;
        var desired = titleHeight + count * ((int)layout.Metrics.EventHeight + 1) + 2 * pad;
        var grid = _bodyViewport;
        var width = Math.Min(grid.Width, Math.Max((int)(cell.Bounds.Width * 1.1), d.Px(220)));
        var height = Math.Min(grid.Height, desired);
        var cellRect = GdiDrawing.ToRectangle(cell.Bounds);
        cellRect.Offset(grid.X, grid.Y - ScrollY);
        var x = cellRect.X + (cellRect.Width - width) / 2;
        var y = cellRect.Y + (cellRect.Height - height) / 2;
        x = Math.Max(grid.X, Math.Min(x, grid.Right - width));
        y = Math.Max(grid.Y, Math.Min(y, grid.Bottom - height));
        _popupBounds = new Rectangle(x, y, width, height);
        _popupRowsTop = y + titleHeight;
        var closeSize = GdiDrawing.MeasureText("×", d.ArrowFont);
        _popupCloseBounds = new Rectangle(_popupBounds.Right - pad - closeSize.Width - 4, _popupBounds.Y, closeSize.Width + 8, titleHeight);
    }

    private void PaintPopup(Graphics g, GdiDrawing d, DayGridLayout layout)
    {
        if (PopupCell is not { } cell || _popupBounds.IsEmpty) return;
        var theme = d.Theme;
        var r = _popupBounds;
        var pad = d.Px(6);
        using (var shadow = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
        using (var shadowPath = GdiDrawing.RoundedRect(new RectangleF(r.X + 1, r.Y + 3, r.Width, r.Height), 5, 5, 5, 5))
        {
            g.FillPath(shadow, shadowPath);
        }
        using (var path = GdiDrawing.RoundedRect(new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1, r.Height - 1), 4, 4, 4, 4))
        using (var brush = new SolidBrush(d.ColorOf(theme.PopupBackground)))
        using (var pen = new Pen(d.Border))
        {
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }
        var titleHeight = d.LineHeight + 2 * pad;
        GdiDrawing.DrawText(g, "×", d.ArrowFont, _popupCloseBounds, d.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        GdiDrawing.DrawText(g, layout.GetPopupTitle(cell), Font,
            Rectangle.FromLTRB(r.X + pad, r.Y, _popupCloseBounds.X - pad, r.Y + titleHeight), d.Text, TextFormatFlags.VerticalCenter);

        var state = g.Save();
        g.SetClip(Rectangle.FromLTRB(r.X, r.Y + titleHeight, r.Right, r.Bottom - 1));
        var y = r.Y + titleHeight;
        var eventHeight = (int)layout.Metrics.EventHeight;
        foreach (var e in layout.GetPopupEvents(cell))
        {
            DrawEvent(g, d, new Rectangle(r.X + pad, y, r.Width - 2 * pad, eventHeight), e.Event, e.Title, e.TimeText,
                e.StartClipped, e.EndClipped, e.BackgroundColor, e.TextColor);
            y += eventHeight + 1;
        }
        g.Restore(state);
    }

    /// <summary>Open the "+N more" popup of a day (as clicking its link does).</summary>
    public void OpenPopup(DateTime date)
    {
        _popupDate = date.Date;
        InvalidateLayout();
    }

    /// <summary>Close the "+N more" popup; does nothing when none is open.</summary>
    public void ClosePopup()
    {
        if (_popupDate == null) return;
        _popupDate = null;
        InvalidateLayout();
    }

    // ---------------------------------------------------------------------------------------------
    // Input
    // ---------------------------------------------------------------------------------------------

    private ToolbarHit? ToolbarHitAt(Point p) =>
        _toolbarHits.FirstOrDefault(h => h.Item.Kind != ToolbarItemKind.Title && h.Bounds.Contains(p));

    private DayGridCell? MoreLinkAt(Point p)
    {
        if (DayGridLayout is not { } layout || !_bodyViewport.Contains(p)) return null;
        double x = p.X - _bodyViewport.X, y = p.Y - _bodyViewport.Y + ScrollY;
        return layout.Cells.FirstOrDefault(c => c.MoreLinkBounds is { } b && b.Contains(x, y));
    }

    /// <inheritdoc/>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!_layoutValid) PerformCalendarLayout();
        if (InteractionMouseMove(e.Location)) return;
        var hoverCursor = _popupBounds.Contains(e.Location) ? null : InteractionHover(e.Location);
        var hit = _popupBounds.Contains(e.Location) ? null : ToolbarHitAt(e.Location);
        var expander = TimelineExpanderAt(e.Location);
        if (hit != _hoverItem)
        {
            _hoverItem = hit;
            _toolTip.SetToolTip(this, hit?.Item.ToolTip);
            Invalidate(_toolbarBounds);
        }
        if (expander?.ExpanderToolTip != _expanderToolTip)
        {
            // The tooltip of the expander under the mouse: "Expand" / "Collapse" (Expander.svelte title)
            _expanderToolTip = expander?.ExpanderToolTip;
            if (hit == null) _toolTip.SetToolTip(this, _expanderToolTip);
        }
        var clickable = (hit != null && hit.Item.IsEnabled) || (!_popupBounds.Contains(e.Location) && MoreLinkAt(e.Location) != null) ||
                        _popupCloseBounds.Contains(e.Location) && !_popupBounds.IsEmpty;
        clickable |= PopupEventAt(e.Location) != null || expander != null;
        Cursor = hoverCursor ?? (clickable ? Cursors.Hand : Cursors.Default);
    }

    /// <inheritdoc/>
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_pressedSurface == Surface.None)
        {
            Interaction.HoverEvent(null);
            Interaction.Hover(null);
        }
        if (_hoverItem != null)
        {
            _hoverItem = null;
            Invalidate(_toolbarBounds);
        }
    }

    /// <inheritdoc/>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (e.Button != MouseButtons.Left) return;
        if (!_layoutValid) PerformCalendarLayout();
        if (!_popupBounds.IsEmpty)
        {
            if (_popupBounds.Contains(e.Location) && !_popupCloseBounds.Contains(e.Location))
            {
                if (PopupEventAt(e.Location) is { } popupEvent) Interaction.ClickEvent(popupEvent);
                return;
            }
            ClosePopup();
            if (_popupBounds.Contains(e.Location)) return;
        }
        _pressedItem = ToolbarHitAt(e.Location);
        if (_pressedItem != null) return;
        if (MoreLinkAt(e.Location) is { } cell)
        {
            OpenPopup(cell.Date);
            return;
        }
        if (TimelineSidebarClick(e.Location)) return;
        if (InteractionMouseDown(e.Location)) return;
        if (ListLayout is { } list && _bodyViewport.Contains(e.Location))
        {
            list.ClickNoEvents(e.X - _bodyViewport.X, e.Y - _bodyViewport.Y + ScrollY);
        }
    }

    /// <inheritdoc/>
    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (InteractionMouseUp(e.Location)) return;
        var pressed = _pressedItem;
        _pressedItem = null;
        if (pressed != null && ToolbarHitAt(e.Location) == pressed)
        {
            InvokeToolbarItem(pressed.Item);
        }
    }

    /// <inheritdoc/>
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        // Shift + wheel, or the wheel without a vertical scroll bar, scrolls a timeline along the time
        if (_hScrollBar.Visible && (ModifierKeys.HasFlag(Keys.Shift) || !_scrollBar.Visible))
        {
            _hScrollBar.Value = Math.Max(0, Math.Min(MaxScrollX, _hScrollBar.Value + _hScrollBar.SmallChange * 3 * -Math.Sign(e.Delta)));
            return;
        }
        if (!_scrollBar.Visible) return;
        var step = _scrollBar.SmallChange * 3 * -Math.Sign(e.Delta);
        var max = Math.Max(0, _scrollBar.Maximum - _scrollBar.LargeChange + 1);
        _scrollBar.Value = Math.Max(0, Math.Min(max, _scrollBar.Value + step));
        if (_popupDate != null) InvalidateLayout();
    }

    /// <inheritdoc/>
    protected override bool IsInputKey(Keys keyData) => keyData == Keys.Escape || base.IsInputKey(keyData);

    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode != Keys.Escape) return;
        if (Interaction.Kind != InteractionKind.None)
        {
            CancelInteraction();
            e.Handled = true;
        }
        else if (_popupDate != null)
        {
            ClosePopup();
            e.Handled = true;
        }
    }

    private bool ShouldSerializeCalendarTheme() =>
        _theme != CalendarTheme.Light && CalendarThemeConverter.NameOf(_theme) != null;

    private void ResetCalendarTheme() => CalendarTheme = CalendarTheme.Light;

    /// <summary>The toolbar item under a client point (e.g. for a designer letting toolbar clicks through), or null.</summary>
    public ToolbarItem? ToolbarItemAt(Point point)
    {
        if (!_layoutValid) PerformCalendarLayout();
        return ToolbarHitAt(point)?.Item;
    }

    /// <summary>Click a toolbar item by name (for tests and keyboard shortcuts of the host).</summary>
    public bool ClickToolbarItem(string name)
    {
        if (!_layoutValid) PerformCalendarLayout();
        var hit = _toolbarHits.FirstOrDefault(h => h.Item.Name == name);
        if (hit == null || !hit.Item.IsEnabled) return false;
        InvokeToolbarItem(hit.Item);
        return true;
    }

    /// <summary>Set by the designer to take over toolbar clicks (a view button there changes the View property); true when handled.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal Func<ToolbarItem, bool>? ToolbarItemInvoking { get; set; }

    private void InvokeToolbarItem(ToolbarItem item)
    {
        if (ToolbarItemInvoking?.Invoke(item) == true) return;
        Engine.InvokeToolbarItem(item);
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _toolTip.Dispose();
            _nowTimer.Dispose();
            _hScrollBar.Dispose();
            _dragScrollTimer.Dispose();
            if (_observedEvents != null) _observedEvents.CollectionChanged -= OnEventsCollectionChanged;
            if (_observedResources != null) _observedResources.CollectionChanged -= OnResourcesCollectionChanged;
            _observedEvents = null;
            _observedResources = null;
        }
        base.Dispose(disposing);
    }
}
