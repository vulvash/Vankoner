using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Netologia.TowerDefence.Interface
{
    public class AirstrikeButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private AirstrikeController airstrikeController;

        public Button Button => button;

        private void Start()
        {
            costText.text = airstrikeController.GetAirstrikeCost().ToString();
            button.onClick.AddListener(OnAirstrikeButtonClick);
        }

        private void OnAirstrikeButtonClick()
        {
            // Проверяем достаточно ли денег (нужно будет интегрировать с денежной системой)
            airstrikeController.ActivateAirstrikeMode();
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(OnAirstrikeButtonClick);
        }
    }
}