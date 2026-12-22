using System;

namespace JobMultiplier.Core
{
    public sealed class WorkplaceReading
    {
        public WorkplaceReading(string key, WorkplaceKind kind, WorkplaceCounts counts)
        {
            if (!JobCatalogue.Contains(key))
            {
                throw new ArgumentException("Unknown catalogue item: " + key, nameof(key));
            }
            Key = key;
            Kind = kind;
            Counts = counts;
        }

        public string Key { get; }

        public WorkplaceKind Kind { get; }

        public WorkplaceCounts Counts { get; }
    }
}
