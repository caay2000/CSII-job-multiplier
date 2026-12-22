using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class CompanyClassifierTests
    {
        [Fact]
        public void CommerceCompanySellsIntoCommerceItem()
        {
            var facts = new CompanyFacts(true, false, false, "Food");
            Assert.Equal("commerce.Food", CompanyClassifier.Classify(facts));
        }

        [Fact]
        public void CommerceCompanyWithUnknownResourceIsUnclassified()
        {
            Assert.Null(CompanyClassifier.Classify(new CompanyFacts(true, false, false, "Grain")));
        }

        [Fact]
        public void StorageCompaniesGoToWarehouses()
        {
            Assert.Equal("industry.Warehouses", CompanyClassifier.Classify(new CompanyFacts(false, true, false, "Grain")));
        }

        [Fact]
        public void OfficeResourcesGoToOffices()
        {
            Assert.Equal("office.Software", CompanyClassifier.Classify(new CompanyFacts(false, false, false, "Software")));
        }

        [Fact]
        public void ExtractorsGoToRawMaterials()
        {
            Assert.Equal("industry.Ore", CompanyClassifier.Classify(new CompanyFacts(false, false, true, "Ore")));
        }

        [Fact]
        public void ProcessingCompaniesGoToProcessedItems()
        {
            Assert.Equal("industry.Steel", CompanyClassifier.Classify(new CompanyFacts(false, false, false, "Steel")));
        }

        [Fact]
        public void ExtractorWithProcessedResourceIsUnclassified()
        {
            Assert.Null(CompanyClassifier.Classify(new CompanyFacts(false, false, true, "Steel")));
        }

        [Fact]
        public void ProcessingCompanyWithRawResourceIsUnclassified()
        {
            Assert.Null(CompanyClassifier.Classify(new CompanyFacts(false, false, false, "Grain")));
        }

        [Fact]
        public void UnknownResourceIsUnclassified()
        {
            Assert.Null(CompanyClassifier.Classify(new CompanyFacts(false, false, false, "")));
        }
    }
}
