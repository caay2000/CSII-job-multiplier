using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class ServiceWriteRuleTests
    {
        [Fact]
        public void NeutralAndNeverScaledIsNotWritten()
        {
            Assert.False(ServiceFactors.NeedsWrite(FactorRules.Neutral, false));
        }

        [Fact]
        public void ScaledNowOrBeforeIsWritten()
        {
            Assert.True(ServiceFactors.NeedsWrite(150, false));
            Assert.True(ServiceFactors.NeedsWrite(FactorRules.Neutral, true));
        }

        [Fact]
        public void WaterStationNamesAreRecognised()
        {
            Assert.True(WaterStations.IsNamed("AstoriaFerryTerminal"));
            Assert.True(WaterStations.IsNamed("ContainerYard02"));
            Assert.False(WaterStations.IsNamed("BusStop01"));
        }
    }
}
