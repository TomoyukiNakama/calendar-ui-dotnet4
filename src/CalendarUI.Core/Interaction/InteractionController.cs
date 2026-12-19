using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

/// <summary>The interaction in progress.</summary>
public enum InteractionKind
{
    /// <summary>No pointer is down.</summary>
    None,
    /// <summary>The pointer went down on a draggable event: it is moved once the pointer went eventDragMinDistance, otherwise released as a click.</summary>
    Drag,
    /// <summary>The pointer went down on the resizer at the end of an event: its end is being changed.</summary>
    ResizeEnd,
    /// <summary>The pointer went down on the resizer at the start of an event (option eventResizableFromStart): its start is being changed.</summary>
    ResizeStart,
    /// <summary>The pointer went down on a day or a time with selectable on: a range is selected once the pointer went selectMinDistance, otherwise it is a date click.</summary>
    Select,
    /// <summary>The pointer went down on a day or a time that cannot be selected: dateClick is raised on release.</summary>
    DateClick,
    /// <summary>The pointer went down on an event that cannot be dragged: eventClick is raised on release.</summary>
    EventClick,
    /// <summary>The pointer went down on a disabled day (outside validRange): nothing is raised.</summary>
    NoAction,
}

/// <summary>
/// The pointer interactions as a state machine (plugins/interaction/Action.svelte). The UI reports where the pointer
/// went down (an event, a resizer or a day/time) and then its moves and release with the <see cref="DateHit"/> under it;
/// the controller keeps a preview of the change, asks the constraints, and raises the engine notifications.
/// </summary>
public sealed class InteractionController
{
    private readonly CalendarEngine _engine;
    private bool _interacting;
    private bool _refused;
    private bool _selected;
    private CalendarEvent? _event;          // the event acted on, or the dummy slot of a selection
    private CalendarEvent? _preview;        // the preview (or the selection being made) at its last allowed position
    private DateTime _date;                 // the anchor date the pointer is compared with
    private bool _allDay;
    private PointerPoint _from;
    private CalendarDuration _delta;
    private DateTime _minResize;
    private CalendarDuration? _extraDuration;
    private CalendarDuration _selectStep;
    private CalendarEvent? _hoverEvent;
    private CalendarResource? _resource;    // the resource the interaction started in (resource views)
    private CalendarResource? _newResource; // the resource under the pointer while dragging

    internal InteractionController(CalendarEngine engine) => _engine = engine;

    /// <summary>What the pointer that is down is doing; <see cref="InteractionKind.None"/> when no pointer is down.</summary>
    public InteractionKind Kind { get; private set; }

    /// <summary>The pointer moved far enough: a drag, resize or selection is in progress.</summary>
    public bool IsInteracting => _interacting;

    /// <summary>The current position is refused by a constraint (show a "not allowed" cursor).</summary>
    public bool IsRefused => _refused;

    /// <summary>The interaction started in a grid of days (the UI keeps giving hits from that grid).</summary>
    public bool IsAllDay => _allDay;

    /// <summary>The step of drags, resizes and selections in time grids: snapDuration, else slotDuration.</summary>
    public CalendarDuration SnapDuration =>
        _engine.GetOption(CalendarOptionKeys.SnapDuration) is { Seconds: > 0 } snap ? snap
        : _engine.GetOption(CalendarOptionKeys.SlotDuration) is { Seconds: > 0 } slot ? slot
        : CalendarDuration.FromSeconds(1800);   // slots of whole days: times move by the time grid default

    /// <summary>
    /// Whether the event can be dragged: its StartEditable, else the eventStartEditable option, else its Editable, else the
    /// editable option. Background events and the temporary preview and pointer events never can.
    /// </summary>
    /// <param name="ev">The event.</param>
    public bool CanDrag(CalendarEvent ev) => InteractionActions.IsDraggable(ev,
        _engine.GetOption(CalendarOptionKeys.EventStartEditable), _engine.GetOption(CalendarOptionKeys.Editable));

    /// <summary>
    /// Whether the event can be resized: its DurationEditable, else the eventDurationEditable option, else its Editable, else
    /// the editable option. Background events and the temporary preview and pointer events never can.
    /// </summary>
    /// <param name="ev">The event.</param>
    public bool CanResize(CalendarEvent ev) => InteractionActions.IsResizable(ev,
        _engine.GetOption(CalendarOptionKeys.EventDurationEditable), _engine.GetOption(CalendarOptionKeys.Editable));

