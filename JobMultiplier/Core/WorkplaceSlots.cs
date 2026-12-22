using System;

namespace JobMultiplier.Core
{
    public struct WorkplaceSlots
    {
        public const int Levels = 5;
        const int FirstEducated = 2;

        readonly Func<int, int[]> m_SlotsFor;
        readonly int[] m_Employed;

        public WorkplaceSlots(Func<int, int[]> slotsFor, int[] employed)
        {
            m_SlotsFor = slotsFor;
            m_Employed = employed ?? new int[Levels];
        }

        public int FreeUneducated(int jobs)
        {
            return Free(jobs, 0, FirstEducated - 1);
        }

        public int FreeEducated(int jobs)
        {
            return Free(jobs, FirstEducated, Levels - 1);
        }

        public WorkplaceSlots Portion(double fraction)
        {
            if (m_SlotsFor == null || fraction <= 0)
            {
                return default(WorkplaceSlots);
            }
            var employed = new int[Levels];
            for (int level = 0; level < Levels; level++)
            {
                employed[level] = (int)Math.Floor(EmployedAt(level) * fraction);
            }
            Func<int, int[]> whole = m_SlotsFor;
            return new WorkplaceSlots(jobs => Scaled(whole((int)Math.Round(jobs / fraction)), fraction), employed);
        }

        int Free(int jobs, int from, int to)
        {
            if (m_SlotsFor == null)
            {
                return 0;
            }
            int[] slots = m_SlotsFor(Math.Max(0, jobs));
            int free = 0;
            for (int level = from; level <= to; level++)
            {
                free += Math.Max(0, slots[level] - EmployedAt(level));
            }
            return free;
        }

        int EmployedAt(int level)
        {
            return m_Employed == null ? 0 : m_Employed[level];
        }

        static int[] Scaled(int[] slots, double fraction)
        {
            var scaled = new int[Levels];
            for (int level = 0; level < Levels; level++)
            {
                scaled[level] = (int)Math.Floor(slots[level] * fraction);
            }
            return scaled;
        }
    }
}
