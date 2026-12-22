using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class AuthoredServices
    {
        readonly Dictionary<string, ServiceWorkers> m_Values = new Dictionary<string, ServiceWorkers>();

        public ServiceWorkers Capture(string prefabName, ServiceWorkers current)
        {
            ServiceWorkers authored;
            if (m_Values.TryGetValue(prefabName, out authored))
            {
                return authored;
            }
            m_Values[prefabName] = current;
            return current;
        }
    }
}
