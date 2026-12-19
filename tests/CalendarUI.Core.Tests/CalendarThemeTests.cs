using System;
using System.Linq;
using System.Reflection;
using Xunit;

namespace CalendarUI.Core.Tests;

public class CalendarThemeTests
{
    [Fact]
    public void WithMethodsReturnAChangedCopy()
    {
        var theme = CalendarTheme.Dark
            .WithEventBackground("#2E7D32")
            .WithBackgroundEventOpacity(0.8);

        Assert.Equal(CalendarTheme.Dark with { EventBackground = "#2E7D32", BackgroundEventOpacity = 0.8 }, theme);
        Assert.Equal("#51A2FF", CalendarTheme.Dark.EventBackground);   // the theme it was made from is unchanged
    }

    /// <summary>A property added later must get its With method too: C# 7.3 has no other way to set it.</summary>
    [Fact]
    public void EveryPropertyHasAWithMethod()
    {
        var properties = typeof(CalendarTheme)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .ToList();
        Assert.Equal(16, properties.Count);

        foreach (var property in properties)
        {
            var method = typeof(CalendarTheme).GetMethod("With" + property.Name, new[] { property.PropertyType });
            Assert.True(method is not null, $"With{property.Name} is missing");

            object value = property.PropertyType == typeof(string) ? "#123456" : 0.77;
            var changed = (CalendarTheme)method!.Invoke(CalendarTheme.Light, new[] { value })!;

            Assert.Equal(value, property.GetValue(changed));
            foreach (var other in properties.Where(p => p != property))
            {
                Assert.Equal(other.GetValue(CalendarTheme.Light), other.GetValue(changed));
            }
        }
    }

    [Fact]
    public void AColorCannotBeNull()
    {
        Assert.Throws<ArgumentNullException>(() => CalendarTheme.Light.WithText(null!));
    }
}
