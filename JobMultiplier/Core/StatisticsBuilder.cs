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
                PreviewFigures preview = WorkplacePreview.Of(reading, factors.EffectiveFactor(reading.Key));
                items.Add(reading, preview);
                city.Add(reading, preview);
            }
            city.SetUnemployment(unemployedTotal, unemployment);
            return new StatisticsReport(items, city);
        }
    }
}
