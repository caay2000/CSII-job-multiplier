using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class ServiceWorkersTests
    {
        [Fact]
        public void NeutralFactorKeepsAuthoredValues()
        {
            ServiceWorkers scaled = new ServiceWorkers(12, 3).Scaled(FactorRules.Neutral);
            Assert.Equal(12, scaled.Max);
            Assert.Equal(3, scaled.MinimumLimit);
        }

        [Fact]
        public void ZeroStaysZeroAndMinimumIsOneOtherwise()
        {
            ServiceWorkers scaled = new ServiceWorkers(0, 0).Scaled(300);
            Assert.Equal(0, scaled.Max);
            Assert.Equal(0, scaled.MinimumLimit);
            ServiceWorkers small = new ServiceWorkers(2, 1).Scaled(25);
            Assert.Equal(1, small.Max);
            Assert.Equal(1, small.MinimumLimit);
        }

        [Fact]
        public void BothFieldsAreScaled()
        {
            ServiceWorkers scaled = new ServiceWorkers(40, 10).Scaled(200);
            Assert.Equal(80, scaled.Max);
            Assert.Equal(20, scaled.MinimumLimit);
        }
    }
}
