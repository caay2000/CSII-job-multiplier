using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;

namespace JobMultiplier.Settings
{
    [FileLocation(nameof(JobMultiplier))]
    [SettingsUIGroupOrder(kGroupGeneral)]
    [SettingsUIShowGroupName(kGroupGeneral)]
    public class JobMultiplierSetting : ModSetting
    {
        public const string kSection = "Main";
        public const string kGroupGeneral = "General";

        public JobMultiplierSetting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        [SettingsUISection(kSection, kGroupGeneral)]
        public bool VerboseLog { get; set; }

        public override void SetDefaults()
        {
            VerboseLog = false;
        }
    }
}
