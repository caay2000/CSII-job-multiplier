using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class StatisticsBuilderTests
    {
        static WorkplaceReading Service(string key, int gameMax, int current, int occupied)
        {
            return new WorkplaceReading(key, WorkplaceKind.Service, new WorkplaceCounts { Buildings = 1, GameMax = gameMax, Current = current, Occupied = occupied });
        }

        static WorkplaceReading Fixed(string key, int current, int occupied)
        {
            return new WorkplaceReading(key, WorkplaceKind.Company, new WorkplaceCounts { Buildings = 1, GameMax = 40, Current = current, Occupied = occupied, IsFixed = true });
        }

        [Fact]
        public void DefaultFactorsLeaveTotalsEqualToCurrent()
        {
            var report = StatisticsBuilder.Build(new[] { ClassificationReportTests.Company("industry.Food", 30, 12, 10, 2) }, new FactorTable(), 0, new UnemploymentTally());
            Assert.Equal(12, report.Items.Get("industry.Food").Total);
            Assert.Equal(12, report.City.JobsBefore);
            Assert.Equal(12, report.City.JobsAfter);
        }

        [Fact]
        public void CategoryFactorAppliesToCompaniesFromGameMax()
        {
            var factors = new FactorTable();
            factors.SetCategoryFactor(Category.Industry, 150);
            var report = StatisticsBuilder.Build(new[] { ClassificationReportTests.Company("industry.Food", 30, 12, 10, 2) }, factors, 0, new UnemploymentTally());
            Assert.Equal(45, report.Items.Get("industry.Food").Multiplied);
            Assert.Equal(12, report.City.JobsBefore);
            Assert.Equal(45, report.City.JobsAfter);
        }

        [Fact]
        public void ItemFactorOverridesCategoryForServices()
        {
            var factors = new FactorTable();
            factors.SetCategoryFactor(Category.Services, 200);
            factors.SetItemFactor("services.Other", 50);
            var report = StatisticsBuilder.Build(new[] { Service("services.Other", 9, 9, 3) }, factors, 0, new UnemploymentTally());
            Assert.Equal(5, report.Items.Get("services.Other").Total);
            Assert.Equal(9, report.Items.Get("services.Other").Current);
        }

        [Fact]
        public void FixedCompanyIsNotMultipliedButCounted()
        {
            var factors = new FactorTable();
            factors.SetCategoryFactor(Category.Industry, 200);
            var report = StatisticsBuilder.Build(new[] { Fixed("industry.Food", 20, 15) }, factors, 0, new UnemploymentTally());
            ItemFigures figures = report.Items.Get("industry.Food");
            Assert.Equal(0, figures.Multiplied);
            Assert.Equal(20, figures.Fixed);
            Assert.Equal(20, figures.Total);
            Assert.Equal(20, report.City.JobsAfter);
        }

        [Fact]
        public void VacanciesAreJobsMinusOccupiedPerBuildingAndSplitByEducation()
        {
            var first = new WorkplaceReading("industry.Food", WorkplaceKind.Company, new WorkplaceCounts { Buildings = 1, GameMax = 30, Current = 30, Occupied = 20, Slots = new WorkplaceSlots(jobs => new[] { 20, 0, 0, 0, 0 }, new[] { 14, 0, 0, 6, 0 }) });
            var second = new WorkplaceReading("services.Other", WorkplaceKind.Service, new WorkplaceCounts { Buildings = 1, GameMax = 10, Current = 10, Occupied = 3, Slots = new WorkplaceSlots(jobs => new[] { 3, 0, 0, 0, 0 }, new[] { 2, 0, 0, 1, 0 }) });
            var report = StatisticsBuilder.Build(new[] { first, second }, new FactorTable(), 0, new UnemploymentTally());
            Assert.Equal(17, report.City.VacanciesBefore);
            Assert.Equal(7, report.City.VacanciesUneducated);
            Assert.Equal(10, report.City.VacanciesEducated);
            Assert.Equal(17, report.City.VacanciesAfter);
        }

        [Fact]
        public void ServicesCategoryScopeUsesTheCategoryFactor()
        {
            var factors = new FactorTable();
            factors.SetCategoryFactor(Category.Services, 200);
            factors.SetItemFactor("services.Other", 50);
            var shared = new WorkplaceReading("services.Other", WorkplaceKind.Service, new WorkplaceCounts { Buildings = 0, GameMax = 10, Current = 10 }, FactorScope.ServicesCategory);
            var report = StatisticsBuilder.Build(new[] { shared }, factors, 0, new UnemploymentTally());
            Assert.Equal(20, report.Items.Get("services.Other").Total);
        }

        [Fact]
        public void UnemploymentComesFromTheHouseholdTotalAndTheEducationSplit()
        {
            var split = new UnemploymentTally();
            split.Add(0);
            split.Add(3);
            split.Add(4);
            var report = StatisticsBuilder.Build(new WorkplaceReading[0], new FactorTable(), 9, split);
            Assert.Equal(9, report.City.UnemployedTotal);
            Assert.Equal(1, report.City.UnemployedUneducated);
            Assert.Equal(2, report.City.UnemployedEducated);
        }
    }
}
