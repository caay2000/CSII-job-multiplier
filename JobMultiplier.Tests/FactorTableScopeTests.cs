using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class FactorTableScopeTests
    {
        [Fact]
        public void CompanyChangesDoNotCountAsServiceChanges()
        {
            var applied = new FactorTable();
            var pending = new FactorTable();
            pending.SetItemFactor("industry.Food", 150);
            Assert.True(pending.SameServicesAs(applied));
            Assert.False(pending.SameCompaniesAs(applied));
            Assert.False(pending.SameAs(applied));
        }

        [Fact]
        public void CopyServicesFromLeavesCompaniesAlone()
        {
            var target = new FactorTable();
            target.SetItemFactor("commerce.Food", 210);
            var source = new FactorTable();
            source.SetCategoryFactor(Category.Services, 120);
            source.SetItemFactor("services.Police", 180);
            source.SetItemFactor("industry.Food", 300);
            target.CopyServicesFrom(source);
            Assert.Equal(120, target.CategoryFactor(Category.Services));
            Assert.Equal(180, target.EffectiveFactor("services.Police"));
            Assert.False(target.HasItemFactor("industry.Food"));
            Assert.Equal(210, target.EffectiveFactor("commerce.Food"));
        }

        [Fact]
        public void ResetServicesKeepsCompanyFactors()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, 120);
            table.SetItemFactor("services.Police", 180);
            table.SetItemFactor("industry.Food", 300);
            table.ResetServices();
            Assert.Equal(FactorRules.Neutral, table.CategoryFactor(Category.Services));
            Assert.False(table.HasItemFactor("services.Police"));
            Assert.Equal(300, table.EffectiveFactor("industry.Food"));
        }
    }
}
