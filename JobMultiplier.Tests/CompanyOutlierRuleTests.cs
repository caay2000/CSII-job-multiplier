using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class CompanyOutlierRuleTests
    {
        [Theory]
        [InlineData(25, 20, true)]
        [InlineData(20, 20, false)]
        [InlineData(6, 0, true)]
        [InlineData(5, 0, false)]
        [InlineData(5, 4, false)]
        public void CurrentAboveMaxOfFiveAndCapIsAnOutlier(int current, int cap, bool expected)
        {
            Assert.Equal(expected, CompanyOutlierRule.IsOutlier(current, cap));
        }
    }
}
