using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class WorkplacePreviewTests
    {
        static WorkplaceReading Company(int gameMax, int current, bool isFixed = false)
        {
            return new WorkplaceReading("industry.Food", WorkplaceKind.Company, new WorkplaceCounts { Buildings = 1, GameMax = gameMax, Current = current, IsFixed = isFixed });
        }

        static WorkplaceReading Service(int gameMax, int current)
        {
            return new WorkplaceReading("services.Other", WorkplaceKind.Service, new WorkplaceCounts { Buildings = 1, GameMax = gameMax, Current = current });
        }

        [Fact]
        public void NeutralFactorLeavesTheCurrentValueUntouched()
        {
            PreviewFigures company = WorkplacePreview.Of(Company(30, 12), 100);
            Assert.Equal(12, company.Multiplied);
            Assert.Equal(12, company.Total);
            Assert.Equal(7, WorkplacePreview.Of(Service(9, 7), 100).Total);
        }

        [Fact]
        public void CompanyTargetIsGameMaxTimesFactor()
        {
            PreviewFigures preview = WorkplacePreview.Of(Company(30, 12), 105);
            Assert.Equal(32, preview.Multiplied);
            Assert.Equal(0, preview.Fixed);
        }

        [Fact]
        public void ServiceTargetIsGameMaxTimesFactorNotCurrent()
        {
            PreviewFigures preview = WorkplacePreview.Of(Service(9, 3), 50);
            Assert.Equal(5, preview.Total);
        }

        [Fact]
        public void ZeroBaseStaysZero()
        {
            Assert.Equal(0, WorkplacePreview.Of(Service(0, 0), 200).Total);
        }

        [Fact]
        public void FixedCompanyKeepsItsWorkersAndIsNotMultiplied()
        {
            PreviewFigures preview = WorkplacePreview.Of(Company(30, 16, isFixed: true), 300);
            Assert.Equal(0, preview.Multiplied);
            Assert.Equal(16, preview.Fixed);
            Assert.Equal(16, preview.Total);
        }

        [Fact]
        public void CompanyWithoutGameMaxKeepsItsCurrentWorkers()
        {
            Assert.Equal(7, WorkplacePreview.Of(Company(0, 7), 200).Total);
        }
    }
}
