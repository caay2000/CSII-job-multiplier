using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public static class ServiceCapacity
    {
        public static int Of(ServiceWorkers owner, IReadOnlyList<ServiceWorkers> upgrades, bool hasUpgradeBuffer, SchoolSeats? school)
        {
            int result = owner.Max;
            int minimum = owner.MinimumLimit == 0 ? owner.Max : owner.MinimumLimit;
            foreach (ServiceWorkers upgrade in upgrades)
            {
                minimum += upgrade.MinimumLimit;
                result += upgrade.Max;
            }
            if (!hasUpgradeBuffer)
            {
                return owner.Max;
            }
            if (!school.HasValue)
            {
                return result;
            }
            return System.Math.Max(minimum, SeatedMax(result, school.Value));
        }

        static int SeatedMax(int max, SchoolSeats seats)
        {
            float fraction = seats.Capacity > 0 ? System.Math.Max(0f, System.Math.Min(1f, (float)seats.Students / seats.Capacity)) : (seats.Students > 0 ? 1f : 0f);
            return (int)(max * fraction);
        }
    }
}
