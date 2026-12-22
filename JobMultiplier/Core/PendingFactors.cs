using System;

namespace JobMultiplier.Core
{
    public sealed class PendingFactors
    {
        const double Limit = 1000000;

        FactorTable m_Table = new FactorTable();

        public FactorTable Table => m_Table;

        public bool HasChanges { get; private set; }

        public void Begin(FactorTable applied)
        {
            m_Table = applied.Copy();
            HasChanges = false;
        }

        public void SetCategory(string category, double percent)
        {
            Category parsed;
            if (!Enum.TryParse(category, true, out parsed) || !IsNumber(percent))
            {
                return;
            }
            m_Table.SetCategoryFactor(parsed, Round(percent));
            HasChanges = true;
        }

        public void SetItem(string key, double percent)
        {
            if (JobCatalogue.Find(key) == null || !IsNumber(percent))
            {
                return;
            }
            m_Table.SetItemFactor(key, Round(percent));
            HasChanges = true;
        }

        public void ClearItem(string key)
        {
            if (JobCatalogue.Find(key) == null)
            {
                return;
            }
            m_Table.ClearItemFactor(key);
            HasChanges = true;
        }

        public void RestoreVanilla()
        {
            m_Table.Reset();
            HasChanges = true;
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
