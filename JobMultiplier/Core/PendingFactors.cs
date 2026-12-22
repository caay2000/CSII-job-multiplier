using System;

namespace JobMultiplier.Core
{
    public sealed class PendingFactors
    {
        const double Limit = 1000000;

        FactorTable m_Table = new FactorTable();
        FactorTable m_Applied = new FactorTable();

        public FactorTable Table => m_Table;

        public bool HasChanges => !m_Table.SameAs(m_Applied);

        public bool HasServiceChanges => !m_Table.SameServicesAs(m_Applied);

        public bool HasCompanyChanges => !m_Table.SameCompaniesAs(m_Applied);

        public void Committed(FactorTable applied)
        {
            m_Applied = applied.Copy();
        }

        public void Begin(FactorTable applied)
        {
            m_Applied = applied.Copy();
            m_Table = applied.Copy();
        }

        public void SetCategory(string category, double percent)
        {
            Category parsed;
            if (!Enum.TryParse(category, true, out parsed) || !IsNumber(percent))
            {
                return;
            }
            m_Table.SetCategoryFactor(parsed, Round(percent));
        }

        public void SetItem(string key, double percent)
        {
            if (JobCatalogue.Find(key) == null || !IsNumber(percent))
            {
                return;
            }
            m_Table.SetItemFactor(key, Round(percent));
        }

        public void ClearItem(string key)
        {
            if (JobCatalogue.Find(key) == null)
            {
                return;
            }
            m_Table.ClearItemFactor(key);
        }

        public void RestoreVanilla()
        {
            m_Table.Reset();
        }

        static bool IsNumber(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        static int Round(double percent)
        {
            return (int)Math.Round(Math.Max(-Limit, Math.Min(Limit, percent)));
        }
    }
}
