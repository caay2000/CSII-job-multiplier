using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class ItemTotals
    {
        readonly Dictionary<string, ItemFigures> m_Items = new Dictionary<string, ItemFigures>();

        public void Add(WorkplaceReading reading, PreviewFigures preview)
        {
            ItemFigures figures;
            if (!m_Items.TryGetValue(reading.Key, out figures))
            {
                figures = new ItemFigures();
                m_Items[reading.Key] = figures;
            }
            figures.Add(reading, preview);
        }

        public ItemFigures Get(string key)
        {
            ItemFigures figures;
            return m_Items.TryGetValue(key, out figures) ? figures : new ItemFigures();
        }
    }
}
