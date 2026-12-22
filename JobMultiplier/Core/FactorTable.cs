using System;
using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class FactorTable
    {
        readonly Dictionary<Category, int> m_CategoryFactors = new Dictionary<Category, int>();
        readonly Dictionary<string, int> m_ItemFactors = new Dictionary<string, int>();

        public FactorTable()
        {
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                m_CategoryFactors[category] = FactorRules.Neutral;
            }
        }

        public int CategoryFactor(Category category)
        {
            return m_CategoryFactors[category];
        }

        public void SetCategoryFactor(Category category, int percent)
        {
            m_CategoryFactors[category] = FactorRules.Normalize(percent);
        }

        public bool HasItemFactor(string key)
        {
            return m_ItemFactors.ContainsKey(RequireItem(key).Key);
        }

        public void SetItemFactor(string key, int percent)
        {
            m_ItemFactors[RequireItem(key).Key] = FactorRules.Normalize(percent);
        }

        public void ClearItemFactor(string key)
        {
            m_ItemFactors.Remove(RequireItem(key).Key);
        }

        public int EffectiveFactor(string key)
        {
            CatalogueItem item = RequireItem(key);
            int itemFactor;
            return m_ItemFactors.TryGetValue(item.Key, out itemFactor) ? itemFactor : m_CategoryFactors[item.Category];
        }

        public FactorTable Copy()
        {
            var copy = new FactorTable();
            foreach (KeyValuePair<Category, int> pair in m_CategoryFactors)
            {
                copy.m_CategoryFactors[pair.Key] = pair.Value;
            }
            foreach (KeyValuePair<string, int> pair in m_ItemFactors)
            {
                copy.m_ItemFactors[pair.Key] = pair.Value;
            }
            return copy;
        }

        public IEnumerable<KeyValuePair<string, int>> ItemOverrides => m_ItemFactors;

        public bool SameAs(FactorTable other)
        {
            return SameWhere(other, category => true);
        }

        public bool SameServicesAs(FactorTable other)
        {
            return SameWhere(other, category => category == Category.Services);
        }

        public bool SameCompaniesAs(FactorTable other)
        {
            return SameWhere(other, category => category != Category.Services);
        }

        public void CopyServicesFrom(FactorTable source)
        {
            CopyWhere(source, category => category == Category.Services);
        }

        bool SameWhere(FactorTable other, Func<Category, bool> include)
        {
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                if (include(category) && m_CategoryFactors[category] != other.m_CategoryFactors[category])
                {
                    return false;
                }
            }
            return SameItems(m_ItemFactors, other.m_ItemFactors, include) && SameItems(other.m_ItemFactors, m_ItemFactors, include);
        }

        static bool SameItems(Dictionary<string, int> from, Dictionary<string, int> to, Func<Category, bool> include)
        {
            foreach (KeyValuePair<string, int> pair in from)
            {
                if (!include(JobCatalogue.Find(pair.Key).Category))
                {
                    continue;
                }
                int otherFactor;
                if (!to.TryGetValue(pair.Key, out otherFactor) || otherFactor != pair.Value)
                {
                    return false;
                }
            }
            return true;
        }

        void CopyWhere(FactorTable source, Func<Category, bool> include)
        {
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                if (include(category))
                {
                    m_CategoryFactors[category] = source.m_CategoryFactors[category];
                }
            }
            foreach (string key in new List<string>(m_ItemFactors.Keys))
            {
                if (include(JobCatalogue.Find(key).Category))
                {
                    m_ItemFactors.Remove(key);
                }
            }
            foreach (KeyValuePair<string, int> pair in source.m_ItemFactors)
            {
                if (include(JobCatalogue.Find(pair.Key).Category))
                {
                    m_ItemFactors[pair.Key] = pair.Value;
                }
            }
        }

        public void Reset()
        {
            m_ItemFactors.Clear();
            foreach (Category category in new List<Category>(m_CategoryFactors.Keys))
            {
                m_CategoryFactors[category] = FactorRules.Neutral;
            }
        }

        public void CopyFrom(FactorTable source)
        {
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                m_CategoryFactors[category] = source.m_CategoryFactors[category];
            }
            m_ItemFactors.Clear();
            foreach (KeyValuePair<string, int> pair in source.m_ItemFactors)
            {
                m_ItemFactors[pair.Key] = pair.Value;
            }
        }

        public void ResetServices()
        {
            CopyWhere(new FactorTable(), category => category == Category.Services);
        }

        static CatalogueItem RequireItem(string key)
        {
            CatalogueItem item = JobCatalogue.Find(key);
            if (item == null)
            {
                throw new ArgumentException("Unknown catalogue item: " + key, nameof(key));
            }
            return item;
        }
    }
}
