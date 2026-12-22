using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public static class MaintenanceTags
    {
        const int kPark = 1;
        const int kRoad = 2;
        const int kSnow = 4;
        const int kVehicle = 8;

        public static IEnumerable<string> From(int flags)
        {
            var tags = new List<string>();
            if ((flags & kPark) != 0)
            {
                tags.Add("Maintenance:Park");
            }
            if ((flags & (kRoad | kSnow | kVehicle)) != 0)
            {
                tags.Add("Maintenance:Road");
            }
            return tags;
        }
    }
}
