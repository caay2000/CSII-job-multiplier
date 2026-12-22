using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class WorkplaceSplitTests
    {
        static WorkplaceCounts Whole()
        {
            return new WorkplaceCounts { Buildings = 1, GameMax = 20, Current = 20, Occupied = 10, Outside = 4, Slots = new WorkplaceSlots(jobs => new[] { jobs, 0, 0, 0, 0 }, new[] { 6, 0, 0, 0, 0 }) };
        }

        [Fact]
        public void TakenPartIsProportionalAndKeptPlusTakenIsWhole()
        {
            WorkplaceSplit split = WorkplaceSplit.Take(Whole(), 5);
            Assert.Equal(15, split.Kept.GameMax);
            Assert.Equal(5, split.Taken.GameMax);
            Assert.Equal(5, split.Taken.Current);
            Assert.Equal(2, split.Taken.Occupied);
            Assert.Equal(8, split.Kept.Occupied);
            Assert.Equal(1, split.Taken.Outside);
            Assert.Equal(15, split.Kept.Current);
            Assert.Equal(10, split.Kept.Occupied + split.Taken.Occupied);
            Assert.Equal(4, split.Kept.Outside + split.Taken.Outside);
            Assert.Equal(11, split.Kept.Slots.FreeUneducated(15));
            Assert.Equal(4, split.Taken.Slots.FreeUneducated(5));
        }

        [Fact]
        public void TakenBuildingCountIsZeroAndKeptKeepsTheBuilding()
        {
            WorkplaceSplit split = WorkplaceSplit.Take(Whole(), 5);
            Assert.Equal(1, split.Kept.Buildings);
            Assert.Equal(0, split.Taken.Buildings);
        }

        [Fact]
        public void NoGameMaxMeansNothingIsSplit()
        {
            var whole = new WorkplaceCounts { Buildings = 1, GameMax = 0, Current = 3, Occupied = 3 };
            WorkplaceSplit split = WorkplaceSplit.Take(whole, 5);
            Assert.Equal(0, split.Taken.GameMax);
            Assert.Equal(whole.Current, split.Kept.Current);
        }

        [Fact]
        public void TakingMoreThanTheMaxIsClampedAndNeverNegative()
        {
            WorkplaceSplit split = WorkplaceSplit.Take(Whole(), 500);
            Assert.Equal(0, split.Kept.GameMax);
            Assert.Equal(20, split.Taken.GameMax);
            Assert.True(split.Kept.Occupied >= 0 && split.Kept.Current >= 0 && split.Kept.Outside >= 0);
            Assert.True(split.Taken.Occupied >= 0 && split.Taken.Current >= 0 && split.Taken.Outside >= 0);
        }
    }
}
