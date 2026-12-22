namespace JobMultiplier.Core
{
    public sealed class StatisticsReport
    {
        public StatisticsReport(ItemTotals items, CityTotals city)
        {
            Items = items;
            City = city;
        }

        public ItemTotals Items { get; }

        public CityTotals City { get; }
    }
}
