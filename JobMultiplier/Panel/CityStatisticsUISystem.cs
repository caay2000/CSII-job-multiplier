using System;
using Colossal.UI.Binding;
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

        ValueBinding<bool> m_Open;
        RawValueBinding m_City;
        RawValueBinding m_Items;
        CityStatisticsScan m_Scan;
        StatisticsReport m_Report;
        float m_NextRefresh;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Scan = new CityStatisticsScan(this);
            AddBinding(m_Open = new ValueBinding<bool>(Group, "open", false));
            AddBinding(new TriggerBinding<bool>(Group, "setOpen", SetOpen));
            AddBinding(m_City = new RawValueBinding(Group, "city", WriteCity));
            AddBinding(m_Items = new RawValueBinding(Group, "items", WriteItems));
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (!m_Open.value || UnityEngine.Time.realtimeSinceStartup < m_NextRefresh)
            {
                return;
            }
            m_NextRefresh = UnityEngine.Time.realtimeSinceStartup + kRefreshSeconds;
            try
            {
                Refresh();
            }
            catch (Exception e)
            {
                Mod.Log.Error(e, "City statistics refresh failed");
            }
        }

        void Refresh()
        {
            CompleteDependency();
            CityScan scan = m_Scan.Run();
            m_Report = StatisticsBuilder.Build(scan.Readings, Mod.Factors, scan.UnemployedTotal, scan.Unemployment);
            m_City.Update();
            m_Items.Update();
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
