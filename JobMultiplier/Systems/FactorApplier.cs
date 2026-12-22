using Unity.Entities;

namespace JobMultiplier.Systems
{
    public static class FactorApplier
    {
        public static void RequestAll(World world)
        {
            world.GetOrCreateSystemManaged<ServiceMultiplierSystem>().Request();
            world.GetOrCreateSystemManaged<CompanyMultiplierSystem>().Request();
        }
    }
}
