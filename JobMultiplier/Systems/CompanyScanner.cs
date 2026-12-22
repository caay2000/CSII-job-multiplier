using System;
using System.Collections.Generic;
using Game.Buildings;
using Game.Companies;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class CompanyScanner
    {
        readonly EntityManager m_EntityManager;
        readonly CompanyCapacity m_Capacity;
        readonly WorkplaceReader m_Reader;
        readonly ComponentType? m_Override;

        public CompanyScanner(EntityManager entityManager, CompanyCapacity capacity, WorkplaceReader reader, ComponentType? workplacesOverride)
        {
            m_EntityManager = entityManager;
            m_Capacity = capacity;
            m_Reader = reader;
            m_Override = workplacesOverride;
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
                catch (Exception e)
                {
                    skipped++;
                    Mod.Log.Warn($"Skipped company {company.Index}:{company.Version}: {e.Message}");
                }
            }
            return skipped;
        }

        void ScanOne(Entity company, List<WorkplaceReading> readings, List<string> unclassified)
        {
            Entity prefab = m_EntityManager.GetComponentData<PrefabRef>(company).m_Prefab;
            bool commerce = m_EntityManager.HasComponent<ServiceAvailable>(company);
            bool storage = m_EntityManager.HasComponent<Game.Companies.StorageCompany>(company);
            bool extractor = m_EntityManager.HasComponent<Game.Companies.ExtractorCompany>(company);
            IndustrialProcessData process;
            string resource = ComponentReads.TryGet(m_EntityManager, prefab, out process) ? process.m_Output.m_Resource.ToString() : string.Empty;

            string key = CompanyClassifier.Classify(new CompanyFacts(commerce, storage, extractor, resource));
            if (key == null)
            {
                unclassified.Add(resource);
                return;
            }

            int current = m_EntityManager.GetComponentData<WorkProvider>(company).m_MaxWorkers;
            Entity property = m_EntityManager.GetComponentData<PropertyRenter>(company).m_Property;
            int cap = m_Capacity.Of(KindOf(commerce, extractor), prefab, property);
            bool isFixed = m_Override.HasValue && m_EntityManager.HasComponent(company, m_Override.Value);
            readings.Add(new WorkplaceReading(key, WorkplaceKind.Company, m_Reader.Read(company, cap, current, isFixed)));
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
