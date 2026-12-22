namespace JobMultiplier.Core
{
    public readonly struct CompanyPinDecision
    {
        public CompanyPinDecision(CompanyPinAction action, int write, bool storeBaseline, int storedOriginal, bool removeBaseline)
        {
            Action = action;
            Write = write;
            StoreBaseline = storeBaseline;
            StoredOriginal = storedOriginal;
            RemoveBaseline = removeBaseline;
        }

        public CompanyPinAction Action { get; }

        public int Write { get; }

        public bool StoreBaseline { get; }

        public int StoredOriginal { get; }

        public bool RemoveBaseline { get; }

        public bool Raises(int current)
        {
            return Write > current;
        }

        public static CompanyPinDecision Idle(bool removeBaseline)
        {
            return new CompanyPinDecision(CompanyPinAction.Idle, -1, false, 0, removeBaseline);
        }

        public static CompanyPinDecision Discard(bool hadBaseline)
        {
            return new CompanyPinDecision(CompanyPinAction.Discarded, -1, false, 0, hadBaseline);
        }
    }
}
