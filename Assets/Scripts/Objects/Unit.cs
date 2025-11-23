// 3. Модифицируем Unit.cs - убираем логику эффектов элементов
using System.Collections.Generic;
using Netologia.Behaviours;
using Netologia.TowerDefence.Settings;
using UnityEngine;

namespace Netologia.TowerDefence
{
    public class Unit : MonoBehaviour, IPoolElement<Unit>
    {
        // УБРАНО: Логика эффектов огня и льда

        public UnitPresetSettings.Stats Stats { get; private set; }

        [field: SerializeField]
        public ParticleSystem DieEffect { get; private set; }
        [field: SerializeField]
        public AudioClip DieSound { get; private set; }
        public bool HasEffect { get; private set; }
        public bool HasSound { get; private set; }
        public Constants Constants { get; set; }

        public int PathIndex { get; set; }

        public Unit Ref { get; set; }
        public int ID { get; set; }

        public float CurrentHealth { get; set; }

        public UnitVisual Visual { get; private set; }

        // УПРОЩЕНО: Только базовая скорость
        public float MoveSpeed => Stats.MoveSpeed;

        public void Respawn(UnitPresetSettings.Stats stats, Vector3 position)
        {
            (Stats, CurrentHealth, PathIndex) = (stats, stats.Health, 0);
            transform.position = position;

            // УБРАНО: Инициализация эффектов
            if (HasEffect) //first Spawn check
            {
                HasEffect = DieEffect != null;
                HasSound = DieSound != null;
                Visual = GetComponent<UnitVisual>();
            }
        }
    }
}