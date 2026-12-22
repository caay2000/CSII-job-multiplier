using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class FactorRulesTests
    {
        [Theory]
        [InlineData(100, 100)]
        [InlineData(103, 105)]
        [InlineData(102, 100)]
        [InlineData(23, 25)]
        [InlineData(37, 35)]
        [InlineData(38, 40)]
        [InlineData(22, 25)]
        [InlineData(-40, 25)]
        [InlineData(24, 25)]
        [InlineData(1000, 500)]
        [InlineData(497, 495)]
        [InlineData(498, 500)]
        public void NormalizeRoundsToStepAndClamps(int input, int expected)
        {
            Assert.Equal(expected, FactorRules.Normalize(input));
        }

        [Fact]
        public void NeutralIsNotChangedByNormalize()
        {
            Assert.Equal(FactorRules.Neutral, FactorRules.Normalize(FactorRules.Neutral));
        }
    }
}
