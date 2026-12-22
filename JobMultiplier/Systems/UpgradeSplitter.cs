using System.Collections.Generic;
using Game.Buildings;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public struct UpgradeShare
    {
        public UpgradeShare(string key, int workers, FactorScope scope)
        {
            Key = key;
            Workers = workers;
            Scope = scope;
        }

        public string Key { get; }

        public int Workers { get; }

        public FactorScope Scope { get; }
    }

    public struct InstalledService
    {
        public InstalledService(ServiceWorkers authored, UpgradeTarget target)
        {
            Authored = authored;
            Target = target;
        }

        public ServiceWorkers Authored { get; }

        public UpgradeTarget Target { get; }
    }

    public sealed class UpgradeSplitter
    {
        readonly AuthoredPrefabs m_Authored;
        readonly UpgradeTargets m_Targets;
        readonly ServiceLookups m_Lookups;

        public UpgradeSplitter(AuthoredPrefabs authored, UpgradeTargets targets, ServiceLookups lookups)
        {
            m_Authored = authored;
            m_Targets = targets;
            m_Lookups = lookups;
        }

        public List<InstalledService> InstalledOf(Entity owner)
        {
            var installed = new List<InstalledService>();
            if (!m_Lookups.InstalledUpgrades.TryGetBuffer(owner, out DynamicBuffer<InstalledUpgrade> upgrades))
            {
                return installed;
            }
            foreach (InstalledUpgrade upgrade in upgrades)
            {
                if (!m_Lookups.PrefabRefs.HasComponent(upgrade.m_Upgrade) || m_Lookups.Deleteds.HasComponent(upgrade.m_Upgrade))
                {
                    continue;
                }
                Entity upgradePrefab = m_Lookups.PrefabRefs[upgrade.m_Upgrade].m_Prefab;
                if (!m_Lookups.Workplaces.HasComponent(upgradePrefab))
                {
                    continue;
                }
                ServiceWorkers authored = m_Authored.Of(upgradePrefab, m_Lookups.Workplaces[upgradePrefab]);
                installed.Add(new InstalledService(authored, m_Targets.Of(upgradePrefab)));
            }
            return installed;
        }

        public List<UpgradeShare> SharesAwayFrom(string ownerKey, List<InstalledService> installed)
        {
            var shares = new List<UpgradeShare>();
            foreach (InstalledService upgrade in installed)
            {
                if (upgrade.Target.Kind == UpgradeTargetKind.Item && upgrade.Target.Key == ownerKey)
                {
                    continue;
                }
                if (upgrade.Target.Kind == UpgradeTargetKind.Item)
                {
                    shares.Add(new UpgradeShare(upgrade.Target.Key, upgrade.Authored.Max, FactorScope.Item));
                }
                else
                {
                    shares.Add(new UpgradeShare(ownerKey, upgrade.Authored.Max, FactorScope.ServicesCategory));
                }
            }
            return shares;
        }
    }
}
