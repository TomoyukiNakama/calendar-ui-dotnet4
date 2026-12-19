using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendarUI;

/// <summary>The resources of the resource views (docs/spec/11-resources.md).</summary>
public sealed partial class CalendarEngine
{
    private IReadOnlyList<ResourceInput>? _appliedResourcesInput;
    private IReadOnlyList<CalendarResource> _resources = Array.Empty<CalendarResource>();
    private readonly Dictionary<CalendarResource, bool> _expanded = new();
    private static readonly IReadOnlyList<CalendarResource> PlaceholderResources =
        CalendarResource.CreateResources(new[] { new ResourceInput() });

    /// <summary>Raised when a resource is expanded or collapsed in a resource timeline (reference resourceExpand… callbacks).</summary>
    public event EventHandler<ResourceExpandEventArgs>? ResourceExpandChanged;

    /// <summary>All resources (the resources option normalized), in tree order: each resource is followed by its children.</summary>
    public IReadOnlyList<CalendarResource> Resources
    {
        get
        {
            ApplyResourcesOption();
            return _resources;
        }
    }

    /// <summary>
    /// The resources the current resource view shows (resource-time-grid/derived.js viewResources): without collapsed
    /// children in resource timelines, only those with events with filterResourcesWithEvents, and a placeholder
    /// resource without id when none is left.
    /// </summary>
    public IReadOnlyList<CalendarResource> ViewResources { get; private set; } = Array.Empty<CalendarResource>();

    /// <summary>The resource with this id, null when there is none.</summary>
    public CalendarResource? GetResourceById(string id) => Resources.FirstOrDefault(r => r.Id == id);

    /// <summary>The first resource of an event (lib/resources.js findFirstResource), in the order of the resources.</summary>
    public CalendarResource? FirstResourceOf(CalendarEvent @event)
    {
        if (@event.ResourceIds.Count == 0) return null;
        return Resources.FirstOrDefault(r => @event.ResourceIds.Contains(r.Id));
    }

    /// <summary>The label of a resource: the resourceLabelContent text, else its title.</summary>
    public string ResourceLabelText(CalendarResource resource, DateTime? date = null)
    {
        if (resource is null) throw new ArgumentNullException(nameof(resource));
        return GetOption(CalendarOptionKeys.ResourceLabelContent)?.Invoke(new ResourceLabelInfo(resource, date, View)) ?? resource.Title;
    }

    /// <summary>Whether the children of a resource are shown in resource timelines.</summary>
    public bool IsResourceExpanded(CalendarResource resource)
    {
        if (resource is null) throw new ArgumentNullException(nameof(resource));
        return _expanded.TryGetValue(resource, out var expanded)
            ? expanded
            : resource.Expanded ?? GetOption(CalendarOptionKeys.ResourcesInitiallyExpanded);
    }

    /// <summary>Expand or collapse a resource with children (the expander of resource timelines, Expander.svelte).</summary>
    public void SetResourceExpanded(CalendarResource resource, bool expanded)
    {
        if (resource is null) throw new ArgumentNullException(nameof(resource));
        if (IsResourceExpanded(resource) == expanded) return;
        _expanded[resource] = expanded;
        ViewResources = ComputeViewResources();
        StateChanged?.Invoke(this, EventArgs.Empty);
        ResourceExpandChanged?.Invoke(this, new ResourceExpandEventArgs(resource, expanded, View));
    }

    /// <summary>Normalize the resources option when it was given a new list (storage/effects.js).</summary>
    private void ApplyResourcesOption()
    {
        var input = GetOption(CalendarOptionKeys.Resources);
        if (ReferenceEquals(input, _appliedResourcesInput)) return;
        _appliedResourcesInput = input;
        _resources = CalendarResource.CreateResources(input);
        _expanded.Clear();
    }

    private IReadOnlyList<CalendarResource> ComputeViewResources()
    {
        if (!ViewDefinition.HasResources) return Array.Empty<CalendarResource>();
        IEnumerable<CalendarResource> result = Resources;
        if (ViewDefinition.Family == ViewFamily.Timeline)
        {
            // resource-timeline/index.js: the children of collapsed resources are hidden
            result = result.Where(r => !IsHidden(r));
        }
        if (GetOption(CalendarOptionKeys.FilterResourcesWithEvents))
        {
            var range = ActiveRange;
            result = Resources.Where(r => FilteredEvents.Any(e =>
                e.Display != EventDisplay.Background && e.Intersects(range.Start, range.End, r.Id)));
        }
        var list = result.ToArray();
        return list.Length > 0 ? list : PlaceholderResources;
    }

    private bool IsHidden(CalendarResource resource)
    {
        for (var parent = resource.Parent; parent != null; parent = parent.Parent)
        {
            if (!IsResourceExpanded(parent)) return true;
        }
        return false;
    }
}

/// <summary>A resource was expanded or collapsed (reference resourceExpand).</summary>
public sealed class ResourceExpandEventArgs : EventArgs
{
    internal ResourceExpandEventArgs(CalendarResource resource, bool expanded, CalendarView view)
    {
        Resource = resource;
        Expanded = expanded;
        View = view;
    }

    /// <summary>The resource that was expanded or collapsed.</summary>
    public CalendarResource Resource { get; }

    /// <summary>Whether its children are now shown.</summary>
    public bool Expanded { get; }

    /// <summary>The view the resource was expanded or collapsed in.</summary>
    public CalendarView View { get; }
}
