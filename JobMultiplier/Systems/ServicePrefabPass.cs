using System;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class ServicePrefabPass
    {
        readonly EntityManager m_EntityManager;
        readonly PrefabSystem m_Prefabs;
        readonly ServiceClassifier m_Classifier;
        readonly AuthoredPrefabs m_Authored;
        readonly UpgradeTargets m_Targets;

        public ServicePrefabPass(EntityManager entityManager, PrefabSystem prefabs, ServiceClassifier classifier, AuthoredPrefabs authored, UpgradeTargets targets)
        {
            m_EntityManager = entityManager;
            m_Prefabs = prefabs;
            m_Classifier = classifier;
            m_Authored = authored;
            m_Targets = targets;
        }

        public PassResult Rewrite(NativeArray<Entity> buildingPrefabs, NativeArray<Entity> upgradePrefabs, FactorTable factors)
        {
            int changed = 0;
            int skipped = 0;
            foreach (Entity prefab in buildingPrefabs)
            {
                try
                {
                    changed += RewriteBuilding(prefab, factors);
                }
                catch (Exception)
                {
                    skipped++;
                }
            }
            foreach (Entity prefab in upgradePrefabs)
            {
                try
                {
                    changed += RewriteUpgrade(prefab, factors);
                }
                catch (Exception)
                {
                    skipped++;
                }
            }
            return new PassResult(changed, skipped, upgradePrefabs.Length);
        }

        int RewriteBuilding(Entity prefab, FactorTable factors)
        {
            string key = m_Classifier.Classify(ServiceTagReader.Read(m_EntityManager, prefab, m_Prefabs.GetPrefabName(prefab)));
            return Apply(prefab, ServiceFactors.ForBuilding(key, factors));
        }

        int RewriteUpgrade(Entity prefab, FactorTable factors)
        {
            return Apply(prefab, ServiceFactors.ForUpgrade(m_Targets.Of(prefab), factors));
        }

        int Apply(Entity prefab, int factor)
        {
            bool wasScaled = m_Authored.WasScaled(prefab);
            if (!ServiceFactors.NeedsWrite(factor, wasScaled))
            {
                return 0;
            }
            WorkplaceData data = m_EntityManager.GetComponentData<WorkplaceData>(prefab);
            ServiceWorkers target = m_Authored.Of(prefab, data).Scaled(factor);
            int changed = 0;
            if (data.m_MaxWorkers != target.Max || data.m_MinimumWorkersLimit != target.MinimumLimit)
            {
                data.m_MaxWorkers = target.Max;
                data.m_MinimumWorkersLimit = target.MinimumLimit;
                m_EntityManager.SetComponentData(prefab, data);
                changed = 1;
            }
            m_Authored.Record(prefab, target, factor != FactorRules.Neutral);
            return changed;
        }
    }
}
