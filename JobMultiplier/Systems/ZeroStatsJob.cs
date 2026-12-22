using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace JobMultiplier.Systems
{
    [BurstCompile]
    public struct ZeroStatsJob : IJob
    {
        public NativeArray<long> m_Stats;

        public void Execute()
        {
            for (int i = 0; i < m_Stats.Length; i++)
            {
                m_Stats[i] = 0;
            }
        }
    }
}
