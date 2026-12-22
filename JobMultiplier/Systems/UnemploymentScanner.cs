using Game.Citizens;
using Game.Objects;
using JobMultiplier.Core;
using Unity.Collections;
using Unity.Entities;

namespace JobMultiplier.Systems
{
    public sealed class UnemploymentScanner
    {
        readonly SystemBase m_System;
        readonly EntityQuery m_Citizens;

        public UnemploymentScanner(SystemBase system)
        {
            m_System = system;
            m_Citizens = system.EntityManager.CreateEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Citizen>(), ComponentType.ReadOnly<Game.Citizens.HouseholdMember>() },
                None = new[] { ComponentType.ReadOnly<Game.Common.Deleted>(), ComponentType.ReadOnly<Game.Tools.Temp>() }
            });
        }

        public UnemploymentTally Scan()
        {
            var tally = new UnemploymentTally();
            ComponentLookup<HealthProblem> healthProblems = m_System.GetComponentLookup<HealthProblem>(true);
            ComponentLookup<Student> students = m_System.GetComponentLookup<Student>(true);
            ComponentLookup<Worker> workers = m_System.GetComponentLookup<Worker>(true);
            ComponentLookup<OutsideConnection> outside = m_System.GetComponentLookup<OutsideConnection>(true);
            using (NativeArray<Entity> entities = m_Citizens.ToEntityArray(Allocator.Temp))
            using (NativeArray<Citizen> citizens = m_Citizens.ToComponentDataArray<Citizen>(Allocator.Temp))
            {
                for (int i = 0; i < citizens.Length; i++)
                {
                    Citizen citizen = citizens[i];
                    if ((citizen.m_State & CitizenFlags.ValidCitizen) == 0)
                    {
                        continue;
                    }
                    Entity entity = entities[i];
                    if (healthProblems.TryGetComponent(entity, out HealthProblem health) && CitizenUtils.IsDead(health))
                    {
                        continue;
                    }
                    if (!CitizenUtils.IsWorkableCitizen(citizen, citizen.GetAge(), students.HasComponent(entity), false))
                    {
                        continue;
                    }
                    if (IsEmployedLocally(entity, workers, outside))
                    {
                        continue;
                    }
                    tally.Add(citizen.GetEducationLevel());
                }
            }
            return tally;
        }

        static bool IsEmployedLocally(Entity citizen, ComponentLookup<Worker> workers, ComponentLookup<OutsideConnection> outside)
        {
            return workers.TryGetComponent(citizen, out Worker worker) && !outside.HasComponent(worker.m_Workplace);
        }
    }
}
