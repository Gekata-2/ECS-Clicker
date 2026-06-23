using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.UI
{
    public class LevelUpView : MonoBehaviour
    {
        public event Action Clicked;

        [SerializeField] private Button _upgradeButton;
        [SerializeField] private TMP_Text _price;

        private void Start()
        {
            _upgradeButton.onClick.AddListener(OnLevelUpClicked);
        }

        private void OnDestroy()
        {
            _upgradeButton.onClick.RemoveListener(OnLevelUpClicked);
        }

        private void OnLevelUpClicked()
            => Clicked?.Invoke();

        public void SetPrice(float value)
            => _price.text = $"{value}$";

        public void SetEnabled(bool isEnabled)
            => _upgradeButton.interactable = isEnabled;
    }
}