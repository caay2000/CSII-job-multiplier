using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class WorkplacePreviewScaledTests
    {
        [Fact]
        public void ScaledMaxReplacesTheGameMaxForServices()
        {
            var counts = new WorkplaceCounts { Buildings = 1, GameMax = 40, Current = 40, ScaledMax = 55 };
            var reading = new WorkplaceReading("services.Elementary", WorkplaceKind.Service, counts);
            Assert.Equal(55, WorkplacePreview.Of(reading, 150).Multiplied);
        }

        [Fact]
        public void ServiceWithoutScaledMaxUsesGameMax()
        {
            var counts = new WorkplaceCounts { Buildings = 1, GameMax = 40, Current = 40 };
            var reading = new WorkplaceReading("services.Police", WorkplaceKind.Service, counts);
            Assert.Equal(WorkerTargets.ServiceTarget(40, 150), WorkplacePreview.Of(reading, 150).Multiplied);
        }

        [Fact]
        public void SchoolAtNeutralShowsScaledMaxWhenAnUpgradeIsScaled()
        {
            var counts = new WorkplaceCounts { Buildings = 1, GameMax = 40, Current = 40, ScaledMax = 46 };
            var reading = new WorkplaceReading("services.Elementary", WorkplaceKind.Service, counts);
            Assert.Equal(46, WorkplacePreview.Of(reading, FactorRules.Neutral).Multiplied);
        }

        [Fact]
        public void ScaledMaxIsUsedWhenFactorIsNotNeutralEvenIfEqualToGameMax()
        {
            var counts = new WorkplaceCounts { Buildings = 1, GameMax = 40, Current = 40, ScaledMax = 40 };
            var reading = new WorkplaceReading("services.Elementary", WorkplaceKind.Service, counts);
            Assert.Equal(40, WorkplacePreview.Of(reading, 150).Multiplied);
        }
    }
}
