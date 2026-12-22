using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class AuthoredServices<TKey>
    {
        readonly Dictionary<TKey, Entry> m_Entries = new Dictionary<TKey, Entry>();

        public ServiceWorkers Resolve(TKey key, ServiceWorkers current)
        {
            Entry entry;
            if (m_Entries.TryGetValue(key, out entry) && entry.Written.HasValue && entry.Written.Value.Equals(current))
            {
                return entry.Authored;
            }
            m_Entries[key] = new Entry(current);
            return current;
        }

        public bool WasScaled(TKey key)
        {
            Entry entry;
            return m_Entries.TryGetValue(key, out entry) && entry.WasScaled;
        }

        public void Record(TKey key, ServiceWorkers written, bool scaled)
        {
            Entry entry;
            if (!m_Entries.TryGetValue(key, out entry))
            {
                entry = new Entry(written);
            }
            entry.Written = written;
            entry.WasScaled = scaled;
            m_Entries[key] = entry;
        }

        sealed class Entry
        {
            public Entry(ServiceWorkers authored)
            {
                Authored = authored;
            }

            public ServiceWorkers Authored { get; }

            public ServiceWorkers? Written { get; set; }

            public bool WasScaled { get; set; }
        }
    }
}
