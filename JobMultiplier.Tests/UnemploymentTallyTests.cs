using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class UnemploymentTallyTests
    {
        [Theory]
        [InlineData(0, false)]
        [InlineData(1, false)]
        [InlineData(2, true)]
        [InlineData(3, true)]
        [InlineData(4, true)]
        public void EducatedStartsAtLevelTwo(int level, bool educated)
        {
            Assert.Equal(educated, EducationBands.IsEducated(level));
        }

        [Fact]
        public void AddSplitsByEducation()
        {
            var tally = new UnemploymentTally();
            tally.Add(0);
            tally.Add(1);
            tally.Add(4);
            Assert.Equal(2, tally.Uneducated);
            Assert.Equal(1, tally.Educated);
            Assert.Equal(3, tally.Total);
        }
    }
}
