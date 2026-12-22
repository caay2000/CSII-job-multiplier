using Game.Companies;
using Game.Citizens;
using Game.Economy;
using Game.Prefabs;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class WorkplaceReader
    {
        const int kLevels = 5;

        readonly BufferLookup<Employee> m_Employees;
        readonly ComponentLookup<Citizen> m_Citizens;

        public WorkplaceReader(BufferLookup<Employee> employees, ComponentLookup<Citizen> citizens)
        {
            m_Employees = employees;
            m_Citizens = citizens;
        }

        public WorkplaceCounts Read(Entity workplace, WorkplaceFacts facts)
        {
            var counts = new WorkplaceCounts { Buildings = 1, GameMax = facts.GameMax, Current = facts.Current, IsFixed = facts.IsFixed };
            int[] employedByLevel = new int[kLevels];
            if (m_Employees.TryGetBuffer(workplace, out DynamicBuffer<Employee> employees))
            {
                counts.Occupied = employees.Length;
                foreach (Employee employee in employees)
                {
                    employedByLevel[System.Math.Min(kLevels - 1, (int)employee.m_Level)]++;
                    if (m_Citizens.TryGetComponent(employee.m_Worker, out Citizen citizen) && (citizen.m_State & CitizenFlags.Commuter) != 0)
                    {
                        counts.Outside++;
                    }
                }
            }
            if (facts.Data.HasValue)
            {
                var complexity = facts.Data.Value.m_Complexity;
                int buildingLevel = facts.BuildingLevel;
                counts.Slots = new WorkplaceSlots(jobs => SlotsOf(jobs, complexity, buildingLevel), employedByLevel);
            }
            return counts;
        }

        static int[] SlotsOf(int jobs, WorkplaceComplexity complexity, int buildingLevel)
        {
            Workplaces slots = EconomyUtils.CalculateNumberOfWorkplaces(jobs, complexity, buildingLevel);
            var perLevel = new int[kLevels];
            for (int level = 0; level < kLevels; level++)
            {
                perLevel[level] = slots[level];
            }
            return perLevel;
        }
    }
}
