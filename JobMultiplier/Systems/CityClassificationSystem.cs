using System;
using System.Collections.Generic;
using Colossal.Serialization.Entities;
using Game;
using Game.Buildings;
using Game.City;
using Game.Common;
using Game.Companies;
using Game.Objects;
using Game.Prefabs;
using Game.SceneFlow;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public partial class CityClassificationSystem : GameSystemBase
    {
        EntityQuery m_ProcessingCompanyQuery;
        EntityQuery m_StorageCompanyQuery;
        EntityQuery m_ServiceQuery;
        bool m_Pending;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_ProcessingCompanyQuery = GetEntityQuery(
                ComponentType.ReadOnly<Game.Companies.ProcessingCompany>(),
                ComponentType.ReadOnly<WorkProvider>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.ReadOnly<PropertyRenter>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Game.Tools.Temp>());
            m_StorageCompanyQuery = GetEntityQuery(
                ComponentType.ReadOnly<Game.Companies.StorageCompany>(),
                ComponentType.ReadOnly<WorkProvider>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.ReadOnly<PropertyRenter>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Game.Tools.Temp>());
            m_ServiceQuery = GetEntityQuery(
                ComponentType.ReadOnly<CityServiceUpkeep>(),
                ComponentType.ReadOnly<PrefabRef>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Game.Tools.Temp>());
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            m_Pending = mode == GameMode.Game;
        }

        protected override void OnUpdate()
        {
            if (!m_Pending)
            {
                return;
            }
            m_Pending = false;
            try
            {
                Classify();
            }
            catch (Exception e)
            {
                Mod.Log.Error(e, "City classification failed");
            }
        }

        void Classify()
        {
            if (ModCompatibility.IsRealisticWorkplacesLoaded())
            {
                Mod.Log.Warn("Realistic Workplaces and Households is loaded: Job Multiplier does not support it. This classification only reads the city.");
            }

            var totals = new ClassificationTotals();
            var unclassifiedCompanies = new List<string>();
            var unclassifiedServices = new List<string>();

            ScanCompanies(totals, unclassifiedCompanies);
            ScanServices(totals, unclassifiedServices);

            Mod.Log.Info("City classification (read-only), one line per catalogue item:");
            foreach (string line in ClassificationReport.Lines(totals, unclassifiedCompanies, unclassifiedServices))
            {
                Mod.Log.Info(line);
            }
        }

        void ScanCompanies(ClassificationTotals totals, List<string> unclassified)
        {
            var capacity = new CompanyCapacity(
                EntityManager,
                GetComponentLookup<Game.Areas.Lot>(true),
                GetBufferLookup<Game.Areas.SubArea>(true),
                GetBufferLookup<InstalledUpgrade>(true),
                GetComponentLookup<Game.Areas.Geometry>(true));
            var scanner = new CompanyScanner(EntityManager, capacity);
            using (NativeArray<Entity> processing = m_ProcessingCompanyQuery.ToEntityArray(Allocator.Temp))
            {
                scanner.Scan(processing, totals, unclassified);
            }
            using (NativeArray<Entity> storage = m_StorageCompanyQuery.ToEntityArray(Allocator.Temp))
            {
                scanner.Scan(storage, totals, unclassified);
            }
        }

        void ScanServices(ClassificationTotals totals, List<string> unclassified)
        {
            var lookups = new ServiceLookups(
                GetComponentLookup<PrefabRef>(true),
                GetBufferLookup<InstalledUpgrade>(true),
                GetComponentLookup<Deleted>(true),
                GetComponentLookup<WorkplaceData>(true),
                GetComponentLookup<SchoolData>(true),
                GetBufferLookup<Student>(true));
            PrefabSystem prefabs = World.GetOrCreateSystemManaged<PrefabSystem>();
            var scanner = new ServiceScanner(EntityManager, prefabs.GetPrefabName, Mod.Setting != null && Mod.Setting.VerboseLog, lookups);
            using (NativeArray<Entity> services = m_ServiceQuery.ToEntityArray(Allocator.Temp))
            {
                scanner.Scan(services, totals, unclassified);
            }
        }
    }
}
