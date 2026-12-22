using System.Collections.Generic;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class UpgradeAssignmentTests
    {
        [Fact]
        public void SingleItemAssignsTheUpgrade()
        {
            Assert.Equal("services.Fire", UpgradeAssignment.ItemOf(new List<string> { "services.Fire", "services.Fire" }));
        }

        [Fact]
        public void MixedItemsAreShared()
        {
            Assert.Null(UpgradeAssignment.ItemOf(new List<string> { "services.Fire", "services.Police" }));
        }

        [Fact]
        public void UnclassifiedBuildingMakesItShared()
        {
            Assert.Null(UpgradeAssignment.ItemOf(new List<string> { "services.Fire", null }));
        }

        [Fact]
        public void NoBuildingsMeansNoItem()
        {
            Assert.Null(UpgradeAssignment.ItemOf(new List<string>()));
        }
    }
}
