using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.UI
{
    public class UpgradeView : MonoBehaviour
    {
        public event Action Clicked;

        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _effect;
        [SerializeField] private TMP_Text _price;
        [SerializeField] private Button _upgradeButton;

        private void Start()
        {
            _upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }

        private void OnDestroy()
        {
            _upgradeButton.onClick.RemoveListener(OnUpgradeClicked);
        }

        private void OnUpgradeClicked()
            => Clicked?.Invoke();

        public void Initialize(UpgradeInitializationData firstUpgradeData)
        {
            _name.text = firstUpgradeData.UpgradeName;
            _effect.text = $"Доход: +{firstUpgradeData.Effect}%";
            _price.text = $"Цена: {firstUpgradeData.UpgradePrice}$";
            _upgradeButton.interactable = !firstUpgradeData.IsBought;
        }

        public void SetIsInteractable(bool isInteractable)
            => _upgradeButton.interactable = isInteractable;

        public void SetIsPurchased(bool isPurchased)
        {
            _upgradeButton.interactable = !isPurchased;
            _price.text = "Куплено";
        }
    }
}