using System;
using UnityEngine;
using UnityEngine.UI;

namespace Netologia.TowerDefence.Interface
{
    public class BuyTowerPanel : MonoBehaviour
    {
        [SerializeField]
        private TowerButton _rocketTowerButton;
        [SerializeField]
        private TowerButton _machineGunTowerButton;
        [SerializeField]
        private TowerButton _sniperTowerButton;

        public event Action<TowerType> OnBuyTowerHandler;

        public void SetTowerParams(Tower[] towers)
        {
            // ДОБАВЛЕНО: Проверка на null
            if (towers == null)
            {
                Debug.LogError("Towers array is null!");
                return;
            }

            for (int i = 0; i < towers.Length; i++)
            {
                var tower = towers[i];

                // ДОБАВЛЕНО: Проверка на null tower
                if (tower == null)
                {
                    Debug.LogError($"Tower at index {i} is null!");
                    continue;
                }

                // ДОБАВЛЕНО: Проверка на валидный Type
                if (!Enum.IsDefined(typeof(TowerType), tower.Type))
                {
                    Debug.LogError($"Tower {tower.name} has invalid Type: {tower.Type}");
                    continue;
                }

                TowerButton conf = tower.Type switch
                {
                    TowerType.Rocket => _rocketTowerButton,
                    TowerType.MachineGun => _machineGunTowerButton,
                    TowerType.Sniper => _sniperTowerButton,
                    _ => throw new ArgumentOutOfRangeException()
                };

                // ДОБАВЛЕНО: Проверка на null кнопку
                if (conf == null)
                {
                    Debug.LogError($"No button configured for tower type: {tower.Type}");
                    continue;
                }

                conf.Cost = tower.Progress[0].Cost;
                conf.Description = string.Empty;
                conf.Name = tower.name;
            }
        }

        private void Awake()
        {
            // ДОБАВЛЕНО: Проверки перед добавлением listeners
            if (_rocketTowerButton != null && _rocketTowerButton.Button != null)
                _rocketTowerButton.Button.onClick.AddListener(BuyRocket);

            if (_machineGunTowerButton != null && _machineGunTowerButton.Button != null)
                _machineGunTowerButton.Button.onClick.AddListener(BuyMachineGun);

            if (_sniperTowerButton != null && _sniperTowerButton.Button != null)
                _sniperTowerButton.Button.onClick.AddListener(BuySniper);
        }

        private void OnDestroy()
        {
            if (_rocketTowerButton != null && _rocketTowerButton.Button != null)
                _rocketTowerButton.Button.onClick.RemoveListener(BuyRocket);

            if (_machineGunTowerButton != null && _machineGunTowerButton.Button != null)
                _machineGunTowerButton.Button.onClick.RemoveListener(BuyMachineGun);

            if (_sniperTowerButton != null && _sniperTowerButton.Button != null)
                _sniperTowerButton.Button.onClick.RemoveListener(BuySniper);
        }

        private void BuyRocket()
            => OnBuyTowerHandler?.Invoke(TowerType.Rocket);
        private void BuyMachineGun()
            => OnBuyTowerHandler?.Invoke(TowerType.MachineGun);
        private void BuySniper()
            => OnBuyTowerHandler?.Invoke(TowerType.Sniper);
    }
}