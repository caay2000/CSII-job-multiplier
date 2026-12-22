using System.Text;

namespace JobMultiplier.Core
{
    public static class RealisticWorkplaces
    {
        const string kKey = "realisticworkplaces";

        public static bool Matches(string modName)
        {
            if (string.IsNullOrEmpty(modName))
            {
                return false;
            }
            var normalized = new StringBuilder(modName.Length);
            foreach (char c in modName)
            {
                if (char.IsLetterOrDigit(c))
                {
                    normalized.Append(char.ToLowerInvariant(c));
                }
            }
            return normalized.ToString().Contains(kKey);
        }
    }
}
