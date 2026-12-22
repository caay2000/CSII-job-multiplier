using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public static class StatisticsBuilder
    {
        public static StatisticsReport Build(IEnumerable<WorkplaceReading> readings, FactorTable factors, int unemployedTotal, UnemploymentTally unemployment)
        {
            var items = new ItemTotals();
            var city = new CityTotals();
            foreach (WorkplaceReading reading in readings)
            {
                int factor = reading.Scope == FactorScope.ServicesCategory ? factors.CategoryFactor(Category.Services) : factors.EffectiveFactor(reading.Key);
                PreviewFigures preview = WorkplacePreview.Of(reading, factor);
                items.Add(reading, preview);
                city.Add(reading, preview);
            }
            city.SetUnemployment(unemployedTotal, unemployment);
            return new StatisticsReport(items, city);
        }
    }
}
