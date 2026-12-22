using System.Collections.Generic;
using Colossal;

namespace JobMultiplier.Settings
{
    public class LocaleEN : IDictionarySource
    {
        readonly JobMultiplierSetting m_Setting;

        public LocaleEN(JobMultiplierSetting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors, Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "Job Multiplier" },
                { m_Setting.GetOptionTabLocaleID(JobMultiplierSetting.kSection), "Main" },
                { m_Setting.GetOptionGroupLocaleID(JobMultiplierSetting.kGroupGeneral), "General" },
                { m_Setting.GetOptionLabelLocaleID(nameof(JobMultiplierSetting.VerboseLog)), "Verbose log" },
                { m_Setting.GetOptionDescLocaleID(nameof(JobMultiplierSetting.VerboseLog)), "Write one line per city service building to the Job Multiplier log when a city loads." },
            };
        }

        public void Unload()
        {
        }
    }
}
