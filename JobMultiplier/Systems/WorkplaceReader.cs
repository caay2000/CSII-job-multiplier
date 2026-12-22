using System.Collections.Generic;
using Game.Citizens;
using Game.Companies;
using Unity.Collections;
using Unity.Entities;
using JobMultiplier.Core;

namespace JobMultiplier.Systems
{
    public sealed class WorkplaceReader
    {
        readonly BufferLookup<Employee> m_Employees;
        readonly ComponentLookup<Citizen> m_Citizens;
        readonly ComponentLookup<FreeWorkplaces> m_Free;

        public WorkplaceReader(BufferLookup<Employee> employees, ComponentLookup<Citizen> citizens, ComponentLookup<FreeWorkplaces> free)
        {
            m_Employees = employees;
            m_Citizens = citizens;
            m_Free = free;
        }

        public WorkplaceCounts Read(Entity workplace, int gameMax, int current, bool isFixed)
        {
            var counts = new WorkplaceCounts { Buildings = 1, GameMax = gameMax, Current = current, IsFixed = isFixed };
            if (m_Employees.TryGetBuffer(workplace, out DynamicBuffer<Employee> employees))
            {
                counts.Occupied = employees.Length;
                foreach (Employee employee in employees)
                {
                    if (m_Citizens.TryGetComponent(employee.m_Worker, out Citizen citizen) && (citizen.m_State & CitizenFlags.Commuter) != 0)
                    {
                        counts.Outside++;
                    }
                }
            }
            if (m_Free.TryGetComponent(workplace, out FreeWorkplaces free))
            {
                counts.FreeUneducated = free.m_Uneducated + free.m_PoorlyEducated;
                counts.FreeEducated = free.m_Educated + free.m_WellEducated + free.m_HighlyEducated;
            }
            return counts;
        }
    }
}
