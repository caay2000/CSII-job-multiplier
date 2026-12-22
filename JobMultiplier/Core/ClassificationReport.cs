using System.Collections.Generic;
using System.Linq;

namespace JobMultiplier.Core
{
    public static class ClassificationReport
    {
        public static IReadOnlyList<string> Lines(ClassificationTotals totals, IReadOnlyList<string> unclassifiedCompanies, IReadOnlyList<string> unclassifiedServices)
        {
            var lines = new List<string>();
            foreach (CatalogueItem item in JobCatalogue.Items)
            {
                ItemTally tally = totals.Get(item.Key);
                lines.Add($"{item.Key}: entities={tally.Entities} current={tally.Current} cap={tally.Cap}");
            }
            AddUnclassified(lines, "company", unclassifiedCompanies);
            AddUnclassified(lines, "service", unclassifiedServices);
            return lines;
        }

        static void AddUnclassified(List<string> lines, string kind, IReadOnlyList<string> names)
        {
            var counts = names.GroupBy(name => name).OrderBy(group => group.Key);
            foreach (IGrouping<string, string> group in counts)
            {
                lines.Add($"unclassified {kind}: {group.Key} x{group.Count()}");
            }
        }
    }
}
