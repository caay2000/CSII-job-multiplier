using System.Collections.Generic;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class UpgradeTargetTests
    {
        [Fact]
        public void SingleItemIsAnItemTarget()
        {
            var target = UpgradeTarget.Of(new List<string> { "services.Fire", "services.Fire" });
            Assert.Equal(UpgradeTargetKind.Item, target.Kind);
            Assert.Equal("services.Fire", target.Key);
        }

        [Fact]
        public void MixedItemsAreShared()
        {
            Assert.Equal(UpgradeTargetKind.Shared, UpgradeTarget.Of(new List<string> { "services.Fire", "services.Police" }).Kind);
        }

        [Fact]
        public void UnresolvedBuildingIsNoData()
        {
            Assert.Equal(UpgradeTargetKind.NoData, UpgradeTarget.Of(new List<string> { "services.Fire", null }).Kind);
        }

        [Fact]
        public void NoBuildingsIsNoData()
        {
            Assert.Equal(UpgradeTargetKind.NoData, UpgradeTarget.Of(new List<string>()).Kind);
        }
    }
}
