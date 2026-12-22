using Game.Companies;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public static class CompanyPrefabKeys
    {
        public static string KeyOf(EntityManager entityManager, Entity prefab)
        {
            bool commerce = entityManager.HasComponent<ServiceCompanyData>(prefab);
            bool storage = entityManager.HasComponent<StorageCompanyData>(prefab);
            bool extractor = entityManager.HasComponent<ExtractorCompanyData>(prefab);
            IndustrialProcessData process;
            string resource = ComponentReads.TryGet(entityManager, prefab, out process) ? process.m_Output.m_Resource.ToString() : string.Empty;
            return CompanyClassifier.Classify(new CompanyFacts(commerce, storage, extractor, resource));
        }
    }
}
