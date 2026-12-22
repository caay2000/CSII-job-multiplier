using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class AuthoredServicesTests
    {
        [Fact]
        public void FirstCaptureWinsAndLaterValuesAreIgnored()
        {
            var store = new AuthoredServices();
            Assert.Equal(20, store.Capture("School", new ServiceWorkers(20, 2)).Max);
            Assert.Equal(20, store.Capture("School", new ServiceWorkers(60, 6)).Max);
        }

        [Fact]
        public void NamesAreTrackedSeparately()
        {
            var store = new AuthoredServices();
            store.Capture("School", new ServiceWorkers(20, 2));
            Assert.Equal(7, store.Capture("Police", new ServiceWorkers(7, 0)).Max);
        }
    }
}
