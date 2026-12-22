namespace JobMultiplier.Core
{
    public static class CompanyClassifier
    {
        public const string WarehousesName = "Warehouses";

        public static string Classify(CompanyFacts facts)
        {
            if (facts.Commerce)
            {
                return JobCatalogue.IsSold(facts.Resource) ? JobCatalogue.KeyOf(Category.Commerce, facts.Resource) : null;
            }
            if (facts.Storage)
            {
                return JobCatalogue.KeyOf(Category.Industry, WarehousesName);
            }
            if (JobCatalogue.IsOffice(facts.Resource))
            {
                return JobCatalogue.KeyOf(Category.Office, facts.Resource);
            }
            if (facts.Extractor)
            {
                return JobCatalogue.IsExtracted(facts.Resource) ? JobCatalogue.KeyOf(Category.Industry, facts.Resource) : null;
            }
            return JobCatalogue.IsProcessed(facts.Resource) ? JobCatalogue.KeyOf(Category.Industry, facts.Resource) : null;
        }
    }
}
