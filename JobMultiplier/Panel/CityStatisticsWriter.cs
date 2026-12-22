using Colossal.UI.Binding;
using JobMultiplier.Core;
using JobMultiplier.Systems;

namespace JobMultiplier.Panel
{
    public static class CityStatisticsWriter
    {
        public static void WriteCity(IJsonWriter writer, CityTotals city)
        {
            writer.TypeBegin("JobMultiplier.CityStats");
            Number(writer, "buildings", city.Buildings);
            Number(writer, "jobsBefore", city.JobsBefore);
            Number(writer, "jobsAfter", city.JobsAfter);
            Number(writer, "occupied", city.Occupied);
            Number(writer, "outside", city.Outside);
            Number(writer, "vacanciesBefore", city.VacanciesBefore);
            Number(writer, "vacanciesAfter", city.VacanciesAfter);
            Number(writer, "vacanciesUneducated", city.VacanciesUneducated);
            Number(writer, "vacanciesEducated", city.VacanciesEducated);
            Number(writer, "vacanciesUneducatedAfter", city.VacanciesUneducatedAfter);
            Number(writer, "vacanciesEducatedAfter", city.VacanciesEducatedAfter);
            Number(writer, "unemployed", city.UnemployedTotal);
            Number(writer, "unemployedUneducated", city.UnemployedUneducated);
            Number(writer, "unemployedEducated", city.UnemployedEducated);
            writer.TypeEnd();
        }

        public static void WriteItems(IJsonWriter writer, ItemTotals items, FactorTable factors)
        {
            writer.ArrayBegin(JobCatalogue.Items.Count);
            foreach (CatalogueItem item in JobCatalogue.Items)
            {
                ItemFigures figures = items.Get(item.Key);
                writer.TypeBegin("JobMultiplier.ItemStats");
                writer.PropertyName("key");
                writer.Write(item.Key);
                Number(writer, "buildings", figures.Buildings);
                Number(writer, "gameMax", figures.GameMax);
                Number(writer, "current", figures.Current);
                Number(writer, "occupied", figures.Occupied);
                Number(writer, "outside", figures.Outside);
                Number(writer, "fixed", figures.Fixed);
                Number(writer, "multiplied", figures.Multiplied);
                Number(writer, "total", figures.Total);
                Number(writer, "factor", factors.EffectiveFactor(item.Key));
                Flag(writer, "custom", factors.HasItemFactor(item.Key));
                writer.TypeEnd();
            }
            writer.ArrayEnd();
        }

        public static void WriteFactors(IJsonWriter writer, PendingFactors pending)
        {
            writer.TypeBegin("JobMultiplier.Factors");
            Flag(writer, "changed", pending.HasServiceChanges);
            Flag(writer, "companies", pending.HasCompanyChanges);
            Flag(writer, "blocked", ServiceMultiplierSystem.Blocked);
            writer.PropertyName("categories");
            writer.ArrayBegin(System.Enum.GetValues(typeof(Category)).Length);
            foreach (Category category in System.Enum.GetValues(typeof(Category)))
            {
                writer.TypeBegin("JobMultiplier.CategoryFactor");
                writer.PropertyName("id");
                writer.Write(category.ToString().ToLowerInvariant());
                Number(writer, "factor", pending.Table.CategoryFactor(category));
                writer.TypeEnd();
            }
            writer.ArrayEnd();
            writer.TypeEnd();
        }

        static void Number(IJsonWriter writer, string name, int value)
        {
            writer.PropertyName(name);
            writer.Write(value);
        }

        static void Flag(IJsonWriter writer, string name, bool value)
        {
            writer.PropertyName(name);
            writer.Write(value);
        }
    }
}
