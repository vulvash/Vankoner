using Netologia.TowerDefence.Behaviors;
using System.Collections.Generic;
using UnityEngine;
using Netologia.Systems;

namespace Netologia.TowerDefence
{
    public class MachineGunTower : Tower
    {
        // Ќќ¬ќ≈: ѕулемет - ищет несколько целей
        public override Unit[] FindTargets(UnitSystem unitSystem, Vector3 position, float range)
        {
            var targets = new List<Unit>();
            var rangeSqr = range * range;

            // »щем до TargetsCount целей в радиусе
            foreach (var pool in unitSystem)
            {
                foreach (var unit in pool)
                {
                    var distance = Vector3.SqrMagnitude(unit.transform.position - position);
                    if (distance <= rangeSqr)
                    {
                        targets.Add(unit);
                        if (targets.Count >= TargetsCount)
                            break;
                    }
                }
                if (targets.Count >= TargetsCount)
                    break;
            }

            return targets.ToArray();
        }
    }
}