using System;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;

namespace CalendarUI.Avalonia.Tests
{
    public class TestApp : Application
    {
        public override void Initialize()
        {
            Styles.Add(new FluentTheme());
            Styles.Add(new StyleInclude(new Uri("avares://CalendarUI.Avalonia.Tests/"))
            {
                Source = new Uri("avares://CalendarUI.Avalonia/Themes/Generic.axaml")
            });
        }

        // Used by HeadlessUnitTestSession.StartNew via reflection.
        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<TestApp>()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions());
    }
}
