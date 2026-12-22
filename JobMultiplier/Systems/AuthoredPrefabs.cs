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
        readonly EntityManager m_EntityManager;
        readonly Dictionary<Entity, PrefabID> m_Ids = new Dictionary<Entity, PrefabID>();
        readonly HashSet<PrefabID> m_Touched = new HashSet<PrefabID>();

        public AuthoredPrefabs(AuthoredServices<PrefabID> store, PrefabSystem prefabs, EntityManager entityManager)
        {
            m_Store = store;
            m_Prefabs = prefabs;
            m_EntityManager = entityManager;
        }

        public ServiceWorkers Of(Entity prefab, WorkplaceData current)
        {
            var currentWorkers = new ServiceWorkers(current.m_MaxWorkers, current.m_MinimumWorkersLimit);
            PrefabID id;
            return IsTracked(prefab, out id) ? m_Store.Resolve(id, currentWorkers) : currentWorkers;
        }

        public bool Touch(Entity prefab, int factor)
        {
            PrefabID id;
            if (!IsTracked(prefab, out id))
            {
                return false;
            }
            bool needs = ServiceFactors.NeedsWrite(factor, m_Store.WasScaled(id));
            if (needs)
            {
                m_Touched.Add(id);
            }
            return needs;
        }

        public bool WasTouched(Entity prefab)
        {
            PrefabID id;
            return IsTracked(prefab, out id) && m_Touched.Contains(id);
        }

        public void Record(Entity prefab, ServiceWorkers written, bool scaled)
        {
            PrefabID id;
            if (IsTracked(prefab, out id))
            {
                m_Store.Record(id, written, scaled);
            }
        }

        bool IsTracked(Entity prefab, out PrefabID id)
        {
            id = default(PrefabID);
            if (m_EntityManager.HasComponent<PrefabData>(prefab) && m_EntityManager.GetComponentData<PrefabData>(prefab).m_Index < 0)
            {
                return false;
            }
            if (!m_Ids.TryGetValue(prefab, out id))
            {
                id = m_Prefabs.GetPrefab<PrefabBase>(prefab).GetPrefabID();
                m_Ids[prefab] = id;
            }
            return true;
        }
    }
}
