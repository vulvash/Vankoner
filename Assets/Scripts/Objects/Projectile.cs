// 2. Модифицируем Projectile.cs - убираем ElementalType
using Netologia.Behaviours;
using UnityEngine;

namespace Netologia.TowerDefence
{
    public class Projectile : MonoBehaviour, IPoolElement<Projectile>
    {
        private float _damage;
        private Vector3? _endPosition;
        private Unit _target;

        // УБРАНО: ElementalType логика

        [field: SerializeField]
        public ParticleSystem HitEffect { get; private set; }
        [field: SerializeField]
        public AudioClip HitSound { get; private set; }
        [field: SerializeField]
        public float MoveSpeed { get; private set; }

        public bool HasEffect { get; private set; }
        public bool HasSound { get; private set; }

        public Projectile Ref { get; set; }
        public int ID { get; set; }


        public Vector3 TargetPosition => _endPosition ?? _target.transform.position;
        public int TargetID { get; private set; } = -1;


        public void DealDamage()
        {
            if (_endPosition.HasValue) return;

            _target.CurrentHealth -= _damage;
            // УБРАНО: Эффекты элементов
        }

        public void ResetTarget()
            => (_endPosition, _target) = (_target.transform.position, null);

        public void PrepareData(Vector3 position, Unit target, float damage)
        {
            transform.position = position;
            (_target, _damage, _endPosition) = (target, damage, null);
            TargetID = target.ID;
        }

        private void Awake()
        {
            HasEffect = HitEffect != null;
            HasSound = HitSound != null;
        }
    }
}