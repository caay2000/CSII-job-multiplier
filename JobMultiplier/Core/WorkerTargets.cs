using System;

namespace JobMultiplier.Core
{
    public static class WorkerTargets
    {
        public static int Scale(int baseWorkers, int factorPercent)
        {
            if (baseWorkers <= 0)
            {
                return 0;
            }
            if (factorPercent == FactorRules.Neutral)
            {
                return baseWorkers;
            }
            long product = (long)baseWorkers * factorPercent;
            long scaled = factorPercent > FactorRules.Neutral ? (product + 99) / 100 : (product + 50) / 100;
            return (int)Math.Max(1L, scaled);
        }

        public static int CompanyTarget(int gameCap, int factorPercent)
        {
            return Scale(gameCap, factorPercent);
        }

        public static int ServiceTarget(int originalWorkers, int factorPercent)
        {
            return Scale(originalWorkers, factorPercent);
        }
    }
}
