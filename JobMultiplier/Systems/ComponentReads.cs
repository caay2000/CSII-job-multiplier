using Unity.Entities;

namespace JobMultiplier.Systems
{
    public static class ComponentReads
    {
        public static bool TryGet<T>(EntityManager entityManager, Entity entity, out T value) where T : unmanaged, IComponentData
        {
            if (entityManager.HasComponent<T>(entity))
            {
                value = entityManager.GetComponentData<T>(entity);
                return true;
            }
            value = default(T);
            return false;
        }
    }
}
