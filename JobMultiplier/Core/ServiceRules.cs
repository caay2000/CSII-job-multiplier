using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public static class ServiceRules
    {
        public const string OtherName = "Other";

        public static readonly IReadOnlyList<ServiceRule> Ordered = new[]
        {
            new ServiceRule("Elementary", "Education:1"),
            new ServiceRule("HighSchool", "Education:2"),
            new ServiceRule("College", "Education:3"),
            new ServiceRule("University", "Education:4"),
            new ServiceRule("Research", "Research"),
            new ServiceRule("Healthcare", "Healthcare"),
            new ServiceRule("Deathcare", "Deathcare"),
            new ServiceRule("Police", "Police"),
            new ServiceRule("Prison", "Prison"),
            new ServiceRule("Administration", "Administration"),
            new ServiceRule("Welfare", "Welfare"),
            new ServiceRule("Fire", "Fire"),
            new ServiceRule("Disaster", "Disaster"),
            new ServiceRule("Garbage", "Garbage"),
            new ServiceRule("Power", "Power"),
            new ServiceRule("Water", "Water"),
            new ServiceRule("RoadMaintenance", "Maintenance:Road"),
            new ServiceRule("Post", "Post"),
            new ServiceRule("Telecoms", "Telecoms"),
            new ServiceRule("Bus", "Transport:Bus"),
            new ServiceRule("Tram", "Transport:Tram"),
            new ServiceRule("Subway", "Transport:Subway"),
            new ServiceRule("Train", "Transport:Train"),
            new ServiceRule("Ship", "Transport:Ship", "Transport:Ferry"),
            new ServiceRule("Air", "Transport:Airplane", "Transport:Helicopter"),
            new ServiceRule("Parking", "Parking"),
            new ServiceRule("Parks", "Park", "Maintenance:Park"),
        };
    }
}
