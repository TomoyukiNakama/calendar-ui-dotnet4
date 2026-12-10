using System.Linq;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Xunit;

namespace CalendarUI.Avalonia.Tests
{
    public class EventCalendarSmokeTests
    {
        [Fact]
        public void TemplateIsAppliedInWindow() => Headless.Run(() =>
        {
            var calendar = new EventCalendar();
            var window = new Window { Width = 800, Height = 600, Content = calendar };
            window.Show();

            var placeholder = calendar.GetVisualDescendants()
                .OfType<TextBlock>()
                .FirstOrDefault(t => t.Name == "PART_Placeholder");

            Assert.NotNull(placeholder);
            Assert.True(calendar.Bounds.Width > 0);
            window.Close();
        });
    }
}
