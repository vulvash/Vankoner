using Netologia.Behaviours;
using Netologia.TowerDefence;
using Netologia.TowerDefence.Behaviors;
using UnityEngine;
using Zenject;

namespace Netologia.Systems
{
    public class TowerSystem : GameObjectPoolContainer<Tower>, Director.IManualUpdate
    {
        private UnitSystem _units;              //injected
        private ProjectileSystem _projectiles;  //injected

        public void ManualUpdate()
        {
            foreach (var pair in this)
            {
                foreach (var tower in pair)
                {
                    // Если нет цели - ищем новую
                    if (!tower.HasTarget || tower.Target == null || tower.Target.CurrentHealth <= 0)
                    {
                        var targets = tower.FindTargets(_units, tower.transform.position, tower.Range);
                        if (targets.Length > 0)
                        {
                            tower.Target = targets[0]; // Основная цель - первая в массиве
                        }
                        else
                        {
                            tower.Target = null;
                        }
                    }

                    // Если есть цель и можно атаковать
                    if (tower.HasTarget && tower.DecrementAttackReload(TimeManager.DeltaTime))
                    {
                        // Создаем снаряд для основной цели
                        var projectile = _projectiles[tower.Projectile].Get;
                        projectile.PrepareData(tower.transform.position, tower.Target, tower.Damage);

                        // Дополнительная логика для разных типов башен
                        HandleSpecialAttack(tower);

                        // Запускаем атаку
                        tower.Attack();
                    }

                    // Если цель ушла из радиуса или уничтожена
                    if (tower.HasTarget && Vector3.SqrMagnitude(tower.Target.transform.position - tower.transform.position) > tower.Range * tower.Range)
                    {
                        tower.Target = null;
                    }
                }
            }
        }

        // НОВОЕ: Обработка специальных атак для разных типов башен
        private void HandleSpecialAttack(Tower tower)
        {
            switch (tower.Type)
            {
                case TowerType.MachineGun:
                    // Пулемет атакует несколько целей
                    var machineGunTargets = tower.FindTargets(_units, tower.transform.position, tower.Range);
                    for (int i = 1; i < machineGunTargets.Length && i < tower.TargetsCount; i++) // Начинаем с 1, т.к. 0 уже основная цель
                    {
                        var additionalProjectile = _projectiles[tower.Projectile].Get;
                        additionalProjectile.PrepareData(tower.transform.position, machineGunTargets[i], tower.Damage);
                    }
                    break;

                case TowerType.Rocket:
                    // Ракетная установка - сплэш урон обрабатывается в Projectile
                    // Можно добавить визуальные эффекты и т.д.
                    break;

                case TowerType.Sniper:
                    // Снайперская - базовая логика подходит
                    break;
            }
        }

        public void OnDespawnUnit(int unitID)
        {
            foreach (var pair in this)
                foreach (var tower in pair)
                    if (tower.TargetID == unitID)
                        tower.Target = null;
        }

        [Inject]
        private void Construct(UnitSystem units, ProjectileSystem projectiles)
        {
            _units = units;
            _projectiles = projectiles;
        }
    }
}