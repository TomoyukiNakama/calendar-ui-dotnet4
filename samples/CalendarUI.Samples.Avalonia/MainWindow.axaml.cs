using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace CalendarUI.Samples.Avalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Calendar.HeaderToolbar = new HeaderToolbar("prev,next today", "title", "dayGridMonth,timeGridWeek,timeGridDay,listWeek");
        Calendar.Events = DemoData.Events(DateTime.Today);
        Calendar.Engine.SetOption(CalendarOptionKeys.NowIndicator, true);
        Calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new System.Collections.Generic.Dictionary<string, string> { ["listWeek"] = "List" });
        Calendar.DatesSet += (_, e) => DatesText.Text = $"datesSet: {e.StartStr} – {e.EndStr}";
        DemoInteraction.Configure(Calendar.Engine);
        DemoInteraction.Log(Calendar.Engine, text => DatesText.Text = text);

        // Command line switches preset the check boxes: --dayMaxEvents --weekNumbers --monday --ja --view=<name>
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
            Opened += (_, _) => global::Avalonia.Threading.Dispatcher.UIThread.Post(
                () => Calendar.OpenPopup(DateTime.Today.AddDays(7)), global::Avalonia.Threading.DispatcherPriority.Background);
        }
    }

    private void OnOptionChanged(object? sender, RoutedEventArgs e) => ApplyOptions();

    private void ApplyOptions()
    {
        if (Calendar is null) return;
        Calendar.DayMaxEvents = DayMaxEventsBox.IsChecked == true;
        Calendar.WeekNumbers = WeekNumbersBox.IsChecked == true;
        Calendar.FirstDay = MondayBox.IsChecked == true ? DayOfWeek.Monday : DayOfWeek.Sunday;
        Calendar.Culture = CultureInfo.GetCultureInfo(JapaneseBox.IsChecked == true ? "ja-JP" : "en-US");
        var dark = DarkBox.IsChecked == true;
        Calendar.CalendarTheme = dark ? CalendarTheme.Dark : CalendarTheme.Light;
        Background = global::Avalonia.Media.Brush.Parse(Calendar.CalendarTheme.Background);
        RequestedThemeVariant = dark ? global::Avalonia.Styling.ThemeVariant.Dark : global::Avalonia.Styling.ThemeVariant.Light;
    }
}
