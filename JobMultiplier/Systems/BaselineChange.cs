using Unity.Entities;

namespace JobMultiplier.Systems
{
    public struct BaselineChange
    {
        public BaselineChange(Entity company, Entity property, int original, bool remove)
        {
            Company = company;
            Property = property;
            Original = original;
            Remove = remove;
        }

        public Entity Company { get; }

        public Entity Property { get; }

        public int Original { get; }

        public bool Remove { get; }
    }
}
