using System.Linq;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class CatalogueTests
    {
        [Fact]
        public void ItemCountsMatchTheMockupCatalogue()
        {
            Assert.Equal(18, JobCatalogue.ProcessedResources.Count);
            Assert.Equal(10, JobCatalogue.ExtractedResources.Count);
            Assert.Equal(16, JobCatalogue.SoldResources.Count);
            Assert.Equal(4, JobCatalogue.OfficeResources.Count);
            Assert.Equal(18 + 10 + 1, JobCatalogue.ItemsIn(Category.Industry).Count());
            Assert.Equal(16, JobCatalogue.ItemsIn(Category.Commerce).Count());
            Assert.Equal(4, JobCatalogue.ItemsIn(Category.Office).Count());
            Assert.Equal(28, JobCatalogue.ItemsIn(Category.Services).Count());
        }

        [Fact]
        public void KeysAreUniqueAcrossCategories()
        {
            var keys = JobCatalogue.Items.Select(item => item.Key).ToList();
            Assert.Equal(keys.Count, keys.Distinct().Count());
            Assert.Contains("commerce.Food", keys);
            Assert.Contains("industry.Food", keys);
        }

        [Fact]
        public void FindReturnsNullForUnknownKeys()
        {
            Assert.Null(JobCatalogue.Find("industry.Gold"));
            Assert.Null(JobCatalogue.Find(null));
            Assert.NotNull(JobCatalogue.Find("services.Other"));
        }

        [Fact]
        public void SoldAndOfficeSetsFollowTheSpec()
        {
            Assert.True(JobCatalogue.IsSold("Lodging"));
            Assert.False(JobCatalogue.IsSold("Grain"));
            Assert.True(JobCatalogue.IsOffice("Software"));
            Assert.False(JobCatalogue.IsOffice("Electronics"));
            Assert.True(JobCatalogue.IsExtracted("Ore"));
            Assert.True(JobCatalogue.IsProcessed("Pharmaceuticals"));
        }
    }
}
