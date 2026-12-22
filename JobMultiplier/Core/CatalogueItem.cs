namespace JobMultiplier.Core
{
    public sealed class CatalogueItem
    {
        public CatalogueItem(Category category, string name)
        {
            Category = category;
            Name = name;
            Key = category.ToString().ToLowerInvariant() + "." + name;
        }

        public Category Category { get; }

        public string Name { get; }

        public string Key { get; }
    }
}
