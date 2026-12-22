namespace JobMultiplier.Systems
{
    public readonly struct PassResult
    {
        public PassResult(int changed, int skipped, int upgrades)
        {
            Changed = changed;
            Skipped = skipped;
            Upgrades = upgrades;
        }

        public int Changed { get; }

        public int Skipped { get; }

        public int Upgrades { get; }
    }
}
