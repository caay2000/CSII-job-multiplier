using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class AuthoredServicesTests
    {
        [Fact]
        public void UnwrittenValueIsAdoptedAsAuthored()
        {
            var store = new AuthoredServices<string>();
            Assert.Equal(20, store.Resolve("School", new ServiceWorkers(20, 2)).Max);
            Assert.Equal(60, store.Resolve("School", new ServiceWorkers(60, 6)).Max);
        }

        [Fact]
        public void WrittenValueKeepsTheAuthoredValue()
        {
            var store = new AuthoredServices<string>();
            store.Resolve("School", new ServiceWorkers(20, 2));
            store.Record("School", new ServiceWorkers(30, 3), true);
            Assert.Equal(20, store.Resolve("School", new ServiceWorkers(30, 3)).Max);
        }

        [Fact]
        public void ValueChangedByAnotherModIsAdoptedAsNewAuthored()
        {
            var store = new AuthoredServices<string>();
            store.Resolve("School", new ServiceWorkers(20, 2));
            store.Record("School", new ServiceWorkers(30, 3), true);
            Assert.Equal(45, store.Resolve("School", new ServiceWorkers(45, 4)).Max);
            Assert.Equal(45, store.Resolve("School", new ServiceWorkers(45, 4)).Max);
        }

        [Fact]
        public void WasScaledTracksTheLastRecord()
        {
            var store = new AuthoredServices<string>();
            Assert.False(store.WasScaled("Police"));
            store.Record("Police", new ServiceWorkers(7, 0), true);
            Assert.True(store.WasScaled("Police"));
            store.Record("Police", new ServiceWorkers(7, 0), false);
            Assert.False(store.WasScaled("Police"));
        }

        [Fact]
        public void NamesAreTrackedSeparately()
        {
            var store = new AuthoredServices<string>();
            store.Resolve("School", new ServiceWorkers(20, 2));
            Assert.Equal(7, store.Resolve("Police", new ServiceWorkers(7, 0)).Max);
        }
    }
}
