using System;

namespace JobMultiplier.Core
{
    public static class CompanyOutlierRule
    {
        public const int kMinimumJobs = 5;

        public static bool IsOutlier(int current, int cap)
        {
            return current > Math.Max(kMinimumJobs, cap);
        }
    }
}
