using UnityEngine;

namespace Netologia.TowerDefence
{
    public class AirstrikeController : MonoBehaviour
    {
        [SerializeField] private int airstrikeCost = 100;
        [SerializeField] private float airstrikeRadius = 3f;
        [SerializeField] private int airstrikeDamage = 50;
        [SerializeField] private ParticleSystem airstrikeEffect;
        [SerializeField] private AudioClip airstrikeSound;

        private Camera _mainCamera;
        private bool _isAirstrikeActive = false;

        private void Start()
        {
            _mainCamera = Camera.main;
        }

        private void Update()
        {
            if (_isAirstrikeActive && Input.GetMouseButtonDown(0))
            {
                ExecuteAirstrike();
            }
        }

        public void ActivateAirstrikeMode()
        {
            _isAirstrikeActive = true;
            // Можно добавить визуальную индикацию (изменение курсора и т.д.)
            Debug.Log("Режим авиаудара активирован. Кликните по карте для удара.");
        }

        private void ExecuteAirstrike()
        {
            var mousePos = Input.mousePosition;
            var worldPos = _mainCamera.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, _mainCamera.nearClipPlane));
            worldPos.z = 0;

            // Создаем эффект авиаудара
            if (airstrikeEffect != null)
            {
                var effect = Instantiate(airstrikeEffect, worldPos, Quaternion.identity);
                effect.Play();
                Destroy(effect.gameObject, effect.main.duration);
            }

            // Проигрываем звук
            if (airstrikeSound != null)
            {
                AudioManager.PlayAttack(airstrikeSound);
            }

            // Наносим урон всем юнитам в радиусе
            var colliders = Physics2D.OverlapCircleAll(worldPos, airstrikeRadius);
            foreach (var collider in colliders)
            {
                var unit = collider.GetComponent<Unit>();
                if (unit != null)
                {
                    unit.CurrentHealth -= airstrikeDamage;
                }
            }

            _isAirstrikeActive = false;
            Debug.Log("Авиаудар выполнен!");
        }

        public int GetAirstrikeCost() => airstrikeCost;

        private void OnDrawGizmos()
        {
            if (_isAirstrikeActive)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, airstrikeRadius);
            }
        }
    }
}