using System;
using Colossal.Serialization.Entities;
using Colossal.UI.Binding;
using Game;
using Game.SceneFlow;
using Game.UI;
using JobMultiplier.Core;
using JobMultiplier.Systems;
using UnityEngine;

namespace JobMultiplier.Panel
{
    public partial class CityStatisticsUISystem : UISystemBase
    {
        public const string Group = "JobMultiplier.Statistics";
        const float kRefreshSeconds = 3f;
        const float kLogSeconds = 60f;

        ValueBinding<bool> m_Open;
        RawValueBinding m_City;
        RawValueBinding m_Items;
        CityStatisticsScan m_Scan;
        StatisticsReport m_Report;
        float m_NextRefresh;
        float m_NextLog;
        bool m_InGame;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Scan = new CityStatisticsScan(this);
            AddBinding(m_Open = new ValueBinding<bool>(Group, "open", false));
            AddBinding(new TriggerBinding<bool>(Group, "setOpen", SetOpen));
            AddBinding(m_City = new RawValueBinding(Group, "city", WriteCity));
            AddBinding(m_Items = new RawValueBinding(Group, "items", WriteItems));
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            m_InGame = mode == GameMode.Game;
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);
            m_InGame = false;
            m_Report = null;
            m_NextRefresh = 0f;
            m_Open.Update(false);
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            float now = UnityEngine.Time.realtimeSinceStartup;
            if (!m_InGame || !m_Open.value || now < m_NextRefresh)
            {
                return;
            }
            m_NextRefresh = now + kRefreshSeconds;
            try
            {
                Refresh(now);
            }
            catch (Exception e)
            {
                Mod.Log.Error(e, "City statistics refresh failed");
            }
        }

        void Refresh(float now)
        {
            CompleteDependency();
            CityScan scan = m_Scan.Run(false);
            m_Report = StatisticsBuilder.Build(scan.Readings, Mod.Factors, scan.UnemployedTotal, scan.Unemployment);
            m_City.Update();
            m_Items.Update();
            if (now >= m_NextLog)
            {
                m_NextLog = now + kLogSeconds;
                Mod.Log.Info($"City statistics refresh took {scan.ScanMilliseconds:F1} ms");
            }
        }

        void SetOpen(bool open)
        {
            m_Open.Update(open);
            m_NextRefresh = 0f;
        }

        void WriteCity(IJsonWriter writer)
        {
            CityStatisticsWriter.WriteCity(writer, m_Report?.City ?? new CityTotals());
        }

        void WriteItems(IJsonWriter writer)
        {
            CityStatisticsWriter.WriteItems(writer, m_Report?.Items ?? new ItemTotals());
        }
    }
}
