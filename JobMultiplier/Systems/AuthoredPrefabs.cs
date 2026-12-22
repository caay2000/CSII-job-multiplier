using System;
using System.Collections.Generic;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class AuthoredPrefabs
    {
        readonly AuthoredServices m_Store;
        readonly Func<Entity, string> m_PrefabName;
        readonly Dictionary<Entity, ServiceWorkers> m_ByPrefab = new Dictionary<Entity, ServiceWorkers>();

        public AuthoredPrefabs(AuthoredServices store, Func<Entity, string> prefabName)
        {
            m_Store = store;
            m_PrefabName = prefabName;
        }

        public ServiceWorkers Of(Entity prefab, WorkplaceData current)
        {
            ServiceWorkers authored;
            if (m_ByPrefab.TryGetValue(prefab, out authored))
            {
                return authored;
            }
            authored = m_Store.Capture(m_PrefabName(prefab), new ServiceWorkers(current.m_MaxWorkers, current.m_MinimumWorkersLimit));
            m_ByPrefab[prefab] = authored;
            return authored;
        }
    }
}
