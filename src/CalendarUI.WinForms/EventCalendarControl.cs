using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CalendarUI.WinForms
{
    /// <summary>
    /// Owner-drawn calendar control for WinForms. P0 placeholder: draws only a frame and a caption.
    /// </summary>
    [ToolboxItem(true)]
    [DesignerCategory("Code")]
    public class EventCalendarControl : Control
    {
        private static readonly Color BorderColor = ColorTranslator.FromHtml("#D4D4D4");

        public EventCalendarControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.UserPaint |
                ControlStyles.Selectable,
                true);
            BackColor = Color.White;
        }

        protected override Size DefaultSize => new Size(640, 480);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var bounds = ClientRectangle;
            using (var pen = new Pen(BorderColor))
            {
                e.Graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }
            TextRenderer.DrawText(
                e.Graphics, "EventCalendar (WinForms)", Font, bounds, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
