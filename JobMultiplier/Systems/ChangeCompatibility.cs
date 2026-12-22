using System;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public static class ChangeCompatibility
    {
        const string kOverrideType = "ChangeCompany.WorkplacesOverride";

        public static ComponentType? FindWorkplacesOverride()
        {
            try
            {
                foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
                {
                    Type type = assembly.GetType(kOverrideType, false);
                    if (type != null)
                    {
                        return ComponentType.ReadOnly(type);
                    }
                }
            }
            catch (Exception e)
            {
                Mod.Log.Warn($"Change Company lookup failed: {e.Message}");
            }
            return null;
        }
    }
}
