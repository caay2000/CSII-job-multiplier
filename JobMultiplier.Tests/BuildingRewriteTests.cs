using System.Collections.Generic;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class BuildingRewriteTests
    {
        [Fact]
        public void UntouchedOwnerAndUpgradesAreNotRewritten()
        {
            Assert.False(ServiceFactors.BuildingNeedsWrite(false, new List<bool> { false, false }));
            Assert.False(ServiceFactors.BuildingNeedsWrite(false, new List<bool>()));
        }

        [Fact]
        public void TouchedOwnerIsRewritten()
        {
            Assert.True(ServiceFactors.BuildingNeedsWrite(true, new List<bool>()));
        }

        [Fact]
        public void TouchedUpgradeIsRewrittenEvenWhenOwnerIsNot()
        {
            Assert.True(ServiceFactors.BuildingNeedsWrite(false, new List<bool> { false, true }));
        }

        [Fact]
        public void RestoringVanillaTouchesBuildingsThatWereScaled()
        {
            bool wasScaledBefore = true;
            bool needs = ServiceFactors.NeedsWrite(FactorRules.Neutral, wasScaledBefore);
            Assert.True(ServiceFactors.BuildingNeedsWrite(needs, new List<bool>()));
        }
    }
}
