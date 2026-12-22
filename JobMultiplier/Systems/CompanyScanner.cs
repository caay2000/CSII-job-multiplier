using System;
using System.Collections.Generic;
using Game.Buildings;
using Game.Companies;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Collections;
using JobMultiplier.Components;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class CompanyScanner
    {
        sealed class Template
        {
            public string Key;
            public string Resource;
            public WorkplaceData? Data;
        }

        readonly EntityManager m_EntityManager;
        readonly CompanyCapacity m_Capacity;
        readonly WorkplaceReader m_Reader;
        readonly ComponentType? m_Override;
        readonly ComponentLookup<SpawnableBuildingData> m_Spawnables;
        readonly Dictionary<Entity, Template> m_Templates = new Dictionary<Entity, Template>();

        public CompanyScanner(EntityManager entityManager, CompanyCapacity capacity, WorkplaceReader reader, ComponentType? workplacesOverride, ComponentLookup<SpawnableBuildingData> spawnables)
        {
            m_EntityManager = entityManager;
            m_Capacity = capacity;
            m_Reader = reader;
            m_Override = workplacesOverride;
            m_Spawnables = spawnables;
        }

        public int Scan(NativeArray<Entity> companies, List<WorkplaceReading> readings, List<string> unclassified)
        {
            int skipped = 0;
            foreach (Entity company in companies)
            {
                try
                {
                    ScanOne(company, readings, unclassified);
                }
                catch (Exception)
                {
                    skipped++;
                }
            }
            return skipped;
        }

        void ScanOne(Entity company, List<WorkplaceReading> readings, List<string> unclassified)
        {
            Entity prefab = m_EntityManager.GetComponentData<PrefabRef>(company).m_Prefab;
            Template template;
            if (!m_Templates.TryGetValue(prefab, out template))
            {
                template = BuildTemplate(company, prefab);
                m_Templates[prefab] = template;
            }
            if (template.Key == null)
            {
                unclassified.Add(template.Resource);
                return;
            }

            int current = m_EntityManager.GetComponentData<WorkProvider>(company).m_MaxWorkers;
            Entity property = m_EntityManager.GetComponentData<PropertyRenter>(company).m_Property;
            Entity propertyPrefab = m_EntityManager.GetComponentData<PrefabRef>(property).m_Prefab;
            bool isFixed = m_Override.HasValue && m_EntityManager.HasComponent(company, m_Override.Value);
            int cap = m_Capacity.Of(KindOf(m_EntityManager.HasComponent<Game.Companies.ServiceAvailable>(company), m_EntityManager.HasComponent<Game.Companies.ExtractorCompany>(company)), prefab, property);
            int original = isFixed ? 0 : OriginalOf(company, property, current);
            var facts = new WorkplaceFacts
            {
                GameMax = CompanyPinRule.BaseWorkers(original, cap),
                Current = current,
                IsFixed = isFixed,
                Data = template.Data,
                BuildingLevel = PropertyUtils.GetBuildingLevel(propertyPrefab, m_Spawnables)
            };
            readings.Add(new WorkplaceReading(template.Key, WorkplaceKind.Company, m_Reader.Read(company, facts)));
        }

        int OriginalOf(Entity company, Entity property, int current)
        {
            bool hasBaseline = m_EntityManager.HasComponent<CompanyBaseline>(company);
            CompanyBaseline baseline = hasBaseline ? m_EntityManager.GetComponentData<CompanyBaseline>(company) : default(CompanyBaseline);
            return CompanyPinRule.OriginalFor(hasBaseline, baseline.m_Property == property, baseline.m_Original, current);
        }

        Template BuildTemplate(Entity company, Entity prefab)
        {
            IndustrialProcessData process;
            string resource = ComponentReads.TryGet(m_EntityManager, prefab, out process) ? process.m_Output.m_Resource.ToString() : string.Empty;
            WorkplaceData data;
            return new Template
            {
                Key = CompanyPrefabKeys.KeyOf(m_EntityManager, prefab),
                Resource = resource,
                Data = ComponentReads.TryGet(m_EntityManager, prefab, out data) ? data : (WorkplaceData?)null
            };
        }

        static CompanyKind KindOf(bool commerce, bool extractor)
        {
            if (commerce)
            {
                return CompanyKind.Commerce;
            }
            return extractor ? CompanyKind.Extractor : CompanyKind.Industrial;
        }
    }
}
