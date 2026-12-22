using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public enum UpgradeTargetKind
    {
        NoData,
        Item,
        Shared
    }

    public readonly struct UpgradeTarget
    {
        UpgradeTarget(UpgradeTargetKind kind, string key)
        {
            Kind = kind;
            Key = key;
        }

        public UpgradeTargetKind Kind { get; }

        public string Key { get; }

        public static UpgradeTarget Of(IReadOnlyList<string> buildingItemKeys)
        {
            if (buildingItemKeys.Count == 0)
            {
                return new UpgradeTarget(UpgradeTargetKind.NoData, null);
            }
            string first = buildingItemKeys[0];
            bool allSame = true;
            foreach (string key in buildingItemKeys)
            {
                if (key == null)
                {
                    return new UpgradeTarget(UpgradeTargetKind.NoData, null);
                }
                allSame &= key == first;
            }
            return allSame
                ? new UpgradeTarget(UpgradeTargetKind.Item, first)
                : new UpgradeTarget(UpgradeTargetKind.Shared, null);
        }
    }
}
