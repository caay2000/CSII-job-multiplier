using System.Collections.Generic;
using System.Linq;

namespace JobMultiplier.Core
{
    public static class ClassificationReport
    {
        public static IReadOnlyList<string> Lines(StatisticsReport report, IReadOnlyList<string> unclassifiedCompanies, IReadOnlyList<string> unclassifiedServices)
        {
            var lines = new List<string>();
            foreach (CatalogueItem item in JobCatalogue.Items)
            {
                ItemFigures figures = report.Items.Get(item.Key);
                lines.Add($"{item.Key}: buildings={figures.Buildings} gameMax={figures.GameMax} current={figures.Current} occupied={figures.Occupied} outside={figures.Outside} fixed={figures.Fixed} multiplied={figures.Multiplied} total={figures.Total}");
            }
            AddCity(lines, report.City);
            AddUnclassified(lines, "company", unclassifiedCompanies);
            AddUnclassified(lines, "service", unclassifiedServices);
            return lines;
        }

        static void AddCity(List<string> lines, CityTotals city)
        {
            lines.Add($"city: buildings={city.Buildings} jobsBefore={city.JobsBefore} jobsAfter={city.JobsAfter} occupied={city.Occupied} outside={city.Outside}");
            lines.Add($"city vacancies: before={city.VacanciesBefore} uneducated={city.VacanciesUneducated} educated={city.VacanciesEducated} after={city.VacanciesAfter}");
            lines.Add($"city unemployed: total={city.UnemployedTotal} uneducated={city.UnemployedUneducated} educated={city.UnemployedEducated}");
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
