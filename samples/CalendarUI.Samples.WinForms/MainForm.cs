using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CalendarUI.WinForms;

namespace CalendarUI.Samples.WinForms
{
    internal sealed class MainForm : Form
    {
        private readonly EventCalendarControl _calendar;
        private readonly CheckBox _dayMaxEvents = new() { Text = "dayMaxEvents", AutoSize = true };
        private readonly CheckBox _weekNumbers = new() { Text = "weekNumbers", AutoSize = true };
        private readonly CheckBox _monday = new() { Text = "firstDay = Monday", AutoSize = true };
        private readonly CheckBox _japanese = new() { Text = "ja-JP", AutoSize = true };
        private readonly CheckBox _dark = new() { Text = "dark", AutoSize = true };
        private readonly Label _datesText = new() { AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(3, 6, 3, 3) };

        public MainForm()
        {
            Text = "CalendarUI Sample (WinForms)";
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 9.75f);
            ClientSize = new Size(1080, 740);
            Padding = new Padding(16);
            BackColor = Color.White;

            _calendar = new EventCalendarControl { Dock = DockStyle.Fill };
            _calendar.HeaderToolbar = new HeaderToolbar("prev,next today title", "", "dayGridMonth,timeGridWeek,timeGridDay,listWeek timelineWeek resourceTimeGridDay,resourceTimelineWeek");
            _calendar.CalendarEvents = DemoData.Events(DateTime.Today);
            _calendar.CalendarResources = DemoData.Resources();
            _calendar.NowIndicator = true;
            _calendar.Engine.SetOption(CalendarOptionKeys.ButtonText, new System.Collections.Generic.Dictionary<string, string> { ["listWeek"] = "List" });
            _calendar.DatesSet += (_, e) => _datesText.Text = $"datesSet: {e.StartStr} – {e.EndStr}";
            DemoInteraction.Configure(_calendar.Engine);
            DemoInteraction.Log(_calendar.Engine, text => _datesText.Text = text);

            var options = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(0, 12, 0, 0) };
            options.Controls.AddRange(new Control[] { _dayMaxEvents, _weekNumbers, _monday, _japanese, _dark, _datesText });
            Controls.Add(_calendar);
            Controls.Add(options);

            // Same switches as the Avalonia sample: --dayMaxEvents --weekNumbers --monday --ja --view=<name>
            var args = Environment.GetCommandLineArgs();
            _dayMaxEvents.Checked = Array.IndexOf(args, "--dayMaxEvents") >= 0;
            _weekNumbers.Checked = Array.IndexOf(args, "--weekNumbers") >= 0;
            _monday.Checked = Array.IndexOf(args, "--monday") >= 0;
            _japanese.Checked = Array.IndexOf(args, "--ja") >= 0;
            _dark.Checked = Array.IndexOf(args, "--dark") >= 0;
            foreach (var arg in args)
            {
                if (arg.StartsWith("--view=", StringComparison.Ordinal)) _calendar.View = arg.Substring(7);
            }
            foreach (var box in new[] { _dayMaxEvents, _weekNumbers, _monday, _japanese, _dark })
            {
                box.CheckedChanged += (_, _) => ApplyOptions();
            }
            ApplyOptions();
            if (Array.IndexOf(args, "--select") >= 0) DemoInteraction.SelectDemo(_calendar.Engine);
            if (Array.IndexOf(args, "--popup") >= 0) Shown += (_, _) => _calendar.OpenPopup(DateTime.Today.AddDays(7));
        }

        private void ApplyOptions()
        {
            _calendar.DayMaxEvents = _dayMaxEvents.Checked;
            _calendar.WeekNumbers = _weekNumbers.Checked;
            _calendar.FirstDay = _monday.Checked ? DayOfWeek.Monday : DayOfWeek.Sunday;
            _calendar.Culture = CultureInfo.GetCultureInfo(_japanese.Checked ? "ja-JP" : "en-US");
            var theme = _dark.Checked ? CalendarTheme.Dark : CalendarTheme.Light;
            _calendar.CalendarTheme = theme;
            BackColor = ColorTranslator.FromHtml(theme.Background);
            ForeColor = ColorTranslator.FromHtml(theme.Text);
        }
    }
}
