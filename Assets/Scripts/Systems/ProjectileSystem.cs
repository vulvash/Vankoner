using Netologia.Behaviours;
using Netologia.TowerDefence;
using Netologia.TowerDefence.Behaviors;
using UnityEngine;
using Zenject;

namespace Netologia.Systems
{
    public class ProjectileSystem : GameObjectPoolContainer<Projectile>, Director.IManualUpdate
    {
        private EffectSystem _effects; //injected
        [SerializeField, Min(0.01f)]
        private float _hitDistance = 0.3f;

        public void ManualUpdate()
        {
            foreach (var pool in this)
            {
                foreach (var projectile in pool)
                {
                    // Двигаем снаряд к цели
                    var direction = (projectile.TargetPosition - projectile.transform.position).normalized;
                    projectile.transform.position += direction * (projectile.MoveSpeed * TimeManager.DeltaTime);

                    // Проверяем достиг ли цели
                    var distance = Vector3.SqrMagnitude(projectile.transform.position - projectile.TargetPosition);
                    if (distance <= _hitDistance)
                    {
                        // Наносим урон если цель еще жива
                        projectile.DealDamage();

                        // Создаем эффект попадания
                        if (projectile.HasEffect)
                        {
                            var effect = _effects[projectile.HitEffect].Get;
                            effect.transform.position = projectile.transform.position;
                            effect.Play();
                        }
                        // Проигрываем звук
                        if (projectile.HasSound)
                        {
                            AudioManager.PlayHit(projectile.HitSound);
                        }

                        // Возвращаем снаряд в пул
                        pool.ReturnElement(projectile.ID);
                    }
                }
            }
        }

        public void OnDespawnUnit(int unitID)
        {
            foreach (var pool in this)
                foreach (var projectile in pool)
                    if (projectile.TargetID == unitID)
                        projectile.ResetTarget();
        }

        [Inject]
        private void Construct(EffectSystem effects)
        {
            _effects = effects;
            //SqrtMagnitude optimization
            _hitDistance *= _hitDistance;
        }
    }
}