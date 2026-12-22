using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public static class UpgradeAssignment
    {
        public static string ItemOf(IReadOnlyList<string> buildingItemKeys)
        {
            string found = null;
            foreach (string key in buildingItemKeys)
            {
                if (key == null)
                {
                    return null;
                }
                if (found == null)
                {
                    found = key;
                }
                else if (found != key)
                {
                    return null;
                }
            }
            return found;
        }
    }
}
