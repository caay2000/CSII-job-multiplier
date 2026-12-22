using System.Collections.Generic;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class CompanyPinRuleTests
    {
        static CompanyPinState Fresh(int cap, int current, int factor)
        {
            return new CompanyPinState(false, true, 0, 0, cap, current, factor, false);
        }

        static CompanyPinState Held(int original, int target, int cap, int current, int factor, bool sameProperty = true)
        {
            return new CompanyPinState(true, sameProperty, original, target, cap, current, factor, false);
        }

        [Fact]
        public void FirstDecisionCapturesCurrentAsOriginal()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Fresh(cap: 20, current: 20, factor: 150));
            Assert.Equal(CompanyPinAction.Pinned, decision.Action);
            Assert.Equal(30, decision.Write);
            Assert.True(decision.StoreBaseline);
            Assert.Equal(20, decision.StoredOriginal);
            Assert.Equal(30, decision.Target);
            Assert.True(decision.GraceDue);
        }

        [Fact]
        public void HundredPercentWithoutBaselineIsUntouched()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Fresh(cap: 20, current: 17, factor: 100));
            Assert.Equal(CompanyPinAction.Idle, decision.Action);
            Assert.Equal(-1, decision.Write);
            Assert.False(decision.StoreBaseline);
            Assert.False(decision.RemoveBaseline);
        }

        [Fact]
        public void BaseZeroIsUntouched()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Fresh(cap: 0, current: 0, factor: 200));
            Assert.Equal(CompanyPinAction.Idle, decision.Action);
            Assert.Equal(-1, decision.Write);
            Assert.False(decision.StoreBaseline);
        }

        [Fact]
        public void RepeatedDecisionAfterApplyIsIdempotent()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 20, target: 30, cap: 20, current: 30, factor: 150));
            Assert.Equal(-1, decision.Write);
            Assert.False(decision.StoreBaseline);
            Assert.False(decision.GraceDue);
        }

        [Fact]
        public void HeldValueIsNotMultipliedAgain()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 20, target: 30, cap: 20, current: 45, factor: 150));
            Assert.Equal(30, decision.Write);
        }

        [Fact]
        public void TinyCapKeepsOriginalJobsOfAWarehouse()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 20, target: 0, cap: 1, current: 20, factor: 150));
            Assert.Equal(CompanyPinAction.Pinned, decision.Action);
            Assert.Equal(30, decision.Write);
            CompanyPinDecision raised = CompanyPinRule.Decide(Fresh(cap: 1, current: 1, factor: 150));
            Assert.Equal(2, raised.Write);
        }

        [Fact]
        public void MoveDiscardsOriginalAndUsesNewCapOnly()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 60, target: 90, cap: 20, current: 90, factor: 150, sameProperty: false));
            Assert.Equal(30, decision.Write);
            Assert.True(decision.StoreBaseline);
            Assert.Equal(0, decision.StoredOriginal);
        }

        [Fact]
        public void MoveTwiceDoesNotAccumulate()
        {
            CompanyPinDecision afterMove = CompanyPinRule.Decide(Held(original: 0, target: 30, cap: 20, current: 30, factor: 150));
            Assert.Equal(-1, afterMove.Write);
            Assert.False(afterMove.StoreBaseline);
            CompanyPinDecision secondMove = CompanyPinRule.Decide(Held(original: 0, target: 30, cap: 20, current: 30, factor: 150, sameProperty: false));
            Assert.Equal(-1, secondMove.Write);
            Assert.Equal(0, secondMove.StoredOriginal);
        }

        [Fact]
        public void BackToHundredRestoresOriginal()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 20, target: 40, cap: 20, current: 30, factor: 100));
            Assert.Equal(CompanyPinAction.Restored, decision.Action);
            Assert.Equal(20, decision.Write);
            Assert.True(decision.RemoveBaseline);
        }

        [Fact]
        public void BackToHundredAfterMoveRestoresCap()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 0, target: 80, cap: 25, current: 40, factor: 100, sameProperty: false));
            Assert.Equal(25, decision.Write);
            Assert.True(decision.RemoveBaseline);
        }

        [Fact]
        public void OverriddenCompanyIsNeverWrittenAndKeepsZeroOriginal()
        {
            var state = new CompanyPinState(true, true, 20, 30, 20, 33, 150, overridden: true);
            CompanyPinDecision decision = CompanyPinRule.Decide(state);
            Assert.Equal(CompanyPinAction.Discarded, decision.Action);
            Assert.Equal(-1, decision.Write);
            Assert.True(decision.StoreBaseline);
            Assert.Equal(0, decision.StoredOriginal);
            Assert.False(decision.RemoveBaseline);
        }

        [Fact]
        public void GraceIsGrantedOnlyWhenTheTargetRises()
        {
            CompanyPinDecision trimmed = CompanyPinRule.Decide(Held(original: 20, target: 30, cap: 20, current: 22, factor: 150));
            Assert.Equal(30, trimmed.Write);
            Assert.False(trimmed.GraceDue);
            CompanyPinDecision factorUp = CompanyPinRule.Decide(Held(original: 20, target: 30, cap: 20, current: 30, factor: 200));
            Assert.Equal(40, factorUp.Write);
            Assert.True(factorUp.GraceDue);
        }

        [Fact]
        public void BaseIsMaxOfCapAndOriginal()
        {
            Assert.Equal(60, CompanyPinRule.BaseWorkers(original: 60, gameCap: 20));
            Assert.Equal(20, CompanyPinRule.BaseWorkers(original: 5, gameCap: 20));
        }

        [Fact]
        public void OriginalForFollowsTheBaseline()
        {
            Assert.Equal(17, CompanyPinRule.OriginalFor(false, false, 0, 17));
            Assert.Equal(40, CompanyPinRule.OriginalFor(true, true, 40, 99));
            Assert.Equal(0, CompanyPinRule.OriginalFor(true, false, 40, 99));
        }

        // Several ticks run before the queued baseline changes are applied (GameSimulation runs more than once a frame).
        // Each tick decides from the stored state only; the queue dedupes the same change.
        sealed class Company
        {
            public bool HasBaseline;
            public int Property = 1;
            public int Original;
            public int Target;
            public int Workers;
            public int Cap;
            public int Factor = 100;
            public int Graces;
            public readonly List<int> QueuedAdds = new List<int>();
            public bool QueuedRemove;

            public void Tick(int ticksSeen, int property)
            {
                int original = CompanyPinRule.OriginalFor(HasBaseline, Property == property, Original, Workers);
                var state = new CompanyPinState(HasBaseline, Property == property, Original, Target, Cap, Workers, Factor, false);
                CompanyPinDecision decision = CompanyPinRule.Decide(state);
                if (!HasBaseline)
                {
                    if (decision.StoreBaseline && QueuedAdds.Count == 0)
                    {
                        QueuedAdds.Add(original);
                    }
                    return;
                }
                if (decision.RemoveBaseline)
                {
                    QueuedRemove = true;
                }
                else if (decision.StoreBaseline)
                {
                    Property = property;
                    Original = decision.StoredOriginal;
                    Target = decision.Target;
                }
                if (decision.Write >= 0)
                {
                    if (decision.GraceDue)
                    {
                        Graces++;
                    }
                    Workers = decision.Write;
                }
            }

            public void Apply(int property)
            {
                if (QueuedAdds.Count > 0 && !HasBaseline)
                {
                    HasBaseline = true;
                    Property = property;
                    Original = QueuedAdds[0];
                    Target = 0;
                }
                QueuedAdds.Clear();
                if (QueuedRemove && HasBaseline)
                {
                    HasBaseline = false;
                }
                QueuedRemove = false;
            }
        }

        [Fact]
        public void StaleTicksBeforeApplyPinOnceWithoutAccumulating()
        {
            var company = new Company { Workers = 20, Cap = 20, Factor = 200 };
            for (int t = 0; t < 4; t++)
            {
                company.Tick(t, 1);
            }
            Assert.Equal(20, company.Workers);
            Assert.Single(company.QueuedAdds);
            company.Apply(1);
            company.Tick(0, 1);
            company.Tick(0, 1);
            company.Tick(0, 1);
            Assert.Equal(40, company.Workers);
            Assert.Equal(20, company.Original);
            Assert.Equal(1, company.Graces);
        }

        [Fact]
        public void StaleTicksBeforeApplyRestoreOnce()
        {
            var company = new Company { HasBaseline = true, Property = 1, Original = 20, Target = 40, Workers = 40, Cap = 20, Factor = 100 };
            for (int t = 0; t < 4; t++)
            {
                company.Tick(t, 1);
            }
            Assert.Equal(20, company.Workers);
            Assert.True(company.QueuedRemove);
            company.Apply(1);
            Assert.False(company.HasBaseline);
            company.Tick(0, 1);
            Assert.Equal(20, company.Workers);
        }

        [Fact]
        public void ReportPassReachesTheTargetAfterApply()
        {
            var company = new Company { Workers = 20, Cap = 20, Factor = 200 };
            company.Tick(0, 1);
            company.Apply(1);
            company.Tick(0, 1);
            Assert.Equal(40, company.Workers);
            Assert.True(company.HasBaseline);
            Assert.Equal(20, company.Original);
        }

        [Fact]
        public void MoveAcrossStaleTicksDoesNotAccumulate()
        {
            var company = new Company { HasBaseline = true, Property = 1, Original = 20, Target = 40, Workers = 40, Cap = 25, Factor = 200 };
            for (int t = 0; t < 3; t++)
            {
                company.Tick(t, 2);
            }
            Assert.Equal(50, company.Workers);
            company.Apply(2);
            Assert.Equal(2, company.Property);
            Assert.Equal(0, company.Original);
        }

        [Fact]
        public void FactorChangeAcrossStaleTicksWritesTargetOnce()
        {
            var company = new Company { HasBaseline = true, Property = 1, Original = 20, Target = 40, Workers = 40, Cap = 20, Factor = 150 };
            for (int t = 0; t < 3; t++)
            {
                company.Tick(t, 1);
            }
            Assert.Equal(30, company.Workers);
            Assert.Equal(0, company.Graces);
        }
    }
}
