using System.Collections.Generic;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class UpgradeTargets
    {
        readonly EntityManager m_EntityManager;
        readonly PrefabSystem m_Prefabs;
        readonly ServiceClassifier m_Classifier;
        readonly Dictionary<Entity, UpgradeTarget> m_ByUpgrade = new Dictionary<Entity, UpgradeTarget>();

        public UpgradeTargets(EntityManager entityManager, PrefabSystem prefabs, ServiceClassifier classifier)
        {
            m_EntityManager = entityManager;
            m_Prefabs = prefabs;
            m_Classifier = classifier;
        }

        public UpgradeTarget Of(Entity upgradePrefab)
        {
            UpgradeTarget cached;
            if (m_ByUpgrade.TryGetValue(upgradePrefab, out cached))
            {
                return cached;
            }
            var keys = new List<string>();
            if (m_EntityManager.HasBuffer<ServiceUpgradeBuilding>(upgradePrefab))
            {
                foreach (ServiceUpgradeBuilding building in m_EntityManager.GetBuffer<ServiceUpgradeBuilding>(upgradePrefab, true))
                {
                    keys.Add(BuildingItem(building.m_Building));
                }
            }
            else if (m_Prefabs.TryGetPrefab(upgradePrefab, out PrefabBase prefab) && prefab.TryGet(out Game.Prefabs.ServiceUpgrade upgrade) && upgrade.m_Buildings != null)
            {
                foreach (BuildingPrefab building in upgrade.m_Buildings)
                {
                    keys.Add(BuildingItem(building));
                }
            }
            if (keys.Count == 0 && WaterStations.IsNamed(m_Prefabs.GetPrefabName(upgradePrefab)))
            {
                keys.Add(m_Classifier.Classify(new ServiceTags().Add(WaterStations.ShipTag)));
            }
            UpgradeTarget target = UpgradeTarget.Of(keys);
            m_ByUpgrade[upgradePrefab] = target;
            return target;
        }

        string BuildingItem(Entity building)
        {
            return m_Classifier.Classify(ServiceTagReader.Read(m_EntityManager, building, m_Prefabs.GetPrefabName(building)));
        }

        string BuildingItem(BuildingPrefab building)
        {
            Entity entity;
            if (building == null || !m_Prefabs.TryGetEntity(building, out entity))
            {
                return null;
            }
            return BuildingItem(entity);
        }
    }
}
