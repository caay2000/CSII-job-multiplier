using Game.Buildings;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class ServicePrefabPass
    {
        readonly EntityManager m_EntityManager;
        readonly ServiceClassifier m_Classifier;
        readonly AuthoredPrefabs m_Authored;
        readonly UpgradeTargets m_Targets;

        public ServicePrefabPass(EntityManager entityManager, ServiceClassifier classifier, AuthoredPrefabs authored, UpgradeTargets targets)
        {
            m_EntityManager = entityManager;
            m_Classifier = classifier;
            m_Authored = authored;
            m_Targets = targets;
        }

        public int Rewrite(NativeArray<Entity> buildingPrefabs, NativeArray<Entity> upgradePrefabs, FactorTable factors)
        {
            int changed = 0;
            foreach (Entity prefab in buildingPrefabs)
            {
                changed += RewriteBuilding(prefab, factors);
            }
            foreach (Entity prefab in upgradePrefabs)
            {
                changed += RewriteUpgrade(prefab, factors);
            }
            return changed;
        }

        int RewriteBuilding(Entity prefab, FactorTable factors)
        {
            WorkplaceData data = m_EntityManager.GetComponentData<WorkplaceData>(prefab);
            ServiceWorkers authored = m_Authored.Of(prefab, data);
            string key = m_Classifier.Classify(ServiceTagReader.Read(m_EntityManager, prefab));
            return Write(prefab, data, authored.Scaled(ServiceFactors.ForBuilding(key, factors)));
        }

        int RewriteUpgrade(Entity prefab, FactorTable factors)
        {
            WorkplaceData data = m_EntityManager.GetComponentData<WorkplaceData>(prefab);
            ServiceWorkers authored = m_Authored.Of(prefab, data);
            return Write(prefab, data, authored.Scaled(ServiceFactors.ForUpgrade(m_Targets.Of(prefab), factors)));
        }

        int Write(Entity prefab, WorkplaceData data, ServiceWorkers target)
        {
            if (data.m_MaxWorkers == target.Max && data.m_MinimumWorkersLimit == target.MinimumLimit)
            {
                return 0;
            }
            data.m_MaxWorkers = target.Max;
            data.m_MinimumWorkersLimit = target.MinimumLimit;
            m_EntityManager.SetComponentData(prefab, data);
            return 1;
        }
    }
}
