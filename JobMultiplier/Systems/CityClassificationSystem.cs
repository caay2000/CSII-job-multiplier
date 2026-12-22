using System;
using Colossal.Serialization.Entities;
using Game;
using Game.SceneFlow;
using JobMultiplier.Core;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public partial class CityClassificationSystem : GameSystemBase
    {
        CityStatisticsScan m_Scan;
        bool m_Pending;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Scan = new CityStatisticsScan(this);
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            m_Pending = mode == GameMode.Game;
        }

        protected override void OnUpdate()
        {
            if (!m_Pending)
            {
                return;
            }
            m_Pending = false;
            try
            {
                Classify();
            }
            catch (Exception e)
            {
                Mod.Log.Error(e, "City classification failed");
            }
        }

        void Classify()
        {
            if (ModCompatibility.IsRealisticWorkplacesLoaded())
            {
                Mod.Log.Warn("Realistic Workplaces and Households is loaded: Job Multiplier does not support it. This classification only reads the city.");
            }
            CompleteDependency();
            CityScan scan = m_Scan.Run(Mod.Factors, Mod.Setting != null && Mod.Setting.VerboseLog);
            Mod.Log.Info($"City statistics scanned in {scan.ScanMilliseconds:F1} ms");
            if (scan.Skipped > 0)
            {
                Mod.Log.Warn($"{scan.Skipped} buildings could not be read and are missing from the totals");
            }
            StatisticsReport report = StatisticsBuilder.Build(scan.Readings, Mod.Factors, scan.UnemployedTotal, scan.Unemployment);
            Mod.Log.Info("City statistics (read-only), one line per catalogue item:");
            foreach (string line in ClassificationReport.Lines(report, scan.UnclassifiedCompanies, scan.UnclassifiedServices))
            {
                Mod.Log.Info(line);
            }
        }
    }
}
