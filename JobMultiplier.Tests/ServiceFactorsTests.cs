using System.Collections.Generic;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class ServiceFactorsTests
    {
        [Fact]
        public void BuildingUsesItsOwnItemFactor()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, 120);
            table.SetItemFactor("services.Elementary", 200);
            Assert.Equal(200, ServiceFactors.ForBuilding("services.Elementary", table));
            Assert.Equal(120, ServiceFactors.ForBuilding("services.Police", table));
        }

        [Fact]
        public void ItemUpgradeUsesTheTargetItemFactor()
        {
            var table = new FactorTable();
            table.SetItemFactor("services.Police", 150);
            var target = UpgradeTarget.Of(new List<string> { "services.Police", "services.Police" });
            Assert.Equal(150, ServiceFactors.ForUpgrade(target, table));
        }

        [Fact]
        public void SharedAndUnresolvedUpgradesUseTheServicesCategory()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, 130);
            table.SetItemFactor("services.Police", 150);
            Assert.Equal(130, ServiceFactors.ForUpgrade(UpgradeTarget.Of(new List<string> { "services.Police", "services.Fire" }), table));
            Assert.Equal(130, ServiceFactors.ForUpgrade(UpgradeTarget.Of(new List<string>()), table));
        }
    }
}
