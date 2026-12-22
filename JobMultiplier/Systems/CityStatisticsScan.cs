using System.Collections.Generic;
using System.Diagnostics;
using Game.Buildings;
using Game.Common;
using Game.Companies;
using Game.Prefabs;
using Game.Simulation;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class CityStatisticsScan
    {
        readonly SystemBase m_System;
        readonly EntityQuery m_ProcessingCompanies;
        readonly EntityQuery m_StorageCompanies;
        readonly EntityQuery m_Services;
        readonly UnemploymentScanner m_Unemployment;
        ComponentType? m_WorkplacesOverride;

        public CityStatisticsScan(SystemBase system)
        {
            m_System = system;
            m_ProcessingCompanies = Query(system.EntityManager, new[] { ComponentType.ReadOnly<Game.Companies.ProcessingCompany>(), ComponentType.ReadOnly<WorkProvider>(), ComponentType.ReadOnly<PrefabRef>(), ComponentType.ReadOnly<PropertyRenter>() });
            m_StorageCompanies = Query(system.EntityManager, new[] { ComponentType.ReadOnly<Game.Companies.StorageCompany>(), ComponentType.ReadOnly<WorkProvider>(), ComponentType.ReadOnly<PrefabRef>(), ComponentType.ReadOnly<PropertyRenter>() });
            m_Services = Query(system.EntityManager, new[] { ComponentType.ReadOnly<Game.City.CityServiceUpkeep>(), ComponentType.ReadOnly<PrefabRef>() });
            m_Unemployment = new UnemploymentScanner(system);
        }

        static EntityQuery Query(EntityManager entities, ComponentType[] all)
        {
            return entities.CreateEntityQuery(new EntityQueryDesc
            {
                All = all,
                None = new[] { ComponentType.ReadOnly<Deleted>(), ComponentType.ReadOnly<Game.Tools.Temp>() }
            });
        }

        public CityScan Run(FactorTable factors, bool verbose)
        {
            Stopwatch clock = Stopwatch.StartNew();
            if (!m_WorkplacesOverride.HasValue)
            {
                m_WorkplacesOverride = ChangeCompatibility.FindWorkplacesOverride();
            }
            var readings = new List<WorkplaceReading>();
            var unclassifiedCompanies = new List<string>();
            var unclassifiedServices = new List<string>();
            int skipped = ScanCompanies(readings, unclassifiedCompanies);
            skipped += ScanServices(readings, unclassifiedServices, factors, verbose);
            UnemploymentTally unemployment = m_Unemployment.Scan();
            int unemployed = m_System.World.GetOrCreateSystemManaged<CountHouseholdDataSystem>().GetHouseholdCountData().Unemployed();
            clock.Stop();
            return new CityScan(readings, unclassifiedCompanies, unclassifiedServices, skipped, unemployment, unemployed, clock.Elapsed.TotalMilliseconds);
        }

        int ScanCompanies(List<WorkplaceReading> readings, List<string> unclassified)
        {
            EntityManager entities = m_System.EntityManager;
            var reader = new WorkplaceReader(
                m_System.GetBufferLookup<Employee>(true),
                m_System.GetComponentLookup<Game.Citizens.Citizen>(true));
            var capacity = new CompanyCapacity(
                entities,
                m_System.GetComponentLookup<Game.Areas.Lot>(true),
                m_System.GetBufferLookup<Game.Areas.SubArea>(true),
                m_System.GetBufferLookup<InstalledUpgrade>(true),
                m_System.GetComponentLookup<Game.Areas.Geometry>(true));
            var scanner = new CompanyScanner(entities, capacity, reader, m_WorkplacesOverride, m_System.GetComponentLookup<SpawnableBuildingData>(true));
            int skipped;
            using (NativeArray<Entity> processing = m_ProcessingCompanies.ToEntityArray(Allocator.Temp))
            {
                skipped = scanner.Scan(processing, readings, unclassified);
            }
            using (NativeArray<Entity> storage = m_StorageCompanies.ToEntityArray(Allocator.Temp))
            {
                skipped += scanner.Scan(storage, readings, unclassified);
            }
            return skipped;
        }

        int ScanServices(List<WorkplaceReading> readings, List<string> unclassified, FactorTable factors, bool verbose)
        {
            EntityManager entities = m_System.EntityManager;
            var lookups = new ServiceLookups(
                m_System.GetComponentLookup<PrefabRef>(true),
                m_System.GetBufferLookup<InstalledUpgrade>(true),
                m_System.GetComponentLookup<Deleted>(true),
                m_System.GetComponentLookup<WorkplaceData>(true),
                m_System.GetComponentLookup<SchoolData>(true),
                m_System.GetBufferLookup<Game.Buildings.Student>(true),
                m_System.GetComponentLookup<SpawnableBuildingData>(true));
            var reader = new WorkplaceReader(
                m_System.GetBufferLookup<Employee>(true),
                m_System.GetComponentLookup<Game.Citizens.Citizen>(true));
            PrefabSystem prefabs = m_System.World.GetOrCreateSystemManaged<PrefabSystem>();
            var classifier = new Core.ServiceClassifier(Core.ServiceRules.Ordered);
            var authored = new AuthoredPrefabs(Mod.Authored, prefabs.GetPrefabName);
            var targets = new UpgradeTargets(entities, prefabs, classifier);
            var upgrades = new UpgradeSplitter(authored, targets, lookups);
            var scanner = new ServiceScanner(entities, prefabs.GetPrefabName, verbose, lookups, reader, upgrades, authored, factors);
            using (NativeArray<Entity> services = m_Services.ToEntityArray(Allocator.Temp))
            {
                return scanner.Scan(services, readings, unclassified);
            }
        }
    }
}
