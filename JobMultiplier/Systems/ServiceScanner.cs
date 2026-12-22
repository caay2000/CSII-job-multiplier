using System;
using System.Collections.Generic;
using Game.Buildings;
using Game.City;
using Game.Companies;
using Game.Common;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class ServiceScanner
    {
        readonly EntityManager m_EntityManager;
        readonly ServiceClassifier m_Classifier = new ServiceClassifier(ServiceRules.Ordered);
        readonly Func<Entity, string> m_PrefabName;
        readonly bool m_Verbose;
        readonly WorkplaceReader m_Reader;
        readonly UpgradeSplitter m_Upgrades;
        ComponentLookup<PrefabRef> m_PrefabRefs;
        BufferLookup<InstalledUpgrade> m_InstalledUpgrades;
        ComponentLookup<Deleted> m_Deleteds;
        ComponentLookup<WorkplaceData> m_Workplaces;
        ComponentLookup<SchoolData> m_Schools;
        BufferLookup<Game.Buildings.Student> m_Students;
        ComponentLookup<SpawnableBuildingData> m_Spawnables;

        public ServiceScanner(EntityManager entityManager, Func<Entity, string> prefabName, bool verbose, ServiceLookups lookups, WorkplaceReader reader, UpgradeSplitter upgrades)
        {
            m_EntityManager = entityManager;
            m_PrefabName = prefabName;
            m_Verbose = verbose;
            m_Reader = reader;
            m_Upgrades = upgrades;
            m_PrefabRefs = lookups.PrefabRefs;
            m_InstalledUpgrades = lookups.InstalledUpgrades;
            m_Deleteds = lookups.Deleteds;
            m_Workplaces = lookups.Workplaces;
            m_Schools = lookups.Schools;
            m_Students = lookups.Students;
            m_Spawnables = lookups.Spawnables;
        }

        public int Scan(NativeArray<Entity> services, List<WorkplaceReading> readings, List<string> unclassified)
        {
            int skipped = 0;
            foreach (Entity service in services)
            {
                try
                {
                    ScanOne(service, readings, unclassified);
                }
                catch (Exception)
                {
                    skipped++;
                }
            }
            return skipped;
        }

        void ScanOne(Entity service, List<WorkplaceReading> readings, List<string> unclassified)
        {
            Entity prefab = m_EntityManager.GetComponentData<PrefabRef>(service).m_Prefab;
            string key = m_Classifier.Classify(ServiceTagReader.Read(m_EntityManager, prefab));
            WorkProvider provider;
            int current = ComponentReads.TryGet(m_EntityManager, service, out provider) ? provider.m_MaxWorkers : 0;
            int cap = CityUtils.GetCityServiceWorkplaceMaxWorkers(service, ref m_PrefabRefs, ref m_InstalledUpgrades, ref m_Deleteds, ref m_Workplaces, ref m_Schools, ref m_Students);
            WorkplaceData data;
            var facts = new WorkplaceFacts
            {
                GameMax = cap,
                Current = current,
                Data = m_Workplaces.TryGetComponent(prefab, out data) ? data : (WorkplaceData?)null,
                BuildingLevel = PropertyUtils.GetBuildingLevel(prefab, m_Spawnables)
            };

            WorkplaceCounts remaining = m_Reader.Read(service, facts);
            var shares = m_Schools.HasComponent(prefab) ? new List<UpgradeShare>() : m_Upgrades.SharesAwayFrom(service, key);
            foreach (UpgradeShare share in shares)
            {
                WorkplaceSplit split = WorkplaceSplit.Take(remaining, share.Workers);
                remaining = split.Kept;
                if (split.Taken.GameMax > 0)
                {
                    readings.Add(new WorkplaceReading(share.Key, WorkplaceKind.Service, split.Taken, share.Scope));
                }
            }
            readings.Add(new WorkplaceReading(key, WorkplaceKind.Service, remaining));

            if (key == JobCatalogue.KeyOf(Category.Services, ServiceRules.OtherName))
            {
                unclassified.Add(m_PrefabName(prefab));
            }
            if (m_Verbose)
            {
                Mod.Log.Info($"service {m_PrefabName(prefab)} -> {key} current={current} cap={cap} occupied={remaining.Occupied} upgradeShares={shares.Count}");
            }
        }
    }

    public struct ServiceLookups
    {
        public ServiceLookups(ComponentLookup<PrefabRef> prefabRefs, BufferLookup<InstalledUpgrade> installedUpgrades, ComponentLookup<Deleted> deleteds, ComponentLookup<WorkplaceData> workplaces, ComponentLookup<SchoolData> schools, BufferLookup<Game.Buildings.Student> students, ComponentLookup<SpawnableBuildingData> spawnables)
        {
            PrefabRefs = prefabRefs;
            InstalledUpgrades = installedUpgrades;
            Deleteds = deleteds;
            Workplaces = workplaces;
            Schools = schools;
            Students = students;
            Spawnables = spawnables;
        }

        public ComponentLookup<PrefabRef> PrefabRefs { get; }

        public BufferLookup<InstalledUpgrade> InstalledUpgrades { get; }

        public ComponentLookup<Deleted> Deleteds { get; }

        public ComponentLookup<WorkplaceData> Workplaces { get; }

        public ComponentLookup<SchoolData> Schools { get; }

        public BufferLookup<Game.Buildings.Student> Students { get; }

        public ComponentLookup<SpawnableBuildingData> Spawnables { get; }
    }
}
