using System.Collections.Generic;
using System.Linq;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class ClassificationReportTests
    {
        static readonly IReadOnlyList<string> s_None = new string[0];

        static StatisticsReport Empty()
        {
            return StatisticsBuilder.Build(new WorkplaceReading[0], new FactorTable(), 0, new UnemploymentTally());
        }

        [Fact]
        public void LinesCoverEveryCatalogueItemThenCity()
        {
            var lines = ClassificationReport.Lines(Empty(), s_None, s_None);
            Assert.Equal(JobCatalogue.Items.Count + 3, lines.Count);
            Assert.Equal("industry.ConvenienceFood: buildings=0 gameMax=0 current=0 occupied=0 outside=0 fixed=0 multiplied=0 total=0", lines[0]);
            Assert.StartsWith("city: ", lines[JobCatalogue.Items.Count]);
        }

        [Fact]
        public void ItemLineCarriesEveryColumn()
        {
            var report = StatisticsBuilder.Build(new[] { Company("industry.Food", 30, 12, 10, 2) }, new FactorTable(), 0, new UnemploymentTally());
            var lines = ClassificationReport.Lines(report, s_None, s_None);
            int index = JobCatalogue.Items.ToList().FindIndex(item => item.Key == "industry.Food");
            Assert.Equal("industry.Food: buildings=1 gameMax=30 current=12 occupied=10 outside=2 fixed=0 multiplied=12 total=12", lines[index]);
        }

        [Fact]
        public void UnclassifiedNamesAreCountedAndSorted()
        {
            var services = new List<string> { "Bus Stop B", "Bus Stop A", "Bus Stop B" };
            var lines = ClassificationReport.Lines(Empty(), s_None, services);
            var tail = lines.Skip(JobCatalogue.Items.Count + 3).ToList();
            Assert.Equal(new[] { "unclassified service: Bus Stop A x1", "unclassified service: Bus Stop B x2" }, tail);
        }

        [Fact]
        public void UnclassifiedCompaniesAreReported()
        {
            var lines = ClassificationReport.Lines(Empty(), new[] { "Gold" }, s_None);
            Assert.Equal("unclassified company: Gold x1", lines[lines.Count - 1]);
        }

        internal static WorkplaceReading Company(string key, int gameMax, int current, int occupied, int outside)
        {
            return new WorkplaceReading(key, WorkplaceKind.Company, new WorkplaceCounts { Buildings = 1, GameMax = gameMax, Current = current, Occupied = occupied, Outside = outside });
        }
    }
}
