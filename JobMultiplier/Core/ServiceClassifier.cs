using System.Collections.Generic;

namespace JobMultiplier.Core
{
    public sealed class ServiceClassifier
    {
        readonly IReadOnlyList<ServiceRule> m_Rules;

        public ServiceClassifier(IReadOnlyList<ServiceRule> rules)
        {
            m_Rules = rules;
        }

        public string Classify(ServiceTags tags)
        {
            foreach (ServiceRule rule in m_Rules)
            {
                if (rule.Matches(tags))
                {
                    return JobCatalogue.KeyOf(Category.Services, rule.Name);
                }
            }
            return JobCatalogue.KeyOf(Category.Services, ServiceRules.OtherName);
        }
    }
}
