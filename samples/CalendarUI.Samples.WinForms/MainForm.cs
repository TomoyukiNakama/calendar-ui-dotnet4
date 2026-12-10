using System.Drawing;
using System.Windows.Forms;
using CalendarUI.WinForms;

namespace CalendarUI.Samples.WinForms
{
    internal sealed class MainForm : Form
    {
        public MainForm()
        {
            Text = "CalendarUI Sample (WinForms)";
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 720);
            Padding = new Padding(12);
            Controls.Add(new EventCalendarControl { Dock = DockStyle.Fill });
        }
    }
}