    // --- pointer down

    /// <summary>The pointer went down on an event: a drag when it is draggable, otherwise a click.</summary>
    public void PointerDownOnEvent(CalendarEvent ev, DateHit hit, PointerPoint point)
    {
        if (Kind != InteractionKind.None) return;
        if (ev is null) throw new ArgumentNullException(nameof(ev));
        Begin(CanDrag(ev) ? InteractionKind.Drag : InteractionKind.EventClick, hit, point);
        _event = _engine.GetEventById(ev.Id) ?? ev;
    }

    /// <summary>The resource ids of an event dragged from one resource to another (actions.js dragCandidate).</summary>
    public static IReadOnlyList<string> MoveResource(IReadOnlyList<string> resourceIds, CalendarResource? from, CalendarResource? to)
    {
        if (resourceIds is null) throw new ArgumentNullException(nameof(resourceIds));
        if (from == null || to == null || from.Id == to.Id) return resourceIds;
        var result = resourceIds.Where(id => id != from.Id).ToList();
        if (!result.Contains(to.Id)) result.Add(to.Id);
        return result;
    }

    /// <summary>The pointer went down on the resizer of an event part.</summary>
    /// <param name="ev">The event.</param>
    /// <param name="fromStart">The resizer at the start of the part.</param>
    /// <param name="zeroDuration">The part is shown as a zero duration event (its start equals its end).</param>
    /// <param name="hit">The hit under the pointer; only its grid kind (<see cref="DateHit.AllDay"/>) is used.</param>
    /// <param name="point">The pointer position.</param>
    public void PointerDownOnResizer(CalendarEvent ev, bool fromStart, bool zeroDuration, DateHit hit, PointerPoint point)
    {
        if (Kind != InteractionKind.None) return;
        if (ev is null) throw new ArgumentNullException(nameof(ev));
        if (!CanResize(ev) || fromStart && !_engine.GetOption(CalendarOptionKeys.EventResizableFromStart))
        {
            PointerDownOnEvent(ev, hit, point);
            return;
        }
        Begin(fromStart ? InteractionKind.ResizeStart : InteractionKind.ResizeEnd, hit, point);
        _event = _engine.GetEventById(ev.Id) ?? ev;
        (_date, _minResize, _extraDuration) = InteractionActions.PrepareResize(_event, fromStart, hit.AllDay, zeroDuration,
            hit.AllDay ? null : SnapDuration);
    }

    /// <summary>The pointer went down on a day or a time slot: a selection when selectable, otherwise a date click.</summary>
    public void PointerDownOnDate(DateHit hit, PointerPoint point)
    {
        if (Kind != InteractionKind.None) return;
        var select = _engine.GetOption(CalendarOptionKeys.Selectable) && _engine.ViewDefinition.Family != ViewFamily.List;
        Begin(hit.IsDisabled ? InteractionKind.NoAction : select ? InteractionKind.Select : InteractionKind.DateClick, hit, point);
        if (Kind == InteractionKind.Select)
        {
            _selectStep = hit.AllDay ? CalendarDuration.FromDays(1) : SnapDuration;
            _event = new CalendarEvent
            {
                Id = "{select}",
                AllDay = hit.AllDay,
                Start = hit.Date,
                End = DateMath.AddDuration(hit.Date, _selectStep),
                Display = EventDisplay.Preview,
                BackgroundColor = _engine.GetOption(CalendarOptionKeys.SelectBackgroundColor),
                ResourceIds = hit.Resource != null ? new[] { hit.Resource.Id } : Array.Empty<string>(),
            };
        }
    }

    private void Begin(InteractionKind kind, DateHit hit, PointerPoint point)
    {
        Kind = kind;
        _from = point;
        _date = hit.Date;
        _allDay = hit.AllDay;
        _resource = _newResource = hit.Resource;
        _interacting = _refused = false;
        _preview = null;
        _delta = CalendarDuration.Zero;
    }

    private bool Complex => Kind is InteractionKind.Drag or InteractionKind.ResizeEnd or InteractionKind.ResizeStart or InteractionKind.Select;

    private bool Resizing => Kind is InteractionKind.ResizeEnd or InteractionKind.ResizeStart;

    // --- move and release

