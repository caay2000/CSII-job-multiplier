using Game.Prefabs;
using Game.SceneFlow;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public static class EfficiencyGrace
    {
        public static short Read(World world, EntityQuery parameters)
        {
            BuildingEfficiencyParametersPrefab prefab;
            if (!world.GetOrCreateSystemManaged<PrefabSystem>().TryGetSingletonPrefab(parameters, out prefab))
            {
                return 0;
            }
            return prefab.m_ServiceBuildingEfficiencyGracePeriod;
        }
    }
}
