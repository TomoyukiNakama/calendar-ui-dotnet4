using Xunit;

namespace CalendarUI.Core.Tests
{
    public class SmokeTests
    {
        [Fact]
        public void ReferenceVersionIsDefined()
        {
            Assert.Equal("5.23.0", CalendarUIInfo.ReferenceVersion);
        }
    }
}
