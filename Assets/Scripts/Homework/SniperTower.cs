using Netologia.TowerDefence.Behaviors;
using UnityEngine;
using Netologia.Systems;

namespace Netologia.TowerDefence
{
    public class SniperTower : Tower
    {
        // НОВОЕ: Снайперская башня - ищет самую дальнюю цель по пути
        public override Unit[] FindTargets(UnitSystem unitSystem, Vector3 position, float range)
        {
            var rangeSqr = range * range;
            Unit farthestTarget = null;
            var maxPathIndex = -1;

            foreach (var pool in unitSystem)
            {
                foreach (var unit in pool)
                {
                    var distance = Vector3.SqrMagnitude(unit.transform.position - position);
                    if (distance <= rangeSqr && unit.PathIndex > maxPathIndex)
                    {
                        maxPathIndex = unit.PathIndex;
                        farthestTarget = unit;
                    }
                }
            }

            return farthestTarget != null ? new Unit[] { farthestTarget } : new Unit[0];
        }
    }
}