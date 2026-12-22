using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class PendingFactorsTests
    {
        [Fact]
        public void BeginCopiesTheAppliedTable()
        {
            var applied = new FactorTable();
            applied.SetItemFactor("industry.Food", 150);
            var pending = new PendingFactors();
            pending.Begin(applied);
            Assert.Equal(150, pending.Table.EffectiveFactor("industry.Food"));
            Assert.False(pending.HasChanges);
            pending.SetItem("industry.Food", 150);
            Assert.False(pending.HasChanges);
        }

        [Fact]
        public void ChangesDoNotTouchTheAppliedTable()
        {
            var applied = new FactorTable();
            var pending = new PendingFactors();
            pending.Begin(applied);
            pending.SetCategory("Industry", 200);
            pending.SetItem("commerce.Food", 300);
            Assert.True(pending.HasChanges);
            Assert.Equal(100, applied.EffectiveFactor("industry.Wood"));
            Assert.Equal(100, applied.EffectiveFactor("commerce.Food"));
        }

        [Fact]
        public void CategoryNameIsCaseInsensitiveAndUnknownIsIgnored()
        {
            var pending = new PendingFactors();
            pending.Begin(new FactorTable());
            pending.SetCategory("office", 120);
            pending.SetCategory("nonsense", 300);
            Assert.Equal(120, pending.Table.CategoryFactor(Category.Office));
            Assert.Equal(100, pending.Table.CategoryFactor(Category.Industry));
        }

        [Fact]
        public void TypedValuesAreRoundedToTheStep()
        {
            var pending = new PendingFactors();
            pending.Begin(new FactorTable());
            pending.SetItem("industry.Food", 127.4);
            Assert.Equal(125, pending.Table.EffectiveFactor("industry.Food"));
            pending.SetItem("industry.Food", 9999);
            Assert.Equal(FactorRules.Maximum, pending.Table.EffectiveFactor("industry.Food"));
        }

        [Fact]
        public void NotANumberAndUnknownKeysAreIgnored()
        {
            var pending = new PendingFactors();
            pending.Begin(new FactorTable());
            pending.SetItem("industry.Food", double.NaN);
            pending.SetItem("no.such", 150);
            Assert.False(pending.HasChanges);
            Assert.False(pending.Table.HasItemFactor("industry.Food"));
        }

        [Fact]
        public void ClearItemInheritsAgain()
        {
            var pending = new PendingFactors();
            pending.Begin(new FactorTable());
            pending.SetCategory("Industry", 110);
            pending.SetItem("industry.Food", 150);
            pending.ClearItem("industry.Food");
            Assert.Equal(110, pending.Table.EffectiveFactor("industry.Food"));
        }

        [Fact]
        public void RestoreVanillaResetsEverything()
        {
            var pending = new PendingFactors();
            pending.Begin(new FactorTable());
            pending.SetCategory("Industry", 110);
            pending.SetItem("industry.Food", 150);
            pending.RestoreVanilla();
            Assert.Equal(100, pending.Table.EffectiveFactor("industry.Food"));
            Assert.False(pending.Table.HasItemFactor("industry.Food"));
            Assert.False(pending.HasChanges);
        }

        [Fact]
        public void HasChangesComparesWithTheAppliedTable()
        {
            var applied = new FactorTable();
            applied.SetCategoryFactor(Category.Industry, 110);
            var pending = new PendingFactors();
            pending.Begin(applied);
            pending.RestoreVanilla();
            Assert.True(pending.HasChanges);
        }
    }
}
