namespace JobMultiplier.Core
{
    public static class ServiceFactors
    {
        public static int ForBuilding(string key, FactorTable factors)
        {
            return factors.EffectiveFactor(key);
        }

        public static int ForUpgrade(UpgradeTarget target, FactorTable factors)
        {
            return target.Kind == UpgradeTargetKind.Item
                ? factors.EffectiveFactor(target.Key)
                : factors.CategoryFactor(Category.Services);
        }
    }
}
