using System.Collections.Generic;
using Game.Buildings;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public struct UpgradeShare
    {
        public UpgradeShare(string key, int workers)
        {
            Key = key;
            Workers = workers;
        }

        public string Key { get; }

        public int Workers { get; }
    }

    public sealed class UpgradeSplitter
    {
        readonly EntityManager m_EntityManager;
        readonly PrefabSystem m_Prefabs;
        readonly ServiceClassifier m_Classifier;
        readonly BufferLookup<InstalledUpgrade> m_InstalledUpgrades;
        readonly ComponentLookup<PrefabRef> m_PrefabRefs;
        readonly ComponentLookup<Game.Common.Deleted> m_Deleteds;
        readonly ComponentLookup<WorkplaceData> m_Workplaces;
        readonly Dictionary<Entity, string> m_ItemByUpgrade = new Dictionary<Entity, string>();

        public UpgradeSplitter(EntityManager entityManager, PrefabSystem prefabs, ServiceClassifier classifier, ServiceLookups lookups)
        {
            m_EntityManager = entityManager;
            m_Prefabs = prefabs;
            m_Classifier = classifier;
            m_InstalledUpgrades = lookups.InstalledUpgrades;
            m_PrefabRefs = lookups.PrefabRefs;
            m_Deleteds = lookups.Deleteds;
            m_Workplaces = lookups.Workplaces;
        }

        public IReadOnlyList<UpgradeShare> SharesAwayFrom(Entity owner, string ownerKey)
        {
            var shares = new List<UpgradeShare>();
            if (!m_InstalledUpgrades.TryGetBuffer(owner, out DynamicBuffer<InstalledUpgrade> upgrades))
            {
                return shares;
            }
            foreach (InstalledUpgrade installed in upgrades)
            {
                if (!m_PrefabRefs.HasComponent(installed.m_Upgrade) || m_Deleteds.HasComponent(installed.m_Upgrade))
                {
                    continue;
                }
                Entity upgradePrefab = m_PrefabRefs[installed.m_Upgrade].m_Prefab;
                if (!m_Workplaces.HasComponent(upgradePrefab))
                {
                    continue;
                }
                string key = ItemOf(upgradePrefab);
                if (key != null && key != ownerKey)
                {
                    shares.Add(new UpgradeShare(key, m_Workplaces[upgradePrefab].m_MaxWorkers));
                }
            }
            return shares;
        }

        string ItemOf(Entity upgradePrefab)
        {
            if (m_ItemByUpgrade.TryGetValue(upgradePrefab, out string cached))
            {
                return cached;
            }
            var keys = new List<string>();
            if (m_Prefabs.TryGetPrefab(upgradePrefab, out PrefabBase prefab) && prefab.TryGet(out Game.Prefabs.ServiceUpgrade upgrade) && upgrade.m_Buildings != null)
            {
                foreach (BuildingPrefab building in upgrade.m_Buildings)
                {
                    keys.Add(BuildingItem(building));
                }
            }
            string key = UpgradeAssignment.ItemOf(keys);
            m_ItemByUpgrade[upgradePrefab] = key;
            return key;
        }

        string BuildingItem(BuildingPrefab building)
        {
            if (building == null || !m_Prefabs.TryGetEntity(building, out Entity entity))
            {
                return null;
            }
            return m_Classifier.Classify(ServiceTagReader.Read(m_EntityManager, entity));
        }
    }
}
