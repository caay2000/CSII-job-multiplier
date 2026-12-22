using Game.Buildings;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public static class ServiceTagReader
    {
        const int kMaxSubObjectDepth = 3;

        public static ServiceTags Read(EntityManager entityManager, Entity prefab, string prefabName)
        {
            var tags = new ServiceTags();
            if (WaterStations.IsNamed(prefabName))
            {
                tags.Add(WaterStations.ShipTag);
            }
            AddIfPresent<ResearchFacilityData>(entityManager, prefab, tags, "Research");
            AddIfPresent<HospitalData>(entityManager, prefab, tags, "Healthcare");
            AddIfPresent<DeathcareFacilityData>(entityManager, prefab, tags, "Deathcare");
            AddIfPresent<PoliceStationData>(entityManager, prefab, tags, "Police");
            AddIfPresent<PrisonData>(entityManager, prefab, tags, "Prison");
            AddIfPresent<AdminBuildingData>(entityManager, prefab, tags, "Administration");
            AddIfPresent<WelfareOfficeData>(entityManager, prefab, tags, "Welfare");
            AddIfPresent<FireStationData>(entityManager, prefab, tags, "Fire");
            AddIfPresent<FirewatchTowerData>(entityManager, prefab, tags, "Fire");
            AddIfPresent<DisasterFacilityData>(entityManager, prefab, tags, "Disaster");
            AddIfPresent<EmergencyShelterData>(entityManager, prefab, tags, "Disaster");
            AddIfPresent<GarbageFacilityData>(entityManager, prefab, tags, "Garbage");
            AddIfPresent<PowerPlantData>(entityManager, prefab, tags, "Power");
            AddIfPresent<TransformerData>(entityManager, prefab, tags, "Power");
            AddIfPresent<BatteryData>(entityManager, prefab, tags, "Power");
            AddIfPresent<EmergencyGeneratorData>(entityManager, prefab, tags, "Power");
            AddIfPresent<WaterPumpingStationData>(entityManager, prefab, tags, "Water");
            AddIfPresent<SewageOutletData>(entityManager, prefab, tags, "Water");
            AddIfPresent<PostFacilityData>(entityManager, prefab, tags, "Post");
            AddIfPresent<TelecomFacilityData>(entityManager, prefab, tags, "Telecoms");
            AddIfPresent<ParkingFacilityData>(entityManager, prefab, tags, "Parking");
            AddIfPresent<ParkData>(entityManager, prefab, tags, "Park");
            AddEducation(entityManager, prefab, tags);
            AddMaintenance(entityManager, prefab, tags);
            AddTransport(entityManager, prefab, tags, kMaxSubObjectDepth);
            return tags;
        }

        static void AddIfPresent<T>(EntityManager entityManager, Entity prefab, ServiceTags tags, string tag) where T : struct, IComponentData
        {
            if (entityManager.HasComponent<T>(prefab))
            {
                tags.Add(tag);
            }
        }

        static void AddEducation(EntityManager entityManager, Entity prefab, ServiceTags tags)
        {
            SchoolData school;
            if (ComponentReads.TryGet(entityManager, prefab, out school))
            {
                tags.Add("Education:" + school.m_EducationLevel);
            }
        }

        static void AddMaintenance(EntityManager entityManager, Entity prefab, ServiceTags tags)
        {
            MaintenanceDepotData depot;
            if (ComponentReads.TryGet(entityManager, prefab, out depot))
            {
                foreach (string tag in MaintenanceTags.From((int)depot.m_MaintenanceType))
                {
                    tags.Add(tag);
                }
            }
        }

        static void AddTransport(EntityManager entityManager, Entity prefab, ServiceTags tags, int depth)
        {
            TransportStopData stop;
            if (ComponentReads.TryGet(entityManager, prefab, out stop))
            {
                tags.Add("Transport:" + stop.m_TransportType);
            }
            TransportStationData station;
            if (ComponentReads.TryGet(entityManager, prefab, out station) && station.m_WatercraftRefuelTypes != 0)
            {
                tags.Add(WaterStations.ShipTag);
            }
            TransportDepotData depotTransport;
            if (ComponentReads.TryGet(entityManager, prefab, out depotTransport))
            {
                tags.Add("Transport:" + depotTransport.m_TransportType);
            }
            if (depth == 0 || !entityManager.HasBuffer<SubObject>(prefab))
            {
                return;
            }
            DynamicBuffer<SubObject> subObjects = entityManager.GetBuffer<SubObject>(prefab, true);
            for (int i = 0; i < subObjects.Length; i++)
            {
                AddTransport(entityManager, subObjects[i].m_Prefab, tags, depth - 1);
            }
        }
    }
}
