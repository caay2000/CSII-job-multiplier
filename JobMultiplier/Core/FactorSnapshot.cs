using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class FactorSnapshot
    {
        public FactorSnapshot(int servicesCategory, IReadOnlyList<ItemFactor> items)
        {
            ServicesCategory = servicesCategory;
            Items = items;
        }

        public int ServicesCategory { get; }

        public IReadOnlyList<ItemFactor> Items { get; }

        public static FactorSnapshot Of(FactorTable table)
        {
            var items = new List<ItemFactor>();
            foreach (KeyValuePair<string, int> pair in table.ItemOverrides)
            {
                if (JobCatalogue.Find(pair.Key).Category == Category.Services)
                {
                    items.Add(new ItemFactor(pair.Key, pair.Value));
                }
            }
            items.Sort((left, right) => string.CompareOrdinal(left.Key, right.Key));
            return new FactorSnapshot(table.CategoryFactor(Category.Services), items);
        }

        public static FactorSnapshot Neutral()
        {
            return new FactorSnapshot(FactorRules.Neutral, new List<ItemFactor>());
        }

        public FactorTable ToTable()
        {
            var table = new FactorTable();
            table.SetCategoryFactor(Category.Services, ServicesCategory);
            foreach (ItemFactor item in Items)
            {
                CatalogueItem catalogueItem = JobCatalogue.Find(item.Key);
                if (catalogueItem != null && catalogueItem.Category == Category.Services)
                {
                    table.SetItemFactor(item.Key, item.Factor);
                }
            }
            return table;
        }
    }

    public readonly struct ItemFactor
    {
        public ItemFactor(string key, int factor)
        {
            Key = key;
            Factor = factor;
        }

        public string Key { get; }

        public int Factor { get; }
    }
}
