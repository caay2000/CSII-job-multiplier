using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class RealisticWorkplacesTests
    {
        [Theory]
        [InlineData("RealisticWorkplacesAndHouseholds")]
        [InlineData("Realistic Workplaces and Households")]
        [InlineData("caay.RealisticWorkplaces")]
        public void RecognisesTheModUnderItsNames(string name)
        {
            Assert.True(RealisticWorkplaces.Matches(name));
        }

        [Theory]
        [InlineData("JobMultiplier")]
        [InlineData("SimpleTransport")]
        [InlineData("")]
        [InlineData(null)]
        public void IgnoresOtherMods(string name)
        {
            Assert.False(RealisticWorkplaces.Matches(name));
        }
    }
}
