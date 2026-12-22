using Game.Prefabs;

namespace JobMultiplier.Systems
{
    public struct WorkplaceFacts
    {
        public int GameMax;
        public int Current;
        public bool IsFixed;
        public WorkplaceData? Data;
        public int BuildingLevel;
    }
}
