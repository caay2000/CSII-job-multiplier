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

        public bool SameAs(FactorTable other)
        {
            foreach (Category category in Enum.GetValues(typeof(Category)))
            {
                if (m_CategoryFactors[category] != other.m_CategoryFactors[category])
                {
                    return false;
                }
            }
            if (m_ItemFactors.Count != other.m_ItemFactors.Count)
            {
                return false;
            }
            foreach (KeyValuePair<string, int> pair in m_ItemFactors)
            {
                int otherFactor;
                if (!other.m_ItemFactors.TryGetValue(pair.Key, out otherFactor) || otherFactor != pair.Value)
                {
                    return false;
                }
            }
            return true;
        }

        public void Reset()
        {
            m_ItemFactors.Clear();
            foreach (Category category in new List<Category>(m_CategoryFactors.Keys))
            {
                m_CategoryFactors[category] = FactorRules.Neutral;
            }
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
