namespace JobMultiplier.Core
{
    public sealed class CompanyFacts
    {
        public CompanyFacts(bool commerce, bool storage, bool extractor, string resource)
        {
            Commerce = commerce;
            Storage = storage;
            Extractor = extractor;
            Resource = resource;
        }

        public bool Commerce { get; }

        public bool Storage { get; }

        public bool Extractor { get; }

        public string Resource { get; }
    }
}
