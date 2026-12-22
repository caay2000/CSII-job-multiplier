using Colossal.Serialization.Entities;
using Game;
using Game.Buildings;
using Game.Common;
using Game.Companies;
using Game.Prefabs;
using Game.SceneFlow;
using Game.Simulation;
using Game.Tools;
using JobMultiplier.Components;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public partial class CompanyMultiplierSystem : GameSystemBase
    {
        bool m_Ready;
        bool m_Requested;
        bool m_MapDirty = true;
        bool m_Blocked;
        int m_Grace;
        int m_MappedPrefabs;
        ComponentType? m_Override;
        EntityQuery m_Companies;
        EntityQuery m_Overridden;
        EntityQuery m_Baselines;
        EntityQuery m_OverriddenBaselines;
        EntityQuery m_CompanyPrefabs;
        EntityQuery m_EfficiencyParameters;
        EndFrameBarrier m_Barrier;
        NativeParallelHashMap<Entity, int> m_Factors;
        NativeArray<long> m_Stats;
        int m_Released;

        public static bool Blocked => ModCompatibility.IsRealisticWorkplacesLoaded();

        public void Request()
        {
            m_Requested = true;
            m_MapDirty = true;
        }

        public override int GetUpdateInterval(SystemUpdatePhase phase)
        {
            return 1;
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Barrier = World.GetOrCreateSystemManaged<EndFrameBarrier>();
            m_Factors = new NativeParallelHashMap<Entity, int>(0, Allocator.Persistent);
            m_Stats = new NativeArray<long>(CompanyPinJob.kStatCount, Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            CompleteDependency();
            m_Factors.Dispose();
            m_Stats.Dispose();
            base.OnDestroy();
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            if (mode == GameMode.Game)
            {
                Request();
            }
        }

        protected override void OnUpdate()
        {
            EnsureReady();
            if (m_MapDirty)
            {
                RebuildMap();
            }
            bool report = m_Requested;
            m_Requested = false;
            if (m_Blocked)
            {
                if (report)
                {
                    Mod.Log.Warn("Realistic Workplaces and Households is loaded: Job Multiplier writes nothing to the city");
                }
                return;
            }
            if (!report && m_Factors.Count() == 0 && m_Baselines.IsEmpty)
            {
                return;
            }
            ReleaseOverridden();
            Schedule();
            if (report)
            {
                Dependency.Complete();
                LogSummary();
            }
        }

        void EnsureReady()
        {
            if (m_Ready)
            {
                return;
            }
            m_Override = ChangeCompatibility.FindWorkplacesOverride();
            m_Companies = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadWrite<WorkProvider>(), ComponentType.ReadOnly<PropertyRenter>(), ComponentType.ReadOnly<PrefabRef>() },
                None = NoneFilter()
            });
            m_Baselines = GetEntityQuery(ComponentType.ReadOnly<CompanyBaseline>());
            m_CompanyPrefabs = GetEntityQuery(ComponentType.ReadOnly<PrefabData>(), ComponentType.ReadOnly<IndustrialProcessData>());
            m_EfficiencyParameters = GetEntityQuery(ComponentType.ReadOnly<BuildingEfficiencyParameterData>());
            if (m_Override.HasValue)
            {
                m_Overridden = GetEntityQuery(ComponentType.ReadOnly<WorkProvider>(), m_Override.Value);
                m_OverriddenBaselines = GetEntityQuery(ComponentType.ReadOnly<CompanyBaseline>(), m_Override.Value);
            }
            m_Ready = true;
        }

        ComponentType[] NoneFilter()
        {
            var none = new System.Collections.Generic.List<ComponentType> { ComponentType.ReadOnly<Deleted>(), ComponentType.ReadOnly<Temp>() };
            if (m_Override.HasValue)
            {
                none.Add(m_Override.Value);
            }
            return none.ToArray();
        }

        void RebuildMap()
        {
            CompleteDependency();
            m_Blocked = Blocked;
            m_Grace = EfficiencyGrace.Read(World, m_EfficiencyParameters);
            m_Factors.Clear();
            m_MappedPrefabs = 0;
            using (NativeArray<Entity> prefabs = m_CompanyPrefabs.ToEntityArray(Allocator.Temp))
            {
                foreach (Entity prefab in prefabs)
                {
                    string key = CompanyPrefabKeys.KeyOf(EntityManager, prefab);
                    if (key == null)
                    {
                        continue;
                    }
                    int factor = Mod.Factors.EffectiveFactor(key);
                    if (factor != FactorRules.Neutral)
                    {
                        m_Factors[prefab] = factor;
                        m_MappedPrefabs++;
                    }
                }
            }
            m_MapDirty = false;
        }

        void ReleaseOverridden()
        {
            m_Released = 0;
            if (!m_Override.HasValue || m_OverriddenBaselines.IsEmpty)
            {
                return;
            }
            CompleteDependency();
            m_Released = m_OverriddenBaselines.CalculateEntityCount();
            EntityManager.RemoveComponent<CompanyBaseline>(m_OverriddenBaselines);
        }

        void Schedule()
        {
            var zero = new ZeroStatsJob { m_Stats = m_Stats };
            Dependency = Unity.Jobs.IJobExtensions.Schedule(zero, Dependency);
            var job = new CompanyPinJob
            {
                m_EntityType = GetEntityTypeHandle(),
                m_WorkProviderType = GetComponentTypeHandle<WorkProvider>(false),
                m_PropertyRenterType = GetComponentTypeHandle<PropertyRenter>(true),
                m_PrefabRefType = GetComponentTypeHandle<PrefabRef>(true),
                m_Baselines = GetComponentLookup<CompanyBaseline>(true),
                m_Factors = m_Factors,
                m_PrefabRefs = GetComponentLookup<PrefabRef>(true),
                m_ServiceCompanyDatas = GetComponentLookup<ServiceCompanyData>(true),
                m_BuildingDatas = GetComponentLookup<BuildingData>(true),
                m_BuildingPropertyDatas = GetComponentLookup<BuildingPropertyData>(true),
                m_SpawnableBuildingDatas = GetComponentLookup<SpawnableBuildingData>(true),
                m_IndustrialProcessDatas = GetComponentLookup<IndustrialProcessData>(true),
                m_ExtractorCompanyDatas = GetComponentLookup<ExtractorCompanyData>(true),
                m_Attacheds = GetComponentLookup<Game.Objects.Attached>(true),
                m_SubAreaBufs = GetBufferLookup<Game.Areas.SubArea>(true),
                m_InstalledUpgrades = GetBufferLookup<InstalledUpgrade>(true),
                m_Lots = GetComponentLookup<Game.Areas.Lot>(true),
                m_Geometries = GetComponentLookup<Game.Areas.Geometry>(true),
                m_Commands = m_Barrier.CreateCommandBuffer().AsParallelWriter(),
                m_Stats = m_Stats,
                m_GracePeriod = (short)m_Grace
            };
            Dependency = job.Schedule(m_Companies, Dependency);
            m_Barrier.AddJobHandleForProducer(Dependency);
        }

        void LogSummary()
        {
            int overridden = m_Override.HasValue ? m_Overridden.CalculateEntityCount() : 0;
            Mod.Log.Info($"Company multiplier applied: companies {m_Stats[CompanyPinJob.kScanned] + overridden}, scanned {m_Stats[CompanyPinJob.kScanned]}, pinned {m_Stats[CompanyPinJob.kPinned]}, restored {m_Stats[CompanyPinJob.kRestored]}, overridden by Change Company {overridden}, released {m_Released}, total jobs before {m_Stats[CompanyPinJob.kJobsBefore]}, after {m_Stats[CompanyPinJob.kJobsAfter]}, prefabs with a factor {m_MappedPrefabs}");
        }
    }
}
