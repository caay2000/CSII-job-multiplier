namespace JobMultiplier.Core
{
    public readonly struct CompanyPinDecision
    {
        public CompanyPinDecision(CompanyPinAction action, int write, bool storeBaseline, int storedOriginal, bool removeBaseline)
            : this(action, write, storeBaseline, storedOriginal, removeBaseline, 0, false)
        {
        }

        public CompanyPinDecision(CompanyPinAction action, int write, bool storeBaseline, int storedOriginal, bool removeBaseline, int target, bool graceDue)
        {
            Action = action;
            Write = write;
            StoreBaseline = storeBaseline;
            StoredOriginal = storedOriginal;
            RemoveBaseline = removeBaseline;
            Target = target;
            GraceDue = graceDue;
        }

        public int Target { get; }

        public bool GraceDue { get; }

        public CompanyPinAction Action { get; }

        public int Write { get; }

        public bool StoreBaseline { get; }

        public int StoredOriginal { get; }

        public bool RemoveBaseline { get; }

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
