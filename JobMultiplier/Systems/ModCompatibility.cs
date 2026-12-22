using Game.Modding;
using Game.SceneFlow;
using JobMultiplier.Core;

namespace JobMultiplier.Systems
{
    public static class ModCompatibility
    {
        public static bool IsRealisticWorkplacesLoaded()
        {
            ModManager manager = GameManager.instance?.modManager;
            if (manager == null)
            {
                return false;
            }
            foreach (ModManager.ModInfo info in manager)
            {
                if (info.isLoaded && (RealisticWorkplaces.Matches(info.name) || RealisticWorkplaces.Matches(info.assemblyFullName)))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
