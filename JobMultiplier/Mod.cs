using Colossal.IO.AssetDatabase;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.Simulation;
using Game.Prefabs;
using Game.SceneFlow;
using JobMultiplier.Core;
using JobMultiplier.Panel;
using JobMultiplier.Settings;
using JobMultiplier.Systems;

namespace JobMultiplier
{
    public class Mod : IMod
    {
        public static ILog Log = LogManager.GetLogger(nameof(JobMultiplier)).SetShowsErrorsInUI(false);

        public static string Version { get; } = typeof(Mod).Assembly.GetName().Version is System.Version v ? $"{v.Major}.{v.Minor}.{v.Build}" : "?";

        public static JobMultiplierSetting Setting { get; private set; }

        public static FactorTable Factors { get; } = new FactorTable();

        public static AuthoredServices<PrefabID> Authored { get; } = new AuthoredServices<PrefabID>();

        public void OnLoad(UpdateSystem updateSystem)
        {
            Log.Info($"{nameof(OnLoad)} v{Version}");
            try
            {
                RegisterSetting();
                updateSystem.UpdateAt<CityClassificationSystem>(SystemUpdatePhase.UIUpdate);
                updateSystem.UpdateAt<CityStatisticsUISystem>(SystemUpdatePhase.UIUpdate);
                updateSystem.UpdateAt<FactorPersistenceSystem>(SystemUpdatePhase.UIUpdate);
                updateSystem.UpdateAt<ServiceMultiplierSystem>(SystemUpdatePhase.UIUpdate);
                updateSystem.UpdateAt<CompanyRequestSystem>(SystemUpdatePhase.UIUpdate);
                updateSystem.UpdateAfter<CompanyMultiplierSystem, IndustrialAISystem>(SystemUpdatePhase.GameSimulation);
            }
            catch (System.Exception e)
            {
                Log.Error(e);
            }
        }

        void RegisterSetting()
        {
            Setting = new JobMultiplierSetting(this);
            Setting.RegisterInOptionsUI();
            GameManager.instance.localizationManager.AddSource("en-US", new LocaleEN(Setting));
            AssetDatabase.global.LoadSettings(nameof(JobMultiplier), Setting, new JobMultiplierSetting(this));
            Log.Info($"Settings: verbose log {Setting.VerboseLog}");
        }

        public void OnDispose()
        {
            Log.Info(nameof(OnDispose));
            Setting?.UnregisterInOptionsUI();
            Setting = null;
        }
    }
}
