using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class WorkerTargetsTests
    {
        [Fact]
        public void NeutralFactorKeepsTheBase()
        {
            Assert.Equal(30, WorkerTargets.CompanyTarget(30, 100));
            Assert.Equal(12, WorkerTargets.ServiceTarget(12, 100));
        }

        [Fact]
        public void FactorAboveNeutralRoundsUp()
        {
            Assert.Equal(32, WorkerTargets.CompanyTarget(30, 105));
            Assert.Equal(8, WorkerTargets.Scale(7, 105));
        }

        [Fact]
        public void FactorBelowNeutralRoundsToNearest()
        {
            Assert.Equal(27, WorkerTargets.CompanyTarget(30, 90));
            Assert.Equal(7, WorkerTargets.Scale(7, 95));
            Assert.Equal(6, WorkerTargets.Scale(7, 90));
            Assert.Equal(9, WorkerTargets.Scale(9, 95));
        }

        [Fact]
        public void TargetIsAtLeastOneWhenBaseIsPositive()
        {
            Assert.Equal(1, WorkerTargets.Scale(1, 25));
            Assert.Equal(1, WorkerTargets.Scale(2, 25));
        }

        [Fact]
        public void ZeroBaseStaysZero()
        {
            Assert.Equal(0, WorkerTargets.ServiceTarget(0, 500));
            Assert.Equal(0, WorkerTargets.CompanyTarget(0, 300));
        }

        [Fact]
        public void LargeFactorsScaleExactly()
        {
            Assert.Equal(50, WorkerTargets.Scale(10, 500));
            Assert.Equal(1500, WorkerTargets.ServiceTarget(300, 500));
        }
    }
}
