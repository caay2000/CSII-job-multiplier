using System;
using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class FactorSnapshot
    {
        readonly Dictionary<Category, int> m_Categories;

        public FactorSnapshot(IReadOnlyDictionary<Category, int> categories, IReadOnlyList<ItemFactor> items)
        {
            m_Categories = new Dictionary<Category, int>();
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                int factor;
                m_Categories[category] = categories.TryGetValue(category, out factor) ? factor : FactorRules.Neutral;
            }
            Items = items;
        }

        public IReadOnlyList<ItemFactor> Items { get; }

        public int CategoryFactor(Category category)
        {
            return m_Categories[category];
        }

        public static FactorSnapshot Of(FactorTable table)
        {
            var items = new List<ItemFactor>();
            foreach (KeyValuePair<string, int> pair in table.ItemOverrides)
            {
                items.Add(new ItemFactor(pair.Key, pair.Value));
            }
            items.Sort((left, right) => string.CompareOrdinal(left.Key, right.Key));
            var categories = new Dictionary<Category, int>();
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                categories[category] = table.CategoryFactor(category);
            }
            return new FactorSnapshot(categories, items);
        }

        public static FactorSnapshot ServicesOnly(int servicesCategory, IEnumerable<ItemFactor> items)
        {
            var categories = new Dictionary<Category, int> { { Category.Services, servicesCategory } };
            var kept = new List<ItemFactor>();
            foreach (ItemFactor item in items)
            {
                CatalogueItem catalogueItem = JobCatalogue.Find(item.Key);
                if (catalogueItem != null && catalogueItem.Category == Category.Services)
                {
                    kept.Add(item);
                }
            }
            return new FactorSnapshot(categories, kept);
        }

        public static FactorSnapshot Neutral()
        {
            return new FactorSnapshot(new Dictionary<Category, int>(), new List<ItemFactor>());
        }

        public FactorTable ToTable()
        {
            var table = new FactorTable();
            foreach (KeyValuePair<Category, int> pair in m_Categories)
            {
                table.SetCategoryFactor(pair.Key, pair.Value);
            }
            foreach (ItemFactor item in Items)
            {
                if (JobCatalogue.Find(item.Key) != null)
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
