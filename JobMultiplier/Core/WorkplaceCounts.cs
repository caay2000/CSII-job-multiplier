namespace JobMultiplier.Core
{
    public struct WorkplaceCounts
    {
        public int Buildings;
        public int GameMax;
        public int Current;
        public int Occupied;
        public int Outside;
        public WorkplaceSlots Slots;
        public bool IsFixed;
        public int? ScaledMax;
    }
}
