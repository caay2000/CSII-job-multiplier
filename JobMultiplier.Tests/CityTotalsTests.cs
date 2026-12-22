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
