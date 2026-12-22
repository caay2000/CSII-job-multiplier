using System;
using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class ItemTally
    {
        public int Entities { get; set; }

        public long Current { get; set; }

        public long Cap { get; set; }
    }

    public sealed class ClassificationTotals
    {
        readonly Dictionary<string, ItemTally> m_Tallies = new Dictionary<string, ItemTally>();

        public void Add(string key, int current, int cap)
        {
            if (!JobCatalogue.Contains(key))
            {
                throw new ArgumentException("Unknown catalogue item: " + key, nameof(key));
            }
            ItemTally tally;
            if (!m_Tallies.TryGetValue(key, out tally))
            {
                tally = new ItemTally();
                m_Tallies[key] = tally;
            }
            tally.Entities++;
            tally.Current += current;
            tally.Cap += cap;
        }

        public ItemTally Get(string key)
        {
            ItemTally tally;
            return m_Tallies.TryGetValue(key, out tally) ? tally : new ItemTally();
        }
    }
}
