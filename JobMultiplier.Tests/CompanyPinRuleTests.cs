using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class CompanyPinRuleTests
    {
        static CompanyPinState Fresh(int cap, int current, int factor, bool overridden = false)
        {
            return new CompanyPinState(false, true, 0, cap, current, factor, overridden);
        }

        static CompanyPinState Held(int original, int cap, int current, int factor, bool sameProperty = true)
        {
            return new CompanyPinState(true, sameProperty, original, cap, current, factor, false);
        }

        [Fact]
        public void FirstApplyCapturesCurrentAsOriginalAndWritesTarget()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Fresh(cap: 20, current: 20, factor: 150));
            Assert.Equal(CompanyPinAction.Pinned, decision.Action);
            Assert.Equal(30, decision.Write);
            Assert.True(decision.StoreBaseline);
            Assert.Equal(20, decision.StoredOriginal);
            Assert.True(decision.Raises(20));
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
        public void RepeatedApplyIsIdempotent()
        {
            CompanyPinDecision first = CompanyPinRule.Decide(Fresh(cap: 20, current: 20, factor: 150));
            CompanyPinDecision second = CompanyPinRule.Decide(Held(first.StoredOriginal, cap: 20, current: first.Write, factor: 150));
            Assert.Equal(-1, second.Write);
            Assert.False(second.StoreBaseline);
        }

        [Fact]
        public void HeldValueIsNotMultipliedAgain()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 20, cap: 20, current: 45, factor: 150));
            Assert.Equal(30, decision.Write);
        }

        [Fact]
        public void TinyCapKeepsOriginalJobsOfAWarehouse()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 20, cap: 1, current: 20, factor: 150));
            Assert.Equal(CompanyPinAction.Pinned, decision.Action);
            Assert.Equal(30, decision.Write);
            CompanyPinDecision raised = CompanyPinRule.Decide(Fresh(cap: 1, current: 1, factor: 150));
            Assert.Equal(2, raised.Write);
        }

        [Fact]
        public void MoveDiscardsOriginalAndUsesNewCapOnly()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 60, cap: 20, current: 90, factor: 150, sameProperty: false));
            Assert.Equal(30, decision.Write);
            Assert.True(decision.StoreBaseline);
            Assert.Equal(0, decision.StoredOriginal);
        }

        [Fact]
        public void MoveTwiceDoesNotAccumulate()
        {
            CompanyPinDecision afterMove = CompanyPinRule.Decide(Held(original: 0, cap: 20, current: 30, factor: 150));
            Assert.False(afterMove.StoreBaseline);
            Assert.Equal(-1, afterMove.Write);
            CompanyPinDecision secondMove = CompanyPinRule.Decide(Held(original: 0, cap: 20, current: 30, factor: 150, sameProperty: false));
            Assert.Equal(-1, secondMove.Write);
            Assert.True(secondMove.StoreBaseline);
            Assert.Equal(0, secondMove.StoredOriginal);
        }

        [Fact]
        public void BackToHundredRestoresOriginal()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 20, cap: 20, current: 30, factor: 100));
            Assert.Equal(CompanyPinAction.Restored, decision.Action);
            Assert.Equal(20, decision.Write);
            Assert.True(decision.RemoveBaseline);
        }

        [Fact]
        public void BackToHundredAfterMoveRestoresCap()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 0, cap: 25, current: 40, factor: 100, sameProperty: false));
            Assert.Equal(25, decision.Write);
            Assert.True(decision.RemoveBaseline);
        }

        [Fact]
        public void BackToHundredWithAlreadyRestoredValueWritesNothing()
        {
            CompanyPinDecision decision = CompanyPinRule.Decide(Held(original: 20, cap: 20, current: 20, factor: 100));
            Assert.Equal(-1, decision.Write);
            Assert.True(decision.RemoveBaseline);
        }

        [Fact]
        public void OverriddenCompanyIsNeverWrittenAndLosesItsBaseline()
        {
            var state = new CompanyPinState(true, true, 20, 20, 33, 150, overridden: true);
            CompanyPinDecision decision = CompanyPinRule.Decide(state);
            Assert.Equal(CompanyPinAction.Discarded, decision.Action);
            Assert.Equal(-1, decision.Write);
            Assert.False(decision.StoreBaseline);
            Assert.True(decision.RemoveBaseline);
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
    }
}
