using System;
using System.Collections.Generic;

namespace CalendarUI;

/// <summary>The interaction notifications and the temporary events shown while interacting (docs/spec/04).</summary>
public sealed partial class CalendarEngine
{
    private InteractionController? _interaction;

    /// <summary>The pointer interactions (drag, resize, select, clicks). The UI forwards its input here.</summary>
    public InteractionController Interaction => _interaction ??= new InteractionController(this);

    /// <summary>
    /// Raised when a day or a time slot is clicked (pointer released without a drag); the args carry the date, whether it is
    /// an all-day area and, in resource views, the resource (callback dateClick).
    /// </summary>
    public event EventHandler<DateClickEventArgs>? DateClick;
    /// <summary>Raised when an event is clicked without being dragged; the args carry the event (callback eventClick).</summary>
    public event EventHandler<CalendarEventEventArgs>? EventClick;
    /// <summary>Raised when the pointer enters an event; the args carry the event (callback eventMouseEnter).</summary>
    public event EventHandler<CalendarEventEventArgs>? EventPointerEnter;
    /// <summary>Raised when the pointer leaves an event; the args carry the event (callback eventMouseLeave).</summary>
    public event EventHandler<CalendarEventEventArgs>? EventPointerLeave;
    /// <summary>
    /// Raised when a drag of an event starts, once the pointer moved eventDragMinDistance; the args carry the event
    /// (callback eventDragStart).
    /// </summary>
    public event EventHandler<CalendarEventEventArgs>? EventDragStart;
    /// <summary>
    /// Raised when a drag ends or is cancelled, before the event is changed and before <see cref="EventDrop"/>; the args carry
    /// the event as it was (callback eventDragStop).
    /// </summary>
    public event EventHandler<CalendarEventEventArgs>? EventDragStop;
    /// <summary>
    /// Raised after a dragged event was moved to an allowed position and updated; the args carry the new and the old event,
    /// the delta, in resource views the old and new resource, and a revert action (callback eventDrop).
    /// </summary>
    public event EventHandler<EventChangeEventArgs>? EventDrop;
    /// <summary>
    /// Raised when a resize of an event starts, once the pointer moved eventDragMinDistance; the args carry the event
    /// (callback eventResizeStart).
    /// </summary>
    public event EventHandler<CalendarEventEventArgs>? EventResizeStart;
    /// <summary>
    /// Raised when a resize ends or is cancelled, before the event is changed and before <see cref="EventResize"/>; the args
    /// carry the event as it was (callback eventResizeStop).
    /// </summary>
    public event EventHandler<CalendarEventEventArgs>? EventResizeStop;
    /// <summary>
    /// Raised after an event was resized to an allowed size and updated; the args carry the new and the old event, the start
    /// or end delta and a revert action (callback eventResize).
    /// </summary>
    public event EventHandler<EventChangeEventArgs>? EventResize;
    /// <summary>
    /// Raised when the user finished selecting a range of days or times (option selectable); the args carry the range and, in
    /// resource views, the resource (callback select).
    /// </summary>
    public event EventHandler<SelectEventArgs>? Select;
    /// <summary>
    /// Raised when the selection is cleared, by <see cref="Unselect"/>, by a click elsewhere with unselectAuto, or when a new
    /// interaction starts (callback unselect).
    /// </summary>
    public event EventHandler? Unselected;

    /// <summary>The preview of a dragged or resized event (Display = Preview), null when nothing is dragged.</summary>
    public CalendarEvent? InteractionPreview { get; private set; }

    /// <summary>The id of the event being dragged or resized; it is drawn as a ghost at its old place.</summary>
    public string? GhostEventId { get; private set; }

    /// <summary>The current selection (Display = Preview, id "{select}"), also while it is being made.</summary>
    public CalendarEvent? Selection { get; private set; }

    /// <summary>The "pointer" event at the time under the pointer (option pointer), null when not shown.</summary>
    public CalendarEvent? PointerEvent { get; private set; }

    /// <summary>The temporary events the layouts add: the preview, the selection and the pointer event.</summary>
    public IReadOnlyList<CalendarEvent> InteractionEvents
    {
        get
        {
            var list = new List<CalendarEvent>(3);
            if (Selection != null) list.Add(Selection);
            if (PointerEvent != null) list.Add(PointerEvent);
            if (InteractionPreview != null) list.Add(InteractionPreview);
            return list;
        }
    }

    /// <summary>Clear the selection (reference unselect()).</summary>
    public void Unselect()
    {
        if (Selection == null) return;
        Interaction.ClearSelected();
        SetInteractionState(InteractionPreview, GhostEventId, null, PointerEvent);
        Unselected?.Invoke(this, EventArgs.Empty);
    }

    internal void SetInteractionState(CalendarEvent? preview, string? ghostId, CalendarEvent? selection, CalendarEvent? pointer)
    {
        if (Equals(preview, InteractionPreview) && ghostId == GhostEventId && Equals(selection, Selection) &&
            Equals(pointer, PointerEvent))
        {
            return;
        }
        InteractionPreview = preview;
        GhostEventId = ghostId;
        Selection = selection;
        PointerEvent = pointer;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }

    internal void RaiseDateClick(DateClickEventArgs e) => DateClick?.Invoke(this, e);
    internal void RaiseEventClick(CalendarEvent ev) => EventClick?.Invoke(this, new CalendarEventEventArgs(ev, View));
    internal void RaiseEventPointerEnter(CalendarEvent ev) => EventPointerEnter?.Invoke(this, new CalendarEventEventArgs(ev, View));
    internal void RaiseEventPointerLeave(CalendarEvent ev) => EventPointerLeave?.Invoke(this, new CalendarEventEventArgs(ev, View));
    internal void RaiseDragOrResizeStart(CalendarEvent ev, bool resizing) =>
        (resizing ? EventResizeStart : EventDragStart)?.Invoke(this, new CalendarEventEventArgs(ev, View));
    internal void RaiseDragOrResizeStop(CalendarEvent ev, bool resizing) =>
        (resizing ? EventResizeStop : EventDragStop)?.Invoke(this, new CalendarEventEventArgs(ev, View));
    internal void RaiseDropOrResize(EventChangeEventArgs e, bool resizing) => (resizing ? EventResize : EventDrop)?.Invoke(this, e);
    internal void RaiseSelect(SelectEventArgs e) => Select?.Invoke(this, e);

    /// <summary>Whether the engine owns an event with this id (the preview or the selection are not events).</summary>
    internal bool IsGhost(CalendarEvent ev) => GhostEventId != null && ev.Id == GhostEventId && ev.Display != EventDisplay.Preview;
}
