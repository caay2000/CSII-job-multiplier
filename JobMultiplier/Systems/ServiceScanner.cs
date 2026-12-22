using System;
using System.Collections.Generic;
using System.Linq;
using Game.Buildings;
using Game.City;
using Game.Common;
using Game.Companies;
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
        BufferLookup<Student> m_Students;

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
                catch (Exception e)
                {
                    skipped++;
                    Mod.Log.Warn($"Skipped service {service.Index}:{service.Version}: {e.Message}");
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

            IReadOnlyList<UpgradeShare> shares = m_Schools.HasComponent(prefab)
                ? new List<UpgradeShare>()
                : m_Upgrades.SharesAwayFrom(service, key);
            int moved = shares.Sum(share => share.Workers);
            WorkplaceCounts counts = m_Reader.Read(service, cap - moved, current - moved, false);
            readings.Add(new WorkplaceReading(key, WorkplaceKind.Service, counts));
            foreach (UpgradeShare share in shares)
            {
                readings.Add(new WorkplaceReading(share.Key, WorkplaceKind.Service, new WorkplaceCounts { GameMax = share.Workers, Current = share.Workers }));
            }

            string name = m_PrefabName(prefab);
            if (key == JobCatalogue.KeyOf(Category.Services, ServiceRules.OtherName))
            {
                unclassified.Add(name);
            }
            if (m_Verbose)
            {
                Mod.Log.Info($"service {name} -> {key} current={current} cap={cap} occupied={counts.Occupied} upgradesMoved={moved}");
            }
        }
    }

    public struct ServiceLookups
    {
        public ServiceLookups(ComponentLookup<PrefabRef> prefabRefs, BufferLookup<InstalledUpgrade> installedUpgrades, ComponentLookup<Deleted> deleteds, ComponentLookup<WorkplaceData> workplaces, ComponentLookup<SchoolData> schools, BufferLookup<Student> students)
        {
            PrefabRefs = prefabRefs;
            InstalledUpgrades = installedUpgrades;
            Deleteds = deleteds;
            Workplaces = workplaces;
            Schools = schools;
            Students = students;
        }

        public ComponentLookup<PrefabRef> PrefabRefs { get; }

        public BufferLookup<InstalledUpgrade> InstalledUpgrades { get; }

        public ComponentLookup<Deleted> Deleteds { get; }

        public ComponentLookup<WorkplaceData> Workplaces { get; }

        public ComponentLookup<SchoolData> Schools { get; }

        public BufferLookup<Student> Students { get; }
    }
}
