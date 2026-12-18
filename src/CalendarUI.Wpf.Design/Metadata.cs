using System;
using System.ComponentModel;
using CalendarUI.Wpf.Design;
using CalendarUI.Wpf.Views;
using Microsoft.Windows.Design;
using Microsoft.Windows.Design.Features;
using Microsoft.Windows.Design.Metadata;

[assembly: ProvideMetadata(typeof(Metadata))]

namespace CalendarUI.Wpf.Design;

/// <summary>
/// Design-time metadata of CalendarUI.Wpf, read by the Visual Studio WPF designer from CalendarUI.Wpf.Design.dll
/// (docs/spec/10-wpf.md §4): the context menu of EventCalendar, and the inner parts kept out of the toolbox.
/// </summary>
public sealed class Metadata : IProvideAttributeTable
{
    /// <summary>Types the calendar creates itself: not offered in the toolbox.</summary>
    internal static readonly Type[] InnerTypes =
    {
        typeof(CalendarToolbar), typeof(ToolbarButton), typeof(CompositeElement),
        typeof(DayGridView), typeof(TimeGridView), typeof(ListView),
    };

    public AttributeTable AttributeTable
    {
        get
        {
            var builder = new AttributeTableBuilder();
            builder.AddCustomAttributes(typeof(EventCalendar),
                new FeatureAttribute(typeof(EventCalendarContextMenu)),
                new ToolboxBrowsableAttribute(true),
                new DescriptionAttribute("An event calendar: month, week, day and list views (CalendarUI)."));
            foreach (var type in InnerTypes)
            {
                builder.AddCustomAttributes(type, ToolboxBrowsableAttribute.No);
            }
            return builder.CreateTable();
        }
    }
}
