using System;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class FactorTableTests
    {
        [Fact]
        public void EverythingStartsAtNeutral()
        {
            var table = new FactorTable();
            Assert.Equal(100, table.EffectiveFactor("industry.Food"));
            Assert.Equal(100, table.EffectiveFactor("services.Other"));
        }

        [Fact]
        public void ItemWithoutOwnValueInheritsItsCategory()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Industry, 150);
            Assert.Equal(150, table.EffectiveFactor("industry.Food"));
            Assert.Equal(100, table.EffectiveFactor("commerce.Food"));
        }

        [Fact]
        public void ItemValueOverridesCategory()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Industry, 150);
            table.SetItemFactor("industry.Food", 80);
            Assert.True(table.HasItemFactor("industry.Food"));
            Assert.Equal(80, table.EffectiveFactor("industry.Food"));
            Assert.Equal(150, table.EffectiveFactor("industry.Grain"));
        }

        [Fact]
        public void ClearingItemValueFallsBackToCategory()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, 200);
            table.SetItemFactor("services.Elementary", 300);
            table.ClearItemFactor("services.Elementary");
            Assert.False(table.HasItemFactor("services.Elementary"));
            Assert.Equal(200, table.EffectiveFactor("services.Elementary"));
        }

        [Fact]
        public void SetValuesAreNormalized()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Office, 7);
            table.SetItemFactor("office.Software", 900);
            Assert.Equal(25, table.CategoryFactor(Category.Office));
            Assert.Equal(500, table.EffectiveFactor("office.Software"));
        }

        [Fact]
        public void ResetReturnsEverythingToNeutral()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Commerce, 300);
            table.SetItemFactor("commerce.Food", 50);
            table.Reset();
            Assert.False(table.HasItemFactor("commerce.Food"));
            Assert.Equal(100, table.EffectiveFactor("commerce.Food"));
        }

        [Fact]
        public void UnknownItemIsRejected()
        {
            var table = new FactorTable();
            Assert.Throws<ArgumentException>(() => table.SetItemFactor("industry.Gold", 150));
            Assert.Throws<ArgumentException>(() => table.EffectiveFactor("industry.Gold"));
        }
    }
}
