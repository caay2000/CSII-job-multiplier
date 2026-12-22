using System.Collections.Generic;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class ServiceCapacityTests
    {
        static readonly IReadOnlyList<ServiceWorkers> None = new List<ServiceWorkers>();

        [Fact]
        public void SumsOwnerAndUpgradesWithoutSeats()
        {
            var upgrades = new List<ServiceWorkers> { new ServiceWorkers(10, 0), new ServiceWorkers(5, 2) };
            Assert.Equal(35, ServiceCapacity.Of(new ServiceWorkers(20, 3), upgrades, true, null));
        }

        [Fact]
        public void WithoutUpgradeBufferReturnsOwnerOnly()
        {
            Assert.Equal(20, ServiceCapacity.Of(new ServiceWorkers(20, 3), None, false, new SchoolSeats(50, 100)));
        }

        [Fact]
        public void SchoolScalesWithEnrolmentAndKeepsMinimum()
        {
            Assert.Equal(50, ServiceCapacity.Of(new ServiceWorkers(100, 10), None, true, new SchoolSeats(50, 100)));
            Assert.Equal(10, ServiceCapacity.Of(new ServiceWorkers(100, 10), None, true, new SchoolSeats(0, 100)));
        }

        [Fact]
        public void SchoolMinimumIsTheMaxWhenMinimumIsZero()
        {
            Assert.Equal(40, ServiceCapacity.Of(new ServiceWorkers(40, 0), None, true, new SchoolSeats(0, 100)));
        }

        [Fact]
        public void SchoolWithZeroCapacityDoesNotDivideByZero()
        {
            Assert.Equal(10, ServiceCapacity.Of(new ServiceWorkers(100, 10), None, true, new SchoolSeats(0, 0)));
            Assert.Equal(100, ServiceCapacity.Of(new ServiceWorkers(100, 10), None, true, new SchoolSeats(5, 0)));
        }

        [Fact]
        public void ScaledPrefabsGiveTheSameCapacityAsScaledSums()
        {
            var owner = new ServiceWorkers(30, 0);
            var upgrade = new ServiceWorkers(7, 0);
            int preview = ServiceCapacity.Of(owner.Scaled(150), new List<ServiceWorkers> { upgrade.Scaled(100) }, true, null);
            Assert.Equal(WorkerTargets.ServiceTarget(30, 150) + 7, preview);
        }
    }
}
