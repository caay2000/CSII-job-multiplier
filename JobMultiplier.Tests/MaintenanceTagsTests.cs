using System.Linq;
using JobMultiplier.Core;
using Xunit;

namespace JobMultiplier.Tests
{
    public class MaintenanceTagsTests
    {
        const int kPark = 1;
        const int kRoad = 2;
        const int kSnow = 4;
        const int kVehicle = 8;

        [Fact]
        public void ParkFlagMapsToParkOnly()
        {
            Assert.Equal(new[] { "Maintenance:Park" }, MaintenanceTags.From(kPark).ToArray());
        }

        [Fact]
        public void RoadSnowAndVehicleAllMapToRoadMaintenance()
        {
            Assert.Equal(new[] { "Maintenance:Road" }, MaintenanceTags.From(kRoad).ToArray());
            Assert.Equal(new[] { "Maintenance:Road" }, MaintenanceTags.From(kSnow).ToArray());
            Assert.Equal(new[] { "Maintenance:Road" }, MaintenanceTags.From(kVehicle).ToArray());
        }

        [Fact]
        public void CombinedFlagsEmitOneTagPerKind()
        {
            var tags = MaintenanceTags.From(kPark | kRoad).ToArray();
            Assert.Equal(new[] { "Maintenance:Park", "Maintenance:Road" }, tags);
        }

        [Fact]
        public void CombinedFlagsReachBothElementsThroughTheClassifier()
        {
            var tags = new ServiceTags();
            foreach (string tag in MaintenanceTags.From(kPark | kRoad | kSnow))
            {
                tags.Add(tag);
            }
            var classifier = new ServiceClassifier(ServiceRules.Ordered);
            Assert.Equal("services.RoadMaintenance", classifier.Classify(tags));
            Assert.Equal("services.Parks", classifier.Classify(new ServiceTags().Add("Maintenance:Park")));
        }

        [Fact]
        public void NoFlagsAndUnknownBitsEmitNothing()
        {
            Assert.Empty(MaintenanceTags.From(0));
            Assert.Empty(MaintenanceTags.From(16));
        }
    }
}
