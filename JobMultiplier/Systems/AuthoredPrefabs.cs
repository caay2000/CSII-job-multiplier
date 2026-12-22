using System.Collections.Generic;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class AuthoredPrefabs
    {
        readonly AuthoredServices<PrefabID> m_Store;
        readonly PrefabSystem m_Prefabs;
        readonly Dictionary<Entity, PrefabID> m_Ids = new Dictionary<Entity, PrefabID>();

        public AuthoredPrefabs(AuthoredServices<PrefabID> store, PrefabSystem prefabs)
        {
            m_Store = store;
            m_Prefabs = prefabs;
        }

        public ServiceWorkers Of(Entity prefab, WorkplaceData current)
        {
            return m_Store.Resolve(IdOf(prefab), new ServiceWorkers(current.m_MaxWorkers, current.m_MinimumWorkersLimit));
        }

        public bool WasScaled(Entity prefab)
        {
            return m_Store.WasScaled(IdOf(prefab));
        }

        public void Record(Entity prefab, ServiceWorkers written, bool scaled)
        {
            m_Store.Record(IdOf(prefab), written, scaled);
        }

        PrefabID IdOf(Entity prefab)
        {
            PrefabID id;
            if (!m_Ids.TryGetValue(prefab, out id))
            {
                id = m_Prefabs.GetPrefab<PrefabBase>(prefab).GetPrefabID();
                m_Ids[prefab] = id;
            }
            return id;
        }
    }
}
