using Game.Areas;
using Game.Buildings;
using Game.Companies;
using Game.Objects;
using Game.Prefabs;
using Game.Simulation;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public enum CompanyKind
    {
        Commerce,
        Extractor,
        Industrial
    }

    public sealed class CompanyCapacity
    {
        const int kIndustrialDefaultLevel = 5;
        const int kCommercialDefaultLevel = 1;

        readonly EntityManager m_EntityManager;
        ComponentLookup<Game.Areas.Lot> m_Lots;
        BufferLookup<Game.Areas.SubArea> m_SubAreas;
        BufferLookup<InstalledUpgrade> m_InstalledUpgrades;
        ComponentLookup<Game.Areas.Geometry> m_Geometries;

        public CompanyCapacity(EntityManager entityManager, ComponentLookup<Game.Areas.Lot> lots, BufferLookup<Game.Areas.SubArea> subAreas, BufferLookup<InstalledUpgrade> installedUpgrades, ComponentLookup<Game.Areas.Geometry> geometries)
        {
            m_EntityManager = entityManager;
            m_Lots = lots;
            m_SubAreas = subAreas;
            m_InstalledUpgrades = installedUpgrades;
            m_Geometries = geometries;
        }

        public int Of(CompanyKind kind, Entity companyPrefab, Entity property)
        {
            Entity propertyPrefab = m_EntityManager.GetComponentData<PrefabRef>(property).m_Prefab;
            BuildingData building = m_EntityManager.GetComponentData<BuildingData>(propertyPrefab);
            BuildingPropertyData properties = m_EntityManager.GetComponentData<BuildingPropertyData>(propertyPrefab);
            switch (kind)
            {
                case CompanyKind.Commerce:
                    return CommercialCap(companyPrefab, propertyPrefab, building, properties);
                case CompanyKind.Extractor:
                    return ExtractorCap(companyPrefab, property);
                default:
                    return CompanyUtils.GetIndustrialAndOfficeFittingWorkers(building, properties, LevelOf(propertyPrefab, kIndustrialDefaultLevel), m_EntityManager.GetComponentData<IndustrialProcessData>(companyPrefab));
            }
        }

        int CommercialCap(Entity companyPrefab, Entity propertyPrefab, BuildingData building, BuildingPropertyData properties)
        {
            ServiceCompanyData service;
            if (!ComponentReads.TryGet(m_EntityManager, companyPrefab, out service))
            {
                return 0;
            }
            return CompanyUtils.GetCommercialMaxFittingWorkers(building, properties, LevelOf(propertyPrefab, kCommercialDefaultLevel), service);
        }

        int ExtractorCap(Entity companyPrefab, Entity property)
        {
            Attached attached;
            if (!ComponentReads.TryGet(m_EntityManager, property, out attached))
            {
                return 0;
            }
            float area = ExtractorAISystem.GetArea(attached.m_Parent, ref m_SubAreas, ref m_InstalledUpgrades, ref m_Lots, ref m_Geometries);
            return CompanyUtils.GetExtractorFittingWorkers(area, 1f, m_EntityManager.GetComponentData<IndustrialProcessData>(companyPrefab));
        }

        int LevelOf(Entity propertyPrefab, int fallback)
        {
            SpawnableBuildingData spawnable;
            return ComponentReads.TryGet(m_EntityManager, propertyPrefab, out spawnable) ? spawnable.m_Level : fallback;
        }
    }
}
