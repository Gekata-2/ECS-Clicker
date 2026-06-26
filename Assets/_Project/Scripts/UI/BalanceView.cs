using TMPro;
using UnityEngine;

namespace _Project.Scripts.UI
{
    public class BalanceView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _balanceText;

        public void SetBalance(float value)
            => _balanceText.text = $"Баланс: {value:F2}$";
    }
}