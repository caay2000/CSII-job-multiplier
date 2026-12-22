using Unity.Entities;

namespace JobMultiplier.Systems
{
    public struct CompanyOutlier
    {
        public CompanyOutlier(Entity prefab, int current, int cap, int level)
        {
            Prefab = prefab;
            Current = current;
            Cap = cap;
            Level = level;
        }

        public Entity Prefab { get; }

        public int Current { get; }

        public int Cap { get; }

        public int Level { get; }
    }
}