    /// <summary>The pointer moved; <paramref name="hit"/> is the day or time under it, clamped to the grid the action started in.</summary>
    public void PointerMove(PointerPoint point, DateHit? hit)
    {
        if (!Complex) return;
        if (!_interacting)
        {
            var min = _engine.GetOption(Kind == InteractionKind.Select ? CalendarOptionKeys.SelectMinDistance : CalendarOptionKeys.EventDragMinDistance);
            var distance = Math.Sqrt(Math.Pow(point.X - _from.X, 2) + Math.Pow(point.Y - _from.Y, 2));
            if (distance < min) return;
            _interacting = true;
            ClearSelectedOnStart();
            if (Kind == InteractionKind.Select)
            {
                _preview = _event;
            }
            else
            {
                _engine.RaiseDragOrResizeStart(_event!, Resizing);
                _preview = _event! with { Display = EventDisplay.Preview };
                if (_extraDuration is { } extra) _preview = _preview with { End = DateMath.AddDuration(_preview.End, extra) };
            }
        }

        // A selection or a resize stays in the resource it started in (Action.svelte findPayload)
        if (hit is { Resource: { } r } && (Kind == InteractionKind.Select || Resizing) && !_event!.ResourceIds.Contains(r.Id))
        {
            hit = null;
        }
        if (hit is { } h && !h.IsDisabled && h.AllDay == _allDay)
        {
            IReadOnlyList<string>? resourceIds = null;
            _delta = CalendarDuration.FromSeconds((long)(h.Date - _date).TotalSeconds);
            DateTime start, end;
            var ev = _event!;
            if (Kind == InteractionKind.Select)
            {
                (start, end) = InteractionActions.SelectCandidate(ev.Start, ev.End, _delta, _selectStep);
            }
            else if (Kind == InteractionKind.Drag)
            {
                (start, end) = InteractionActions.DragCandidate(ev, _delta);
                if (_resource != null && h.Resource != null)
                {
                    resourceIds = MoveResource(ev.ResourceIds, _resource, h.Resource);
                }
            }
            else
            {
                (start, end, _delta) = InteractionActions.ResizeCandidate(_preview!.Start, _preview.End, ev, _delta,
                    Kind == InteractionKind.ResizeStart, _minResize, _extraDuration);
            }
            _refused = !Allowed(start, end, resourceIds ?? ev.ResourceIds, h.Resource);
            if (!_refused)
            {
                _preview = _preview! with { Start = start, End = end, ResourceIds = resourceIds ?? _preview!.ResourceIds };
                if (Kind == InteractionKind.Drag && h.Resource != null) _newResource = h.Resource;
            }
        }
        Publish();
    }

    /// <summary>The pointer was released.</summary>
    public void PointerUp(PointerPoint point, DateHit? hit)
    {
        if (_selected && _engine.GetOption(CalendarOptionKeys.UnselectAuto) && !(_interacting && Kind == InteractionKind.Select))
        {
            _engine.Unselect();
        }
        if (Kind == InteractionKind.None) return;
        if (_interacting)
        {
            Finish();
        }
        else if (Kind is InteractionKind.DateClick or InteractionKind.Select)
        {
            if (hit is { IsDisabled: false } h)
            {
                _engine.RaiseDateClick(new DateClickEventArgs(h.Date, h.AllDay, _engine.View) { Resource = h.Resource });
            }
        }
        else if (Kind is InteractionKind.EventClick or InteractionKind.Drag or InteractionKind.ResizeEnd or InteractionKind.ResizeStart)
        {
            _engine.RaiseEventClick(_event!);
        }
        Reset();
    }

    /// <summary>Cancel the interaction (Escape, lost capture): the event stays where it was, a selection is dropped.</summary>
    public void Cancel()
    {
        if (Kind == InteractionKind.None) return;
        if (_interacting)
        {
            _refused = true;
            Finish();
        }
        Reset();
    }

    /// <summary>The pointer hovers a time (or nothing): shows the "pointer" event when the option is on (Pointer.svelte).</summary>
    public void Hover(DateHit? hit)
    {
        CalendarEvent? pointer = null;
        if (Kind == InteractionKind.None && _engine.GetOption(CalendarOptionKeys.Pointer) && hit is { AllDay: false, IsDisabled: false } h)
        {
            pointer = new CalendarEvent
            {
                Id = "{pointer}",
                Start = h.Date,
                End = DateMath.AddDuration(h.Date, SnapDuration),
                Display = EventDisplay.Pointer,
                ResourceIds = h.Resource != null ? new[] { h.Resource.Id } : Array.Empty<string>(),
            };
        }
        _engine.SetInteractionState(_engine.InteractionPreview, _engine.GhostEventId, _engine.Selection, pointer);
    }

