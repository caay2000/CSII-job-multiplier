using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class CityTotalsTests
    {
        [Fact]
        public void VacanciesAfterNeverGoBelowZero()
        {
            var city = new CityTotals();
            var reading = ClassificationReportTests.Company("industry.Food", 10, 10, 14, 0);
            city.Add(reading, new PreviewFigures(10, 0));
            Assert.Equal(0, city.VacanciesAfter);
        }

        [Fact]
        public void NewJobsAfterAFactorCountAsUneducatedVacancies()
        {
            var city = new CityTotals();
            var reading = ClassificationReportTests.Company("industry.Food", 30, 10, 10, 0);
            city.Add(reading, new PreviewFigures(20, 0));
            Assert.Equal(10, city.VacanciesAfter);
            Assert.Equal(10, city.VacanciesUneducatedAfter);
            Assert.Equal(0, city.VacanciesEducatedAfter);
        }

        [Fact]
        public void ExtraSlotsAreTheOnlyUneducatedOnesAddedAfterAFactor()
        {
            var city = new CityTotals();
            var reading = ClassificationReportTests.Company("industry.Food", 30, 10, 4, 0);
            city.Add(reading, new PreviewFigures(12, 0));
            Assert.Equal(8, city.VacanciesAfter);
            Assert.Equal(2, city.VacanciesUneducatedAfter);
            Assert.Equal(6, city.VacanciesEducatedAfter);
        }

        [Fact]
        public void UnemploymentSplitIsTakenFromTheTally()
        {
            var tally = new UnemploymentTally();
            tally.Add(1);
            tally.Add(2);
            var city = new CityTotals();
            city.SetUnemployment(5, tally);
            Assert.Equal(5, city.UnemployedTotal);
            Assert.Equal(1, city.UnemployedUneducated);
            Assert.Equal(1, city.UnemployedEducated);
        }
    }
}
