using System;
using System.Collections.Generic;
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
        readonly AuthoredPrefabs m_Authored;
        readonly FactorTable m_Factors;
        readonly ServiceLookups m_Lookups;
        ComponentLookup<WorkplaceData> m_Workplaces;
        ComponentLookup<SchoolData> m_Schools;

        public ServiceScanner(EntityManager entityManager, Func<Entity, string> prefabName, bool verbose, ServiceLookups lookups, WorkplaceReader reader, UpgradeSplitter upgrades, AuthoredPrefabs authored, FactorTable factors)
        {
            m_EntityManager = entityManager;
            m_PrefabName = prefabName;
            m_Verbose = verbose;
            m_Reader = reader;
            m_Upgrades = upgrades;
            m_Authored = authored;
            m_Factors = factors;
            m_Lookups = lookups;
            m_Workplaces = lookups.Workplaces;
            m_Schools = lookups.Schools;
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
            string prefabName = m_PrefabName(prefab);
            ServiceTags tags = ServiceTagReader.Read(m_EntityManager, prefab, prefabName);
            string key = m_Classifier.Classify(tags);
            WorkProvider provider;
            int current = ComponentReads.TryGet(m_EntityManager, service, out provider) ? provider.m_MaxWorkers : 0;
            WorkplaceData data;
            bool hasData = m_Workplaces.TryGetComponent(prefab, out data);
            ServiceWorkers owner = hasData ? m_Authored.Of(prefab, data) : new ServiceWorkers(0, 0);
            List<InstalledService> installed = m_Upgrades.InstalledOf(service);
            bool hasUpgradeBuffer = m_Lookups.InstalledUpgrades.HasBuffer(service);
            bool school = m_Schools.HasComponent(prefab);
            SchoolSeats? seats = school ? SeatsOf(service, prefab) : (SchoolSeats?)null;
            var installedWorkers = new List<ServiceWorkers>();
            foreach (InstalledService upgrade in installed)
            {
                installedWorkers.Add(upgrade.Authored);
            }
            int vanilla = ServiceCapacity.Of(owner, installedWorkers, hasUpgradeBuffer, seats);
            var facts = new WorkplaceFacts
            {
                GameMax = vanilla,
                Current = current,
                Data = hasData ? data : (WorkplaceData?)null,
                BuildingLevel = PropertyUtils.GetBuildingLevel(prefab, m_Lookups.Spawnables)
            };

            WorkplaceCounts remaining = m_Reader.Read(service, facts);
            if (school)
            {
                remaining.ScaledMax = ScaledSchoolMax(owner, installed, hasUpgradeBuffer, seats.Value, key);
                readings.Add(new WorkplaceReading(key, WorkplaceKind.Service, remaining));
            }
            else
            {
                foreach (UpgradeShare share in m_Upgrades.SharesAwayFrom(key, installed))
                {
                    WorkplaceSplit split = WorkplaceSplit.Take(remaining, share.Workers);
                    remaining = split.Kept;
                    if (split.Taken.GameMax > 0)
                    {
                        readings.Add(new WorkplaceReading(share.Key, WorkplaceKind.Service, split.Taken, share.Scope));
                    }
                }
                readings.Add(new WorkplaceReading(key, WorkplaceKind.Service, remaining));
            }

            if (key == JobCatalogue.KeyOf(Category.Services, ServiceRules.OtherName))
            {
                unclassified.Add(prefabName);
                if (m_Verbose)
                {
                    LogComponents(prefab, prefabName);
                }
            }
            if (m_Verbose)
            {
                Mod.Log.Info($"service {prefabName} -> {key} current={current} cap={vanilla} occupied={remaining.Occupied} upgrades={installed.Count}");
            }
        }

        void LogComponents(Entity prefab, string prefabName)
        {
            using (NativeArray<ComponentType> types = m_EntityManager.GetComponentTypes(prefab, Allocator.Temp))
            {
                var names = new List<string>();
                foreach (ComponentType type in types)
                {
                    names.Add(type.ToString());
                }
                Mod.Log.Info($"unclassified service {prefabName} components: {string.Join(", ", names)}");
            }
        }

        int ScaledSchoolMax(ServiceWorkers owner, List<InstalledService> installed, bool hasUpgradeBuffer, SchoolSeats seats, string key)
        {
            var scaledUpgrades = new List<ServiceWorkers>();
            foreach (InstalledService upgrade in installed)
            {
                scaledUpgrades.Add(upgrade.Authored.Scaled(ServiceFactors.ForUpgrade(upgrade.Target, m_Factors)));
            }
            return ServiceCapacity.Of(owner.Scaled(ServiceFactors.ForBuilding(key, m_Factors)), scaledUpgrades, hasUpgradeBuffer, seats);
        }

        SchoolSeats SeatsOf(Entity service, Entity prefab)
        {
            int students = m_Lookups.Students.TryGetBuffer(service, out DynamicBuffer<Game.Buildings.Student> buffer) ? buffer.Length : 0;
            return new SchoolSeats(students, m_Schools[prefab].m_StudentCapacity);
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
