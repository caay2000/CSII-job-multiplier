namespace JobMultiplier.Core
{
    public struct WorkplaceSplit
    {
        public WorkplaceSplit(WorkplaceCounts kept, WorkplaceCounts taken)
        {
            Kept = kept;
            Taken = taken;
        }

        public WorkplaceCounts Kept { get; }

        public WorkplaceCounts Taken { get; }

        public static WorkplaceSplit Take(WorkplaceCounts whole, int workers)
        {
            if (whole.GameMax <= 0 || workers <= 0)
            {
                return new WorkplaceSplit(whole, new WorkplaceCounts());
            }
            int moved = System.Math.Min(workers, whole.GameMax);
            var kept = new WorkplaceCounts
            {
                Buildings = whole.Buildings,
                GameMax = whole.GameMax - moved,
                Current = Remainder(whole.Current, moved, whole.GameMax),
                Occupied = Remainder(whole.Occupied, moved, whole.GameMax),
                Outside = Remainder(whole.Outside, moved, whole.GameMax),
                Slots = whole.Slots.Portion(Fraction(whole.GameMax - moved, whole.GameMax)),
                IsFixed = whole.IsFixed
            };
            var taken = new WorkplaceCounts
            {
                GameMax = moved,
                Current = whole.Current - kept.Current,
                Occupied = whole.Occupied - kept.Occupied,
                Outside = whole.Outside - kept.Outside,
                Slots = whole.Slots.Portion(Fraction(moved, whole.GameMax))
            };
            return new WorkplaceSplit(kept, taken);
        }

        static double Fraction(int part, int whole)
        {
            return (double)part / whole;
        }

        static int Remainder(int value, int moved, int gameMax)
        {
            long share = (long)value * moved / gameMax;
            return (int)System.Math.Max(0L, value - share);
        }
    }
}
