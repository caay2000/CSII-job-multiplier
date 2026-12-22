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

        static WorkplaceReading WithSlots(int gameMax, int current, int occupied, WorkplaceSlots slots)
        {
            return new WorkplaceReading("industry.Food", WorkplaceKind.Company, new WorkplaceCounts { Buildings = 1, GameMax = gameMax, Current = current, Occupied = occupied, Slots = slots });
        }

        [Fact]
        public void NewJobsFillTheUneducatedSlotsTheGameHasForThem()
        {
            var city = new CityTotals();
            var reading = WithSlots(30, 10, 10, new WorkplaceSlots(jobs => new[] { jobs, 0, 0, 0, 0 }, new[] { 10, 0, 0, 0, 0 }));
            city.Add(reading, new PreviewFigures(20, 0));
            Assert.Equal(10, city.VacanciesAfter);
            Assert.Equal(10, city.VacanciesUneducatedAfter);
            Assert.Equal(0, city.VacanciesEducatedAfter);
        }

        [Fact]
        public void NewEducatedSlotsAreNotCountedAsUneducated()
        {
            var city = new CityTotals();
            var reading = WithSlots(30, 10, 4, new WorkplaceSlots(jobs => new[] { 0, 0, 0, jobs, 0 }, new[] { 0, 0, 0, 4, 0 }));
            city.Add(reading, new PreviewFigures(12, 0));
            Assert.Equal(8, city.VacanciesAfter);
            Assert.Equal(0, city.VacanciesUneducatedAfter);
            Assert.Equal(8, city.VacanciesEducatedAfter);
        }

        [Fact]
        public void SlotsSplitTheNewJobsByLevel()
        {
            var city = new CityTotals();
            var reading = WithSlots(30, 10, 4, new WorkplaceSlots(jobs => new[] { jobs / 2, 0, 0, jobs - jobs / 2, 0 }, new[] { 4, 0, 0, 0, 0 }));
            city.Add(reading, new PreviewFigures(12, 0));
            Assert.Equal(1, city.VacanciesUneducated);
            Assert.Equal(5, city.VacanciesEducated);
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
