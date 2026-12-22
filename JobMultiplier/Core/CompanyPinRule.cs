namespace JobMultiplier.Core
{
    public static class CompanyPinRule
    {
        public static int BaseWorkers(int original, int gameCap)
        {
            return original > gameCap ? original : gameCap;
        }

        public static int OriginalFor(bool hasBaseline, bool sameProperty, int storedOriginal, int current)
        {
            if (!hasBaseline)
            {
                return current;
            }
            return sameProperty ? storedOriginal : 0;
        }

        public static CompanyPinDecision Decide(CompanyPinState state)
        {
            if (state.Overridden)
            {
                return CompanyPinDecision.Discard(state.HasBaseline);
            }
            int original = OriginalFor(state.HasBaseline, state.SameProperty, state.StoredOriginal, state.Current);
            if (state.FactorPercent == FactorRules.Neutral)
            {
                return RestoreOrIdle(state, original);
            }
            int baseWorkers = BaseWorkers(original, state.GameCap);
            if (baseWorkers <= 0)
            {
                return CompanyPinDecision.Idle(state.HasBaseline);
            }
            int target = WorkerTargets.CompanyTarget(baseWorkers, state.FactorPercent);
            bool store = !state.HasBaseline || !state.SameProperty || state.StoredOriginal != original || state.StoredTarget != target;
            bool raised = target > state.Current;
            bool grace = raised && (!state.HasBaseline || target > state.StoredTarget);
            return new CompanyPinDecision(
                CompanyPinAction.Pinned,
                target != state.Current ? target : -1,
                store,
                original,
                false,
                target,
                grace);
        }

        static CompanyPinDecision RestoreOrIdle(CompanyPinState state, int original)
        {
            if (!state.HasBaseline)
            {
                return CompanyPinDecision.Idle(false);
            }
            int restore = original > 0 ? original : state.GameCap;
            bool write = restore > 0 && restore != state.Current;
            return new CompanyPinDecision(CompanyPinAction.Restored, write ? restore : -1, false, 0, true);
        }
    }
}
