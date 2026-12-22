using System;
using Game.Buildings;
using Game.Companies;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class ServiceBuildingPass
    {
        readonly EntityManager m_EntityManager;
        readonly ServiceLookups m_Lookups;

        public ServiceBuildingPass(EntityManager entityManager, ServiceLookups lookups)
        {
            m_EntityManager = entityManager;
            m_Lookups = lookups;
        }

        public PassResult Rewrite(NativeArray<Entity> services, short gracePeriod)
        {
            int changed = 0;
            int skipped = 0;
            foreach (Entity service in services)
            {
                try
                {
                    if (m_EntityManager.HasComponent<WorkProvider>(service) && RewriteOne(service, gracePeriod))
                    {
                        changed++;
                    }
                }
                catch (Exception)
                {
                    skipped++;
                }
            }
            return new PassResult(changed, skipped, 0);
        }

        bool RewriteOne(Entity service, short gracePeriod)
        {
            var prefabRefs = m_Lookups.PrefabRefs;
            var installedUpgrades = m_Lookups.InstalledUpgrades;
            var deleteds = m_Lookups.Deleteds;
            var workplaces = m_Lookups.Workplaces;
            var schools = m_Lookups.Schools;
            var students = m_Lookups.Students;
            int cap = Game.City.CityUtils.GetCityServiceWorkplaceMaxWorkers(service, ref prefabRefs, ref installedUpgrades, ref deleteds, ref workplaces, ref schools, ref students);
            WorkProvider provider = m_EntityManager.GetComponentData<WorkProvider>(service);
            if (cap <= 0 || provider.m_MaxWorkers == cap)
            {
                return false;
            }
            if (cap > provider.m_MaxWorkers)
            {
                provider.m_EfficiencyCooldown = (short)Math.Max((long)short.MinValue, provider.m_EfficiencyCooldown - gracePeriod);
            }
            provider.m_MaxWorkers = cap;
            m_EntityManager.SetComponentData(service, provider);
            return true;
        }
    }
}
