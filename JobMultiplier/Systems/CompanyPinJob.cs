using Game.Areas;
using Game.Buildings;
using Game.Common;
using Game.Companies;
using Game.Objects;
using Game.Prefabs;
using Game.Simulation;
using JobMultiplier.Components;
using JobMultiplier.Core;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    [BurstCompile]
    public struct CompanyPinJob : IJobChunk
    {
        public const int kScanned = 0;
        public const int kPinned = 1;
        public const int kRestored = 2;
        public const int kJobsBefore = 3;
        public const int kJobsAfter = 4;
        public const int kStatCount = 5;

        [ReadOnly]
        public EntityTypeHandle m_EntityType;

        public ComponentTypeHandle<WorkProvider> m_WorkProviderType;

        [ReadOnly]
        public ComponentTypeHandle<PropertyRenter> m_PropertyRenterType;

        [ReadOnly]
        public ComponentTypeHandle<PrefabRef> m_PrefabRefType;

        [ReadOnly]
        public ComponentLookup<CompanyBaseline> m_Baselines;

        [ReadOnly]
        public NativeParallelHashMap<Entity, int> m_Factors;

        [ReadOnly]
        public ComponentLookup<PrefabRef> m_PrefabRefs;

        [ReadOnly]
        public ComponentLookup<ServiceCompanyData> m_ServiceCompanyDatas;

        [ReadOnly]
        public ComponentLookup<BuildingData> m_BuildingDatas;

        [ReadOnly]
        public ComponentLookup<BuildingPropertyData> m_BuildingPropertyDatas;

        [ReadOnly]
        public ComponentLookup<SpawnableBuildingData> m_SpawnableBuildingDatas;

        [ReadOnly]
        public ComponentLookup<IndustrialProcessData> m_IndustrialProcessDatas;

        [ReadOnly]
        public ComponentLookup<ExtractorCompanyData> m_ExtractorCompanyDatas;

        [ReadOnly]
        public ComponentLookup<Attached> m_Attacheds;

        [ReadOnly]
        public BufferLookup<Game.Areas.SubArea> m_SubAreaBufs;

        [ReadOnly]
        public BufferLookup<InstalledUpgrade> m_InstalledUpgrades;

        [ReadOnly]
        public ComponentLookup<Game.Areas.Lot> m_Lots;

        [ReadOnly]
        public ComponentLookup<Game.Areas.Geometry> m_Geometries;

        public EntityCommandBuffer.ParallelWriter m_Commands;

        public NativeArray<long> m_Stats;

        public short m_GracePeriod;

        public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
        {
            NativeArray<Entity> entities = chunk.GetNativeArray(m_EntityType);
            NativeArray<WorkProvider> providers = chunk.GetNativeArray(ref m_WorkProviderType);
            NativeArray<PropertyRenter> renters = chunk.GetNativeArray(ref m_PropertyRenterType);
            NativeArray<PrefabRef> prefabs = chunk.GetNativeArray(ref m_PrefabRefType);
            for (int i = 0; i < entities.Length; i++)
            {
                Entity company = entities[i];
                WorkProvider provider = providers[i];
                int current = provider.m_MaxWorkers;
                m_Stats[kScanned] += 1;
                m_Stats[kJobsBefore] += current;
                m_Stats[kJobsAfter] += current;

                int factor = FactorRules.Neutral;
                int mapped;
                if (m_Factors.TryGetValue(prefabs[i].m_Prefab, out mapped))
                {
                    factor = mapped;
                }
                bool hasBaseline = m_Baselines.HasComponent(company);
                if (factor == FactorRules.Neutral && !hasBaseline)
                {
                    continue;
                }

                Entity property = renters[i].m_Property;
                CompanyBaseline baseline = hasBaseline ? m_Baselines[company] : default(CompanyBaseline);
                int cap = CompanyUtils.GetCompanyMaxFittingWorkers(company, property, ref m_PrefabRefs, ref m_ServiceCompanyDatas, ref m_BuildingDatas, ref m_BuildingPropertyDatas, ref m_SpawnableBuildingDatas, ref m_IndustrialProcessDatas, ref m_ExtractorCompanyDatas, ref m_Attacheds, ref m_SubAreaBufs, ref m_InstalledUpgrades, ref m_Lots, ref m_Geometries);
                var state = new CompanyPinState(hasBaseline, baseline.m_Property == property, baseline.m_Original, cap, current, factor, false);
                CompanyPinDecision decision = CompanyPinRule.Decide(state);

                if (decision.Write >= 0)
                {
                    if (decision.Raises(current))
                    {
                        provider.m_EfficiencyCooldown = ClampCooldown(provider.m_EfficiencyCooldown, m_GracePeriod);
                    }
                    provider.m_MaxWorkers = decision.Write;
                    providers[i] = provider;
                    m_Stats[kJobsAfter] += decision.Write - current;
                }
                if (decision.Action == CompanyPinAction.Pinned)
                {
                    m_Stats[kPinned] += 1;
                }
                if (decision.StoreBaseline)
                {
                    var stored = new CompanyBaseline(property, decision.StoredOriginal);
                    if (hasBaseline)
                    {
                        m_Commands.SetComponent(unfilteredChunkIndex, company, stored);
                    }
                    else
                    {
                        m_Commands.AddComponent(unfilteredChunkIndex, company, stored);
                    }
                }
                if (decision.RemoveBaseline && hasBaseline)
                {
                    m_Commands.RemoveComponent<CompanyBaseline>(unfilteredChunkIndex, company);
                    m_Stats[kRestored] += 1;
                }
            }
        }

        static short ClampCooldown(short cooldown, short grace)
        {
            int value = cooldown - grace;
            return value < short.MinValue ? short.MinValue : (short)value;
        }
    }
}
