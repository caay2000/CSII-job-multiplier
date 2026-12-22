using Game.Buildings;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public static class ServiceTagReader
    {
        public static ServiceTags Read(EntityManager entityManager, Entity prefab)
        {
            var tags = new ServiceTags();
            AddIfPresent<ResearchFacilityData>(entityManager, prefab, tags, "Research");
            AddIfPresent<HospitalData>(entityManager, prefab, tags, "Healthcare");
            AddIfPresent<DeathcareFacilityData>(entityManager, prefab, tags, "Deathcare");
            AddIfPresent<PoliceStationData>(entityManager, prefab, tags, "Police");
            AddIfPresent<PrisonData>(entityManager, prefab, tags, "Prison");
            AddIfPresent<AdminBuildingData>(entityManager, prefab, tags, "Administration");
            AddIfPresent<WelfareOfficeData>(entityManager, prefab, tags, "Welfare");
            AddIfPresent<FireStationData>(entityManager, prefab, tags, "Fire");
            AddIfPresent<DisasterFacilityData>(entityManager, prefab, tags, "Disaster");
            AddIfPresent<GarbageFacilityData>(entityManager, prefab, tags, "Garbage");
            AddIfPresent<PowerPlantData>(entityManager, prefab, tags, "Power");
            AddIfPresent<WaterPumpingStationData>(entityManager, prefab, tags, "Water");
            AddIfPresent<SewageOutletData>(entityManager, prefab, tags, "Water");
            AddIfPresent<PostFacilityData>(entityManager, prefab, tags, "Post");
            AddIfPresent<TelecomFacilityData>(entityManager, prefab, tags, "Telecoms");
            AddIfPresent<ParkingFacilityData>(entityManager, prefab, tags, "Parking");
            AddIfPresent<ParkData>(entityManager, prefab, tags, "Park");
            AddEducation(entityManager, prefab, tags);
            AddMaintenance(entityManager, prefab, tags);
            AddTransport(entityManager, prefab, tags);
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
                tags.Add("Maintenance:" + depot.m_MaintenanceType);
            }
        }

        static void AddTransport(EntityManager entityManager, Entity prefab, ServiceTags tags)
        {
            TransportStopData stop;
            if (ComponentReads.TryGet(entityManager, prefab, out stop))
            {
                tags.Add("Transport:" + stop.m_TransportType);
            }
        }
    }
}
