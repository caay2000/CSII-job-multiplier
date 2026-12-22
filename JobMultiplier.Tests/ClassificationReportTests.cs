using System.Collections.Generic;
using System.Linq;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class ClassificationReportTests
    {
        static readonly IReadOnlyList<string> s_None = new string[0];

        [Fact]
        public void TotalsAccumulatePerItem()
        {
            var totals = new ClassificationTotals();
            totals.Add("industry.Food", 10, 30);
            totals.Add("industry.Food", 5, 20);
            var tally = totals.Get("industry.Food");
            Assert.Equal(2, tally.Entities);
            Assert.Equal(15, tally.Current);
            Assert.Equal(50, tally.Cap);
        }

        [Fact]
        public void UnseenItemReadsAsEmpty()
        {
            var tally = new ClassificationTotals().Get("commerce.Food");
            Assert.Equal(0, tally.Entities);
            Assert.Equal(0, tally.Current);
            Assert.Equal(0, tally.Cap);
        }

        [Fact]
        public void UnknownItemIsRejected()
        {
            Assert.Throws<System.ArgumentException>(() => new ClassificationTotals().Add("industry.Gold", 1, 1));
        }

        [Fact]
        public void LinesCoverEveryCatalogueItemInOrder()
        {
            var lines = ClassificationReport.Lines(new ClassificationTotals(), s_None, s_None);
            Assert.Equal(JobCatalogue.Items.Count, lines.Count);
            Assert.Equal("industry.ConvenienceFood: entities=0 current=0 cap=0", lines[0]);
            Assert.StartsWith("services.Other:", lines[lines.Count - 1]);
        }

        [Fact]
        public void UnclassifiedNamesAreCountedAndSorted()
        {
            var services = new List<string> { "Bus Stop B", "Bus Stop A", "Bus Stop B" };
            var lines = ClassificationReport.Lines(new ClassificationTotals(), s_None, services);
            var tail = lines.Skip(JobCatalogue.Items.Count).ToList();
            Assert.Equal(new[] { "unclassified service: Bus Stop A x1", "unclassified service: Bus Stop B x2" }, tail);
        }

        [Fact]
        public void UnclassifiedCompaniesAreReported()
        {
            var lines = ClassificationReport.Lines(new ClassificationTotals(), new[] { "Gold" }, s_None);
            Assert.Equal("unclassified company: Gold x1", lines[lines.Count - 1]);
        }
    }
}
