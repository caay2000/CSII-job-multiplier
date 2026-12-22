using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public static class ServiceFactors
    {
        public static int ForBuilding(string key, FactorTable factors)
        {
            return factors.EffectiveFactor(key);
        }

        public static bool NeedsWrite(int factorPercent, bool wasScaled)
        {
            return factorPercent != FactorRules.Neutral || wasScaled;
        }

        public static bool BuildingNeedsWrite(bool ownerTouched, IEnumerable<bool> upgradeTouched)
        {
            if (ownerTouched)
            {
                return true;
            }
            foreach (bool touched in upgradeTouched)
            {
                if (touched)
                {
                    return true;
                }
            }
            return false;
        }

        public static int ForUpgrade(UpgradeTarget target, FactorTable factors)
        {
            return target.Kind == UpgradeTargetKind.Item
                ? factors.EffectiveFactor(target.Key)
                : factors.CategoryFactor(Category.Services);
        }
    }
}
