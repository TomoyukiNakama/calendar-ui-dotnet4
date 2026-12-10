using System.Drawing;
using Xunit;

namespace CalendarUI.WinForms.Tests
{
    public class EventCalendarControlSmokeTests
    {
        [Fact]
        public void DrawToBitmapCompletes()
        {
            using (var control = new EventCalendarControl { Size = new Size(400, 300) })
            using (var bitmap = new Bitmap(400, 300))
            {
                control.DrawToBitmap(bitmap, new Rectangle(0, 0, 400, 300));

                // Top-left pixel is the border line.
                Assert.NotEqual(Color.White.ToArgb(), bitmap.GetPixel(0, 0).ToArgb());
            }
        }
    }
}
