using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class PendingServiceFactorsTests
    {
        [Fact]
        public void ServiceEditsAreServiceChangesOnly()
        {
            var pending = new PendingFactors();
            pending.Begin(new FactorTable());
            pending.SetItem("services.Police", 150);
            Assert.True(pending.HasServiceChanges);
            Assert.False(pending.HasCompanyChanges);
        }

        [Fact]
        public void CommittedMakesTheServiceChangeDisappear()
        {
            var pending = new PendingFactors();
            pending.Begin(new FactorTable());
            pending.SetItem("services.Police", 150);
            var applied = new FactorTable();
            applied.CopyServicesFrom(pending.Table);
            pending.Committed(applied);
            Assert.False(pending.HasServiceChanges);
        }

        [Fact]
        public void CompanyEditsStayPendingAfterCommit()
        {
            var pending = new PendingFactors();
            pending.Begin(new FactorTable());
            pending.SetItem("industry.Food", 150);
            var applied = new FactorTable();
            applied.CopyServicesFrom(pending.Table);
            pending.Committed(applied);
            Assert.False(pending.HasServiceChanges);
            Assert.True(pending.HasCompanyChanges);
        }
    }
}
