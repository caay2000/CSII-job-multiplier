using Game;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public partial class CompanyRequestSystem : GameSystemBase
    {
        protected override void OnUpdate()
        {
            World.GetOrCreateSystemManaged<CompanyMultiplierSystem>().RunRequest();
        }
    }
}
