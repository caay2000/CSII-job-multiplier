namespace JobMultiplier.Core
{
    public sealed class ServiceRule
    {
        public ServiceRule(string name, params string[] anyOfTags)
        {
            Name = name;
            AnyOfTags = anyOfTags;
        }

        public string Name { get; }

        public string[] AnyOfTags { get; }

        public bool Matches(ServiceTags tags)
        {
            foreach (string tag in AnyOfTags)
            {
                if (tags.Contains(tag))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
