using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class CompanyChangeScenariosTests
    {
        sealed class Company
        {
            public bool HasBaseline;
            public int Property;
            public int Original;
            public int Target;
            public int Current;
        }

        static CompanyPinDecision Tick(Company company, int property, int cap, int factor, bool overridden = false)
        {
            var state = new CompanyPinState(company.HasBaseline, company.HasBaseline && company.Property == property, company.Original, company.Target, cap, company.Current, factor, overridden);
            CompanyPinDecision decision = CompanyPinRule.Decide(state);
            if (decision.StoreBaseline)
            {
                company.HasBaseline = true;
                company.Property = property;
                company.Original = decision.StoredOriginal;
                company.Target = decision.Target;
            }
            if (decision.RemoveBaseline)
            {
                company.HasBaseline = false;
            }
            if (decision.Write >= 0)
            {
                company.Current = decision.Write;
            }
            return decision;
        }

        static Company Pinned(int property, int original, int target)
        {
            return new Company { HasBaseline = true, Property = property, Original = original, Target = target, Current = target };
        }

        [Fact]
        public void ChangeCompanyResetBuildsBaseFromCapNotFromPlayerNumber()
        {
            var company = Pinned(property: 1, original: 20, target: 30);
            company.Current = 500;
            CompanyPinDecision fixedDecision = Tick(company, property: 1, cap: 30, factor: 150, overridden: true);
            Assert.Equal(-1, fixedDecision.Write);
            Assert.False(company.HasBaseline);
            company.Current = 20;
            CompanyPinDecision released = Tick(company, property: 1, cap: 30, factor: 150);
            Assert.Equal(45, released.Write);
            Assert.Equal(45, company.Current);
        }

        [Fact]
        public void UnpinnedHundredPercentCompanyIsNotWrittenThroughOverrideAndReset()
        {
            var company = new Company { Property = 1, Current = 20 };
            Assert.Equal(-1, Tick(company, property: 1, cap: 30, factor: 100, overridden: true).Write);
            Assert.False(company.HasBaseline);
            company.Current = 20;
            Assert.Equal(-1, Tick(company, property: 1, cap: 30, factor: 100).Write);
            Assert.False(company.HasBaseline);
            Assert.Equal(20, company.Current);
        }

        [Fact]
        public void ChangeCompanyResetAtHundredPercentWritesNothingAfterPin()
        {
            var company = Pinned(property: 1, original: 20, target: 30);
            company.Current = 500;
            Tick(company, property: 1, cap: 30, factor: 150, overridden: true);
            company.Current = 20;
            Assert.Equal(-1, Tick(company, property: 1, cap: 30, factor: 100).Write);
            Assert.Equal(20, company.Current);
            Assert.False(company.HasBaseline);
        }

        [Fact]
        public void OverriddenCompanyNeverChangesWhileFixed()
        {
            var company = Pinned(property: 1, original: 20, target: 30);
            company.Current = 40;
            for (int tick = 0; tick < 5; tick++)
            {
                CompanyPinDecision decision = Tick(company, property: 1, cap: 20, factor: 150, overridden: true);
                Assert.Equal(-1, decision.Write);
            }
            Assert.Equal(40, company.Current);
        }

        [Fact]
        public void ReplaceWithoutKeepingOverrideDoesNotAccumulate()
        {
            var company = new Company { Property = 1, Current = 20 };
            CompanyPinDecision first = Tick(company, property: 1, cap: 30, factor: 150);
            Assert.Equal(45, first.Write);
            for (int tick = 0; tick < 3; tick++)
            {
                Assert.Equal(-1, Tick(company, property: 1, cap: 30, factor: 150).Write);
            }
            var replaced = new Company { Property = 1, Current = 20 };
            Assert.Equal(45, Tick(replaced, property: 1, cap: 30, factor: 150).Write);
        }

        [Fact]
        public void ReplaceKeepingOverrideIsFixedAndNeverRewritten()
        {
            var kept = new Company { Property = 1, Current = 40 };
            for (int tick = 0; tick < 3; tick++)
            {
                Assert.Equal(-1, Tick(kept, property: 1, cap: 30, factor: 150, overridden: true).Write);
            }
            Assert.Equal(40, kept.Current);
        }

        [Fact]
        public void MoveTwiceUsesCapEachTimeWithoutAccumulation()
        {
            var company = Pinned(property: 1, original: 20, target: 30);
            company.Current = 45;
            CompanyPinDecision moved = Tick(company, property: 2, cap: 20, factor: 150);
            Assert.Equal(30, moved.Write);
            Assert.Equal(0, company.Original);
            Assert.Equal(-1, Tick(company, property: 2, cap: 20, factor: 150).Write);
            Assert.Equal(-1, Tick(company, property: 3, cap: 20, factor: 150).Write);
            Assert.Equal(30, company.Current);
        }

        [Fact]
        public void LevelUpGivesCapTimesFactorWithoutAccumulation()
        {
            var company = Pinned(property: 1, original: 20, target: 30);
            CompanyPinDecision levelUp = Tick(company, property: 1, cap: 40, factor: 150);
            Assert.Equal(60, levelUp.Write);
            Assert.Equal(60, company.Current);
            Assert.Equal(-1, Tick(company, property: 1, cap: 40, factor: 150).Write);
        }

        [Fact]
        public void ExtractorAreaGrowthGivesCapTimesFactorWithoutAccumulation()
        {
            var extractor = new Company { Property = 1, Current = 5 };
            Assert.Equal(8, Tick(extractor, property: 1, cap: 5, factor: 150).Write);
            CompanyPinDecision grown = Tick(extractor, property: 1, cap: 12, factor: 150);
            Assert.Equal(18, grown.Write);
            Assert.Equal(-1, Tick(extractor, property: 1, cap: 12, factor: 150).Write);
        }

        [Fact]
        public void RepeatedTicksWithUnchangedStateAreIdempotent()
        {
            var company = new Company { Property = 1, Current = 20 };
            Tick(company, property: 1, cap: 20, factor: 150);
            int settled = company.Current;
            for (int tick = 0; tick < 10; tick++)
            {
                Assert.Equal(-1, Tick(company, property: 1, cap: 20, factor: 150).Write);
            }
            Assert.Equal(settled, company.Current);
        }
    }
}
