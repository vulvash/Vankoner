using Netologia.Systems;
using Netologia.TowerDefence.Behaviors;
using UnityEngine;

namespace Netologia.TowerDefence
{
    public class RocketTower : Tower
    {
        // НОВОЕ: Ракетная установка - ищет цели в радиусе сплэша
        public override Unit[] FindTargets(UnitSystem unitSystem, Vector3 position, float range)
        {
            // Базовая логика - одна цель как у обычной башни
            var target = unitSystem.FindTarget(position, range);
            return target != null ? new Unit[] { target } : new Unit[0];
        }

        public override void Attack()
        {
            base.Attack();
            // Дополнительная логика для ракетной установки может быть добавлена здесь
            // Например, создание области взрыва и т.д.
        }
    }
}