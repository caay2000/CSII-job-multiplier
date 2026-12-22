using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class ServiceClassifierTests
    {
        readonly ServiceClassifier m_Classifier = new ServiceClassifier(ServiceRules.Ordered);

        [Fact]
        public void SchoolLevelsMapToTheirElement()
        {
            Assert.Equal("services.Elementary", m_Classifier.Classify(new ServiceTags().Add("Education:1")));
            Assert.Equal("services.University", m_Classifier.Classify(new ServiceTags().Add("Education:4")));
        }

        [Fact]
        public void EarlierCatalogueEntryWinsWhenSeveralMatch()
        {
            var tags = new ServiceTags().Add("Transport:Bus").Add("Transport:Subway");
            Assert.Equal("services.Bus", m_Classifier.Classify(tags));
        }

        [Fact]
        public void AnyOfTheTagsIsEnoughForAnElement()
        {
            Assert.Equal("services.Air", m_Classifier.Classify(new ServiceTags().Add("Transport:Helicopter")));
            Assert.Equal("services.Ship", m_Classifier.Classify(new ServiceTags().Add("Transport:Ferry")));
        }

        [Fact]
        public void RoadAndParkMaintenanceDepotsGoToTheirElements()
        {
            Assert.Equal("services.RoadMaintenance", m_Classifier.Classify(new ServiceTags().Add("Maintenance:Road")));
            Assert.Equal("services.Parks", m_Classifier.Classify(new ServiceTags().Add("Maintenance:Park")));
        }

        [Fact]
        public void UnmatchedBuildingsFallBackToOther()
        {
            Assert.Equal("services.Other", m_Classifier.Classify(new ServiceTags()));
            Assert.Equal("services.Other", m_Classifier.Classify(new ServiceTags().Add("Transport:Taxi")));
            Assert.Equal("services.Other", m_Classifier.Classify(new ServiceTags().Add("Education:5")));
        }

        [Fact]
        public void EveryRuleResultExistsInTheCatalogue()
        {
            foreach (ServiceRule rule in ServiceRules.Ordered)
            {
                Assert.True(JobCatalogue.Contains(JobCatalogue.KeyOf(Category.Services, rule.Name)));
            }
        }
    }
}
