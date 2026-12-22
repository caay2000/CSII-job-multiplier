using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class ServiceTags
    {
        readonly HashSet<string> m_Tags = new HashSet<string>();

        public ServiceTags Add(string tag)
        {
            m_Tags.Add(tag);
            return this;
        }

        public bool Contains(string tag)
        {
            return m_Tags.Contains(tag);
        }
    }
}
