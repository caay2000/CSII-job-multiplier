using System;

namespace JobMultiplier.Core
{
    public sealed class WorkplaceReading
    {
        public WorkplaceReading(string key, WorkplaceKind kind, WorkplaceCounts counts, FactorScope scope = FactorScope.Item)
        {
            if (!JobCatalogue.Contains(key))
            {
                throw new ArgumentException("Unknown catalogue item: " + key, nameof(key));
            }
            Key = key;
            Kind = kind;
            Counts = counts;
            Scope = scope;
        }

        public string Key { get; }

        public WorkplaceKind Kind { get; }

        public WorkplaceCounts Counts { get; }

        public FactorScope Scope { get; }
    }
}
