using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using Xunit;

namespace CalendarUI.Core.Tests;

/// <summary>Text forms and type converters used by UI designers and XAML (docs/spec/09-designer.md §1).</summary>
public class DesignConverterTests
{
    [Theory]
    [InlineData("title | | today prev,next", "title", "", "today prev,next")]
    [InlineData("  prev,next   today |title|  dayGridMonth,timeGridWeek ", "prev,next today", "title", "dayGridMonth,timeGridWeek")]
    [InlineData("title", "title", "", "")]
    [InlineData("", "", "", "")]
    public void HeaderToolbar_parses_its_text_form(string text, string start, string center, string end)
    {
        Assert.Equal(new HeaderToolbar(start, center, end), HeaderToolbar.Parse(text));
    }

    [Fact]
    public void HeaderToolbar_text_form_round_trips()
    {
        Assert.Equal("title | | today prev,next", HeaderToolbar.Default.ToText());
        Assert.Equal("| |", HeaderToolbar.None.ToText());
        var toolbar = new HeaderToolbar("prev,next", "title", "dayGridMonth,listWeek");
        Assert.Equal(toolbar, HeaderToolbar.Parse(toolbar.ToText()));
        Assert.Throws<FormatException>(() => HeaderToolbar.Parse("a | b | c | d"));
    }

    [Fact]
    public void HeaderToolbar_converter_reads_strings_and_writes_a_constructor_call()
    {
        var converter = TypeDescriptor.GetConverter(typeof(HeaderToolbar));
        Assert.IsType<HeaderToolbarConverter>(converter);
        Assert.Equal(new HeaderToolbar("title", "", "prev,next"), converter.ConvertFromInvariantString("title | | prev,next"));

        var descriptor = (InstanceDescriptor)converter.ConvertTo(HeaderToolbar.Default, typeof(InstanceDescriptor))!;
        Assert.True(descriptor.IsComplete);
        Assert.Equal(HeaderToolbar.Default, descriptor.Invoke());
    }

    [Fact]
    public void CalendarTheme_converter_knows_Light_and_Dark()
    {
        var converter = TypeDescriptor.GetConverter(typeof(CalendarTheme));
        Assert.IsType<CalendarThemeConverter>(converter);
        Assert.Same(CalendarTheme.Dark, converter.ConvertFromInvariantString("dark"));
        Assert.Same(CalendarTheme.Light, converter.ConvertFromInvariantString("Light"));
        Assert.Throws<FormatException>(() => converter.ConvertFromInvariantString("Blue"));
        Assert.Equal("Dark", converter.ConvertToInvariantString(CalendarTheme.Dark with { }));   // equal values count as Dark

        var descriptor = (InstanceDescriptor)converter.ConvertTo(CalendarTheme.Dark, typeof(InstanceDescriptor))!;
        Assert.Same(CalendarTheme.Dark, descriptor.Invoke());
        Assert.Throws<NotSupportedException>(() =>
            converter.ConvertTo(CalendarTheme.Light with { Text = "#000000" }, typeof(InstanceDescriptor)));
    }

    [Fact]
    public void ViewNameConverter_lists_the_built_in_views_and_accepts_others()
    {
        var converter = new ViewNameConverter();
        Assert.Equal(BuiltInViews.Names.ToArray(), converter.GetStandardValues()!.Cast<string>());
        Assert.False(converter.GetStandardValuesExclusive());
    }
}
