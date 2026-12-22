using System.Collections.Generic;
using System.Diagnostics;
using Colossal.Serialization.Entities;
using Game;
using Game.Areas;
using Game.Buildings;
using Game.Common;
using Game.Companies;
using Game.Objects;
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
        bool m_Scheduled;
        int m_Grace;
        int m_MappedPrefabs;
        int m_Released;
        ComponentType? m_Override;
        EntityQuery m_Framed;
        EntityQuery m_Unframed;
        EntityQuery m_Changed;
        EntityQuery m_Overridden;
        EntityQuery m_Baselines;
        EntityQuery m_OverriddenBaselines;
        EntityQuery m_CompanyPrefabs;
        EntityQuery m_EfficiencyParameters;
        SimulationSystem m_Simulation;
        NativeParallelHashMap<Entity, int> m_Factors;
        NativeArray<long> m_Stats;
        NativeList<BaselineChange> m_Changes;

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
            m_Simulation = World.GetOrCreateSystemManaged<SimulationSystem>();
            m_Factors = new NativeParallelHashMap<Entity, int>(0, Allocator.Persistent);
            m_Stats = new NativeArray<long>(CompanyPinJob.kStatCount, Allocator.Persistent);
            m_Changes = new NativeList<BaselineChange>(Allocator.Persistent);
        }

        protected override void OnDestroy()
        {
            CompleteDependency();
            m_Factors.Dispose();
            m_Stats.Dispose();
            m_Changes.Dispose();
            base.OnDestroy();
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);
            ResetPending();
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            if (mode == GameMode.Game)
            {
                ResetPending();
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
            if (m_Scheduled)
            {
                CompleteDependency();
                m_Scheduled = false;
                ApplyChanges();
            }
            if (!report && m_Factors.Count() == 0 && m_Baselines.IsEmpty)
            {
                return;
            }
            ReleaseOverridden();
            if (report)
            {
                var watch = Stopwatch.StartNew();
                Schedule(true);
                Dependency.Complete();
                ApplyChanges();
                long jobsBefore = m_Stats[CompanyPinJob.kJobsBefore];
                Schedule(true);
                Dependency.Complete();
                ApplyChanges();
                watch.Stop();
                LogSummary(jobsBefore, watch.Elapsed.TotalMilliseconds);
                return;
            }
            Schedule(false);
            m_Scheduled = true;
        }

        void EnsureReady()
        {
            if (m_Ready)
            {
                return;
            }
            m_Override = ChangeCompatibility.FindWorkplacesOverride();
            m_Framed = GetEntityQuery(Companies(new ComponentType[] { ComponentType.ReadOnly<UpdateFrame>() }, NoneFilter()));
            m_Unframed = GetEntityQuery(Companies(new ComponentType[0], NoneFilterWith(ComponentType.ReadOnly<UpdateFrame>())));
            m_Changed = GetEntityQuery(Companies(new ComponentType[0], NoneFilter()));
            m_Baselines = GetEntityQuery(ComponentType.ReadOnly<CompanyBaseline>());
            m_CompanyPrefabs = GetEntityQuery(ComponentType.ReadOnly<PrefabData>(), ComponentType.ReadOnly<IndustrialProcessData>());
            m_EfficiencyParameters = GetEntityQuery(ComponentType.ReadOnly<BuildingEfficiencyParameterData>());
            if (m_Override.HasValue)
            {
                m_Overridden = GetEntityQuery(ComponentType.ReadOnly<WorkProvider>(), ComponentType.ReadOnly<CompanyData>(), m_Override.Value);
                m_OverriddenBaselines = GetEntityQuery(ComponentType.ReadOnly<CompanyBaseline>(), m_Override.Value);
            }
            m_Ready = true;
        }

        EntityQueryDesc Companies(ComponentType[] extraAll, ComponentType[] none)
        {
            var all = new List<ComponentType>
            {
                ComponentType.ReadWrite<WorkProvider>(),
                ComponentType.ReadOnly<PropertyRenter>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.ReadOnly<CompanyData>()
            };
            all.AddRange(extraAll);
            return new EntityQueryDesc { All = all.ToArray(), None = none };
        }

        ComponentType[] NoneFilter()
        {
            return NoneFilterWith(default(ComponentType), false);
        }

        ComponentType[] NoneFilterWith(ComponentType extra)
        {
            return NoneFilterWith(extra, true);
        }

        ComponentType[] NoneFilterWith(ComponentType extra, bool hasExtra)
        {
            var none = new List<ComponentType> { ComponentType.ReadOnly<Deleted>(), ComponentType.ReadOnly<Temp>() };
            if (m_Override.HasValue)
            {
                none.Add(m_Override.Value);
            }
            if (hasExtra)
            {
                none.Add(extra);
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

        void Schedule(bool full)
        {
            var zero = new ZeroStatsJob { m_Stats = m_Stats };
            Dependency = Unity.Jobs.IJobExtensions.Schedule(zero, Dependency);
            if (full)
            {
                m_Framed.ResetFilter();
            }
            else
            {
                m_Framed.SetSharedComponentFilter(new UpdateFrame { m_Index = CurrentUpdateFrame() });
            }
            Dependency = CreateJob().Schedule(m_Framed, Dependency);
            Dependency = CreateJob().Schedule(m_Unframed, Dependency);
            if (!full)
            {
                m_Changed.SetChangedVersionFilter(ComponentType.ReadOnly<PropertyRenter>());
                Dependency = CreateJob().Schedule(m_Changed, Dependency);
            }
        }

        uint CurrentUpdateFrame()
        {
            return SimulationUtils.GetUpdateFrame(m_Simulation.frameIndex, IndustrialAISystem.kUpdatesPerDay, 16);
        }

        CompanyPinJob CreateJob()
        {
            return new CompanyPinJob
            {
                m_EntityType = GetEntityTypeHandle(),
                m_WorkProviderType = GetComponentTypeHandle<WorkProvider>(false),
                m_PropertyRenterType = GetComponentTypeHandle<PropertyRenter>(true),
                m_PrefabRefType = GetComponentTypeHandle<PrefabRef>(true),
                m_Baselines = GetComponentLookup<CompanyBaseline>(false),
                m_Factors = m_Factors,
                m_PrefabRefs = GetComponentLookup<PrefabRef>(true),
                m_ServiceCompanyDatas = GetComponentLookup<ServiceCompanyData>(true),
                m_BuildingDatas = GetComponentLookup<BuildingData>(true),
                m_BuildingPropertyDatas = GetComponentLookup<BuildingPropertyData>(true),
                m_SpawnableBuildingDatas = GetComponentLookup<SpawnableBuildingData>(true),
                m_IndustrialProcessDatas = GetComponentLookup<IndustrialProcessData>(true),
                m_ExtractorCompanyDatas = GetComponentLookup<ExtractorCompanyData>(true),
                m_Attacheds = GetComponentLookup<Attached>(true),
                m_SubAreaBufs = GetBufferLookup<Game.Areas.SubArea>(true),
                m_InstalledUpgrades = GetBufferLookup<InstalledUpgrade>(true),
                m_Lots = GetComponentLookup<Game.Areas.Lot>(true),
                m_Geometries = GetComponentLookup<Geometry>(true),
                m_Changes = m_Changes,
                m_Stats = m_Stats,
                m_GracePeriod = (short)m_Grace
            };
        }

        void ApplyChanges()
        {
            for (int i = 0; i < m_Changes.Length; i++)
            {
                BaselineChange change = m_Changes[i];
                if (!EntityManager.Exists(change.Company))
                {
                    continue;
                }
                bool has = EntityManager.HasComponent<CompanyBaseline>(change.Company);
                if (change.Remove)
                {
                    if (has)
                    {
                        EntityManager.RemoveComponent<CompanyBaseline>(change.Company);
                    }
                }
                else if (!has)
                {
                    EntityManager.AddComponentData(change.Company, new CompanyBaseline(change.Property, change.Original, 0));
                }
            }
            m_Changes.Clear();
        }

        void ResetPending()
        {
            CompleteDependency();
            m_Changes.Clear();
            m_Scheduled = false;
        }

        void LogSummary(long jobsBefore, double passMilliseconds)
        {
            int overridden = m_Override.HasValue ? m_Overridden.CalculateEntityCount() : 0;
            long scanned = m_Stats[CompanyPinJob.kScanned];
            Mod.Log.Info($"Company multiplier applied: companies {scanned + overridden}, scanned {scanned}, pinned {m_Stats[CompanyPinJob.kPinned]}, restored {m_Stats[CompanyPinJob.kRestored]}, overridden by Change Company {overridden} (released {m_Released}), total jobs before {jobsBefore}, after {m_Stats[CompanyPinJob.kJobsAfter]}, prefabs with a factor {m_MappedPrefabs}, pass {passMilliseconds:F2} ms");
        }
    }
}