    /// <summary>The event under the pointer changed (eventMouseEnter / eventMouseLeave).</summary>
    public void HoverEvent(CalendarEvent? ev)
    {
        if (_hoverEvent == null && ev == null) return;
        if (_hoverEvent != null && ev != null && _hoverEvent.Id == ev.Id) return;
        if (_hoverEvent != null) _engine.RaiseEventPointerLeave(_hoverEvent);
        _hoverEvent = ev;
        if (ev != null) _engine.RaiseEventPointerEnter(ev);
    }

    /// <summary>A click on an event where it cannot be dragged (list rows, the "+N more" popup).</summary>
    public void ClickEvent(CalendarEvent ev)
    {
        if (ev is null) throw new ArgumentNullException(nameof(ev));
        if (Kind == InteractionKind.None) _engine.RaiseEventClick(ev);
    }

    private bool Allowed(DateTime start, DateTime end, IReadOnlyList<string> resourceIds, CalendarResource? resource)
    {
        if (Kind == InteractionKind.Select)
        {
            var constraint = _engine.GetOption(CalendarOptionKeys.SelectConstraint);
            return constraint == null || constraint(new SelectEventArgs(start, end, _allDay, _engine.View) { Resource = _resource });
        }
        var fn = _engine.GetOption(Kind == InteractionKind.Drag ? CalendarOptionKeys.DragConstraint : CalendarOptionKeys.ResizeConstraint);
        return fn == null || fn(ChangeArgs(_event! with { Start = start, End = end, ResourceIds = resourceIds }, _event!, null,
            Kind == InteractionKind.Drag ? resource ?? _newResource : _newResource));
    }

    private EventChangeEventArgs ChangeArgs(CalendarEvent ev, CalendarEvent oldEvent, Action? revert, CalendarResource? newResource)
    {
        var zero = CalendarDuration.Zero;
        return Kind switch
        {
            InteractionKind.ResizeStart => new EventChangeEventArgs(ev, oldEvent, zero, _delta, zero, _engine.View, revert),
            InteractionKind.ResizeEnd => new EventChangeEventArgs(ev, oldEvent, zero, zero, _delta, _engine.View, revert),
            _ => new EventChangeEventArgs(ev, oldEvent, _delta, zero, zero, _engine.View, revert)
            {
                // Action.svelte createCallbackInfo: only when the resource changed
                OldResource = _resource != null && newResource != null && newResource.Id != _resource.Id ? _resource : null,
                NewResource = _resource != null && newResource != null && newResource.Id != _resource.Id ? newResource : null,
            },
        };
    }

    private void Finish()
    {
        if (Kind == InteractionKind.Select)
        {
            if (_refused || _preview == null)
            {
                _engine.SetInteractionState(null, null, null, _engine.PointerEvent);
            }
            else
            {
                _selected = true;
                _engine.SetInteractionState(null, null, _preview, _engine.PointerEvent);
                _engine.RaiseSelect(new SelectEventArgs(_preview.Start, _preview.End, _allDay, _engine.View) { Resource = _resource });
            }
            return;
        }

        var oldEvent = _event!;
        _engine.RaiseDragOrResizeStop(oldEvent, Resizing);
        _engine.SetInteractionState(null, null, _engine.Selection, _engine.PointerEvent);
        if (_refused || _preview == null) return;
        var updated = _engine.UpdateEvent(oldEvent with { Start = _preview.Start, End = _preview.End, ResourceIds = _preview.ResourceIds })
            ?? oldEvent;
        _engine.RaiseDropOrResize(ChangeArgs(updated, oldEvent, () => _engine.UpdateEvent(oldEvent), _newResource), Resizing);
    }

    private void Publish()
    {
        if (!_interacting) return;
        if (Kind == InteractionKind.Select)
        {
            _engine.SetInteractionState(null, null, _preview, _engine.PointerEvent);
        }
        else
        {
            _engine.SetInteractionState(_preview, _event!.Id, _engine.Selection, null);
        }
    }

    private void ClearSelectedOnStart()
    {
        if (_selected) _engine.Unselect();
    }

    internal void ClearSelected() => _selected = false;

    private void Reset()
    {
        Kind = InteractionKind.None;
        _interacting = _refused = false;
        _event = _preview = null;
        _extraDuration = null;
        _resource = _newResource = null;
    }
}
