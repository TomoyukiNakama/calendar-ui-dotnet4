using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CalendarUI.Wpf.Design;
using Microsoft.Windows.Design;
using Microsoft.Windows.Design.Features;
using Microsoft.Windows.Design.Interaction;
using Xunit;

namespace CalendarUI.Wpf.Tests
{
    /// <summary>The design-time assembly for the Visual Studio WPF designer (docs/spec/10-wpf.md §4).</summary>
    public class DesignerTests
    {
        /// <summary>A calendar in "XAML": the written properties, and the live control.</summary>
        private sealed class FakeTarget : IDesignTarget
        {
            public FakeTarget(EventCalendar live) => Live = live;

            public Dictionary<string, object?> Written { get; } = new();

            public EventCalendar? Live { get; }

            public object? GetValue(string property) =>
                Written.TryGetValue(property, out var v) ? v : typeof(EventCalendar).GetProperty(property)!.GetValue(Live);

            public void SetValue(string property, object? value)
            {
                Written[property] = value;
                typeof(EventCalendar).GetProperty(property)!.SetValue(Live, value);   // the designer updates the surface
            }
        }

        private sealed class FixedClock : ICalendarClock
        {
            public DateTime Now => new DateTime(2026, 12, 10, 9, 30, 0);
        }

        [Fact]
        public void Metadata_adds_the_context_menu_and_keeps_inner_parts_out_of_the_toolbox() => Wpf.Run(() =>
        {
            var table = new Metadata().AttributeTable;
            var calendar = table.GetCustomAttributes(typeof(EventCalendar)).Cast<Attribute>().ToArray();
            Assert.Contains(calendar, a => a is FeatureAttribute f && f.FeatureProviderType == typeof(EventCalendarContextMenu));
            Assert.Contains(calendar, a => a is ToolboxBrowsableAttribute { Browsable: true });

            foreach (var type in new[] { typeof(CalendarToolbar), typeof(ToolbarButton), typeof(Views.DayGridView), typeof(Views.TimeGridView), typeof(Views.ListView) })
            {
                Assert.Contains(table.GetCustomAttributes(type).Cast<Attribute>(), a => a is ToolboxBrowsableAttribute { Browsable: false });
            }

            // The toolbox icon, found by the name of the control type
            Assert.Contains("CalendarUI.Wpf.EventCalendar.Icon.png", typeof(Metadata).Assembly.GetManifestResourceNames());
        });

        [Fact]
        public void Context_menu_has_views_themes_and_preview_navigation() => Wpf.Run(() =>
        {
            var menu = new EventCalendarContextMenu();
            var calendar = Assert.IsType<MenuGroup>(Assert.Single(menu.Items));
            Assert.Equal("Calendar", calendar.DisplayName);
            var groups = calendar.Items.Cast<MenuGroup>().ToDictionary(g => g.DisplayName, g => g.Items.Cast<MenuAction>().Select(a => a.DisplayName).ToArray());
            Assert.Equal(new[] { "View", "Theme", "Preview (not saved)" }, groups.Keys);
            Assert.Equal(new[] { "dayGridMonth", "timeGridWeek", "timeGridDay", "listWeek" }, groups["View"].Take(4));
            Assert.Equal(BuiltInViews.Names.Count(), groups["View"].Length);
            Assert.Equal(new[] { "Light", "Dark" }, groups["Theme"]);
            Assert.Equal(new[] { "Previous", "Next", "Today" }, groups["Preview (not saved)"]);
        });

        [Fact]
        public void Actions_write_view_and_theme_and_only_preview_navigation() => Wpf.Run(() =>
        {
            var live = new EventCalendar(new CalendarEngine(clock: new FixedClock()));
            var target = new FakeTarget(live);
            DesignAction Action(string group, string text) => DesignActions.All.Single(a => a.Group == group && a.Text == text);

            Assert.True(Action(DesignActions.ViewGroup, "dayGridMonth").IsChecked!(target));
            Action(DesignActions.ViewGroup, "listWeek").Execute(target);
            Assert.Equal("listWeek", target.Written["View"]);
            Assert.True(Action(DesignActions.ViewGroup, "listWeek").IsChecked!(target));
            Assert.False(Action(DesignActions.ViewGroup, "dayGridMonth").IsChecked!(target));

            Action(DesignActions.ThemeGroup, "Dark").Execute(target);
            Assert.Same(CalendarTheme.Dark, target.Written["CalendarTheme"]);
            Assert.True(Action(DesignActions.ThemeGroup, "Dark").IsChecked!(target));
            // The designer writes the theme with its type converter: CalendarTheme="Dark"
            Assert.Equal("Dark", TypeDescriptor.GetConverter(typeof(CalendarTheme)).ConvertToInvariantString(target.Written["CalendarTheme"]));

            target.Written.Clear();
            var start = live.Engine.CurrentRange.Start;
            Action(DesignActions.PreviewGroup, "Next").Execute(target);
            Assert.True(live.Engine.CurrentRange.Start > start);
            Action(DesignActions.PreviewGroup, "Today").Execute(target);
            Assert.Equal(start, live.Engine.CurrentRange.Start);
            Assert.Empty(target.Written);    // navigation is not written to the XAML
        });

        [Fact]
        public void Properties_have_categories_and_descriptions_for_the_property_window()
        {
            var properties = TypeDescriptor.GetProperties(typeof(EventCalendar)).Cast<PropertyDescriptor>()
                .Where(p => p.Category.StartsWith("Calendar", StringComparison.Ordinal)).ToArray();
            Assert.True(properties.Length >= 27);
            Assert.All(properties, p => Assert.False(string.IsNullOrEmpty(p.Description), p.Name + " has no description"));
            Assert.Equal("Calendar Time Grid", properties.Single(p => p.Name == "SlotMinTime").Category);
            Assert.Equal("Calendar Appearance", properties.Single(p => p.Name == "CalendarTheme").Category);
            Assert.False(TypeDescriptor.GetProperties(typeof(EventCalendar))["Engine"]!.IsBrowsable);
        }
    }
}
