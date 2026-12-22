namespace JobMultiplier.Core
{
    public readonly struct CompanyPinState
    {
        public CompanyPinState(bool hasBaseline, bool sameProperty, int storedOriginal, int storedTarget, int gameCap, int current, int factorPercent, bool overridden)
        {
            HasBaseline = hasBaseline;
            SameProperty = sameProperty;
            StoredOriginal = storedOriginal;
            StoredTarget = storedTarget;
            GameCap = gameCap;
            Current = current;
            FactorPercent = factorPercent;
            Overridden = overridden;
        }

        public bool HasBaseline { get; }

        public bool SameProperty { get; }

        public int StoredOriginal { get; }

        public int StoredTarget { get; }

        public int GameCap { get; }

        public int Current { get; }

        public int FactorPercent { get; }

        public bool Overridden { get; }
    }
}
