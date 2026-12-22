using System.Collections.Generic;
using System.Linq;

namespace JobMultiplier.Core
{
    public static class JobCatalogue
    {
        public static readonly IReadOnlyList<string> ProcessedResources = new[]
        {
            "ConvenienceFood", "Food", "Beverages", "Textiles", "Timber", "Paper", "Furniture", "Metals", "Steel",
            "Minerals", "Concrete", "Machinery", "Electronics", "Vehicles", "Petrochemicals", "Plastics",
            "Chemicals", "Pharmaceuticals",
        };

        public static readonly IReadOnlyList<string> ExtractedResources = new[]
        {
            "Grain", "Vegetables", "Cotton", "Livestock", "Fish", "Wood", "Oil", "Ore", "Coal", "Stone",
        };

        public static readonly IReadOnlyList<string> SoldResources = new[]
        {
            "ConvenienceFood", "Food", "Beverages", "Meals", "Textiles", "Paper", "Furniture", "Electronics",
            "Vehicles", "Petrochemicals", "Plastics", "Chemicals", "Pharmaceuticals", "Lodging", "Entertainment",
            "Recreation",
        };

        public static readonly IReadOnlyList<string> OfficeResources = new[]
        {
            "Software", "Telecom", "Financial", "Media",
        };

        static readonly IReadOnlyList<CatalogueItem> s_Items = Build();
        static readonly IReadOnlyDictionary<string, CatalogueItem> s_ByKey = s_Items.ToDictionary(item => item.Key);

        public static IReadOnlyList<CatalogueItem> Items => s_Items;

        public static IEnumerable<CatalogueItem> ItemsIn(Category category)
        {
            return s_Items.Where(item => item.Category == category);
        }

        public static string KeyOf(Category category, string name)
        {
            return category.ToString().ToLowerInvariant() + "." + name;
        }

        public static CatalogueItem Find(string key)
        {
            CatalogueItem item;
            return key != null && s_ByKey.TryGetValue(key, out item) ? item : null;
        }

        public static bool Contains(string key)
        {
            return Find(key) != null;
        }

        public static bool IsProcessed(string resource)
        {
            return ProcessedResources.Contains(resource);
        }

        public static bool IsExtracted(string resource)
        {
            return ExtractedResources.Contains(resource);
        }

        public static bool IsSold(string resource)
        {
            return SoldResources.Contains(resource);
        }

        public static bool IsOffice(string resource)
        {
            return OfficeResources.Contains(resource);
        }

        static IReadOnlyList<CatalogueItem> Build()
        {
            var items = new List<CatalogueItem>();
            Add(items, Category.Industry, ProcessedResources);
            Add(items, Category.Industry, ExtractedResources);
            items.Add(new CatalogueItem(Category.Industry, CompanyClassifier.WarehousesName));
            Add(items, Category.Commerce, SoldResources);
            Add(items, Category.Office, OfficeResources);
            Add(items, Category.Services, ServiceRules.Ordered.Select(rule => rule.Name));
            items.Add(new CatalogueItem(Category.Services, ServiceRules.OtherName));
            return items;
        }

        static void Add(List<CatalogueItem> items, Category category, IEnumerable<string> names)
        {
            items.AddRange(names.Select(name => new CatalogueItem(category, name)));
        }
    }
}
