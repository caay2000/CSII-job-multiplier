using System.Collections.Generic;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class FactorSnapshotTests
    {
        [Fact]
        public void NeutralSnapshotGivesNeutralTable()
        {
            FactorTable table = FactorSnapshot.Neutral().ToTable();
            Assert.Equal(FactorRules.Neutral, table.CategoryFactor(Category.Services));
            Assert.Equal(FactorRules.Neutral, table.EffectiveFactor("services.Police"));
        }

        [Fact]
        public void OnlyServicesAreSnapshotted()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, 140);
            table.SetItemFactor("services.Police", 175);
            table.SetItemFactor("industry.Food", 300);
            table.SetCategoryFactor(Category.Industry, 200);
            FactorSnapshot snapshot = FactorSnapshot.Of(table);
            Assert.Equal(140, snapshot.ServicesCategory);
            Assert.Equal("services.Police", Assert.Single(snapshot.Items).Key);
        }

        [Fact]
        public void RoundTripKeepsServiceFactors()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, 60);
            table.SetItemFactor("services.Fire", 250);
            FactorTable back = FactorSnapshot.Of(table).ToTable();
            Assert.Equal(60, back.CategoryFactor(Category.Services));
            Assert.Equal(250, back.EffectiveFactor("services.Fire"));
            Assert.True(back.SameServicesAs(table));
        }

        [Fact]
        public void UnknownKeysCompanyKeysAndOutOfRangeValuesAreCleaned()
        {
            var items = new List<ItemFactor>
            {
                new ItemFactor("services.Unknown", 150),
                new ItemFactor("industry.Food", 150),
                new ItemFactor("services.Police", 1000)
            };
            FactorTable table = new FactorSnapshot(7, items).ToTable();
            Assert.Equal(FactorRules.Minimum, table.CategoryFactor(Category.Services));
            Assert.Equal(FactorRules.Maximum, table.EffectiveFactor("services.Police"));
            Assert.Equal(FactorRules.Neutral, table.EffectiveFactor("industry.Food"));
            Assert.False(table.HasItemFactor("industry.Food"));
        }
    }
}
