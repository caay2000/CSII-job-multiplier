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
        public void EveryCategoryAndItemIsSnapshotted()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, 140);
            table.SetItemFactor("services.Police", 175);
            table.SetItemFactor("industry.Food", 300);
            table.SetCategoryFactor(Category.Industry, 200);
            FactorSnapshot snapshot = FactorSnapshot.Of(table);
            Assert.Equal(140, snapshot.CategoryFactor(Category.Services));
            Assert.Equal(200, snapshot.CategoryFactor(Category.Industry));
            Assert.Equal(2, snapshot.Items.Count);
        }

        [Fact]
        public void RoundTripKeepsServiceAndCompanyFactors()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, 60);
            table.SetItemFactor("services.Fire", 250);
            table.SetItemFactor("industry.Food", 180);
            table.SetCategoryFactor(Category.Office, 40);
            FactorTable back = FactorSnapshot.Of(table).ToTable();
            Assert.Equal(60, back.CategoryFactor(Category.Services));
            Assert.Equal(250, back.EffectiveFactor("services.Fire"));
            Assert.Equal(180, back.EffectiveFactor("industry.Food"));
            Assert.Equal(40, back.CategoryFactor(Category.Office));
            Assert.True(back.SameAs(table));
        }

        [Fact]
        public void ServicesOnlyKeepsServiceItemsAndNeutralCompanies()
        {
            var items = new List<ItemFactor>
            {
                new ItemFactor("services.Police", 150),
                new ItemFactor("industry.Food", 150)
            };
            FactorTable table = FactorSnapshot.ServicesOnly(120, items).ToTable();
            Assert.Equal(120, table.CategoryFactor(Category.Services));
            Assert.Equal(150, table.EffectiveFactor("services.Police"));
            Assert.Equal(FactorRules.Neutral, table.EffectiveFactor("industry.Food"));
            Assert.False(table.HasItemFactor("industry.Food"));
        }

        [Fact]
        public void UnknownKeysAndOutOfRangeValuesAreCleaned()
        {
            var items = new List<ItemFactor>
            {
                new ItemFactor("services.Unknown", 150),
                new ItemFactor("services.Police", 1000)
            };
            var categories = new Dictionary<Category, int> { { Category.Services, 7 } };
            FactorTable table = new FactorSnapshot(categories, items).ToTable();
            Assert.Equal(FactorRules.Minimum, table.CategoryFactor(Category.Services));
            Assert.Equal(FactorRules.Maximum, table.EffectiveFactor("services.Police"));
            Assert.Single(table.ItemOverrides);
        }

        [Fact]
        public void CopyFromReplacesEverything()
        {
            var source = new FactorTable();
            source.SetItemFactor("industry.Food", 150);
            var target = new FactorTable();
            target.SetItemFactor("services.Police", 200);
            target.CopyFrom(source);
            Assert.Equal(150, target.EffectiveFactor("industry.Food"));
            Assert.False(target.HasItemFactor("services.Police"));
        }
    }
}
