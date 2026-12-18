using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace CalendarUI.Samples.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Calendar.Events = DemoData.Events(DateTime.Today);
        Calendar.CalendarResources = DemoData.Resources();
        Calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new Dictionary<string, string> { ["listWeek"] = "List" });
        Calendar.DatesSet += (_, e) => DatesText.Text = $"datesSet: {e.StartStr} – {e.EndStr}";
        DemoInteraction.Configure(Calendar.Engine);
        DemoInteraction.Log(Calendar.Engine, text => DatesText.Text = text);

        // Command line switches preset the check boxes: --dayMaxEvents --weekNumbers --monday --ja --dark --view=<name>
        var args = Environment.GetCommandLineArgs();
        DayMaxEventsBox.IsChecked = Array.IndexOf(args, "--dayMaxEvents") >= 0;
        WeekNumbersBox.IsChecked = Array.IndexOf(args, "--weekNumbers") >= 0;
        MondayBox.IsChecked = Array.IndexOf(args, "--monday") >= 0;
        JapaneseBox.IsChecked = Array.IndexOf(args, "--ja") >= 0;
        DarkBox.IsChecked = Array.IndexOf(args, "--dark") >= 0;
        foreach (var arg in args)
        {
            if (arg.StartsWith("--view=", StringComparison.Ordinal)) Calendar.View = arg.Substring(7);
        }
        ApplyOptions();
        if (Array.IndexOf(args, "--select") >= 0) DemoInteraction.SelectDemo(Calendar.Engine);
        if (Array.IndexOf(args, "--popup") >= 0)
        {
            ContentRendered += (_, _) => Dispatcher.BeginInvoke(DispatcherPriority.Background,
                new Action(() => Calendar.OpenPopup(DateTime.Today.AddDays(7))));
        }
    }

    private void OnOptionChanged(object sender, RoutedEventArgs e) => ApplyOptions();

    private void ApplyOptions()
    {
        Calendar.DayMaxEvents = DayMaxEventsBox.IsChecked == true;
        Calendar.WeekNumbers = WeekNumbersBox.IsChecked == true;
        Calendar.FirstDay = MondayBox.IsChecked == true ? DayOfWeek.Monday : DayOfWeek.Sunday;
        Calendar.Culture = CultureInfo.GetCultureInfo(JapaneseBox.IsChecked == true ? "ja-JP" : "en-US");
        var dark = DarkBox.IsChecked == true;
        Calendar.CalendarTheme = dark ? CalendarTheme.Dark : CalendarTheme.Light;
        var background = (Color)ColorConverter.ConvertFromString(Calendar.CalendarTheme.Background);
        var text = (Color)ColorConverter.ConvertFromString(Calendar.CalendarTheme.Text);
        Background = new SolidColorBrush(background);
        Foreground = new SolidColorBrush(text);
        foreach (var box in new[] { DayMaxEventsBox, WeekNumbersBox, MondayBox, JapaneseBox, DarkBox }) box.Foreground = Foreground;
        DatesText.Foreground = Foreground;
    }
}
