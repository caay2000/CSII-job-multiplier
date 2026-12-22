using System;
using Colossal.Serialization.Entities;
using Game;
using Game.Buildings;
using Game.Common;
using Game.Companies;
using Game.Prefabs;
using Game.SceneFlow;
using Game.Tools;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public partial class ServiceMultiplierSystem : GameSystemBase
    {
        EntityQuery m_BuildingPrefabs;
        EntityQuery m_UpgradePrefabs;
        EntityQuery m_Services;
        EntityQuery m_EfficiencyParameters;
        bool m_Requested;

        public static bool Blocked => ModCompatibility.IsRealisticWorkplacesLoaded();

        public void Request()
        {
            m_Requested = true;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            m_BuildingPrefabs = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<PrefabData>(), ComponentType.ReadOnly<WorkplaceData>(), ComponentType.ReadOnly<ServiceUpkeepData>() },
                None = new[] { ComponentType.ReadOnly<ServiceUpgradeData>() }
            });
            m_UpgradePrefabs = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<PrefabData>(), ComponentType.ReadOnly<WorkplaceData>(), ComponentType.ReadOnly<ServiceUpgradeData>() }
            });
            m_Services = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Game.City.CityServiceUpkeep>(), ComponentType.ReadOnly<PrefabRef>() },
                None = new[] { ComponentType.ReadOnly<Deleted>(), ComponentType.ReadOnly<Game.Tools.Temp>() }
            });
            m_EfficiencyParameters = GetEntityQuery(ComponentType.ReadOnly<BuildingEfficiencyParameterData>());
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            if (mode == GameMode.Game)
            {
                Apply("on load");
            }
        }

        protected override void OnUpdate()
        {
            if (m_Requested)
            {
                Apply("after a change");
            }
        }

        void Apply(string reason)
        {
            m_Requested = false;
            if (Blocked)
            {
                Mod.Log.Warn("Realistic Workplaces and Households is loaded: Job Multiplier writes nothing to the city");
                return;
            }
            try
            {
                CompleteDependency();
                PrefabSystem prefabs = World.GetOrCreateSystemManaged<PrefabSystem>();
                var classifier = new ServiceClassifier(ServiceRules.Ordered);
                var authored = new AuthoredPrefabs(Mod.Authored, prefabs, EntityManager);
                var pass = new ServicePrefabPass(EntityManager, prefabs, classifier, authored, new UpgradeTargets(EntityManager, prefabs, classifier));
                PassResult prefabResult;
                using (NativeArray<Entity> buildings = m_BuildingPrefabs.ToEntityArray(Allocator.Temp))
                using (NativeArray<Entity> upgrades = m_UpgradePrefabs.ToEntityArray(Allocator.Temp))
                {
                    prefabResult = pass.Rewrite(buildings, upgrades, Mod.Factors);
                }
                var lookups = new ServiceLookups(
                    GetComponentLookup<PrefabRef>(true),
                    GetBufferLookup<InstalledUpgrade>(true),
                    GetComponentLookup<Deleted>(true),
                    GetComponentLookup<WorkplaceData>(true),
                    GetComponentLookup<SchoolData>(true),
                    GetBufferLookup<Game.Buildings.Student>(true),
                    GetComponentLookup<SpawnableBuildingData>(true));
                PassResult buildingResult;
                using (NativeArray<Entity> services = m_Services.ToEntityArray(Allocator.Temp))
                {
                    buildingResult = new ServiceBuildingPass(EntityManager, lookups, authored).Rewrite(services, GracePeriod());
                }
                Mod.Log.Info($"Service multiplier applied {reason}: prefabs changed {prefabResult.Changed}, upgrade prefabs treated {prefabResult.Upgrades}, buildings changed {buildingResult.Changed}, skipped {prefabResult.Skipped + buildingResult.Skipped}, services category {Mod.Factors.CategoryFactor(Category.Services)}%");
            }
            catch (Exception e)
            {
                Mod.Log.Error(e, "Service multiplier could not be applied");
            }
        }

        short GracePeriod()
        {
            BuildingEfficiencyParametersPrefab parameters;
            if (!World.GetOrCreateSystemManaged<PrefabSystem>().TryGetSingletonPrefab(m_EfficiencyParameters, out parameters))
            {
                return 0;
            }
            return parameters.m_ServiceBuildingEfficiencyGracePeriod;
        }
    }
}
