using _Project.Scripts.Components;
using _Project.Scripts.Components.Upgrades;
using Leopotam.Ecs;
using TMPro;
using UnityEngine;

namespace _Project.Scripts.UI
{
    public class BusinessView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _name;
        [SerializeField] private ProgressBar _progress;
        [SerializeField] private TMP_Text _lvl;
        [SerializeField] private TMP_Text _profit;
        [SerializeField] private LevelUpView _levelUp;
        [SerializeField] private UpgradeView _firstUpgrade;
        [SerializeField] private UpgradeView _secondUpgrade;

        public EcsEntity Entity { get; set; }

        private void Start()
        {
            _levelUp.Clicked += OnLevelUpClicked;
            _firstUpgrade.Clicked += OnFirstUpgradeClicked;
            _secondUpgrade.Clicked += OnSecondUpgradeClicked;
        }

        private void OnDestroy()
        {
            _levelUp.Clicked -= OnLevelUpClicked;
            _firstUpgrade.Clicked -= OnFirstUpgradeClicked;
            _secondUpgrade.Clicked -= OnSecondUpgradeClicked;
        }

        public void Initialize(
            BusinessInitializationData businessData,
            UpgradeInitializationData firstUpgradeData,
            UpgradeInitializationData secondUpgradeData)
        {
            _name.text = businessData.BusinessName;
            _progress.SetProgress(businessData.Progress);

            _lvl.text = $"{businessData.Lvl}";
            _profit.text = $"{businessData.Profit}$";

            _levelUp.SetPrice(businessData.LvlUpPrice);
            _firstUpgrade.Initialize(firstUpgradeData);
            _secondUpgrade.Initialize(secondUpgradeData);
        }

        public void SetProgress(float value)
            => _progress.SetProgress(value);

        public void SetLevel(int level)
            => _lvl.text = $"{level}";

        public void SetProfit(float value)
            => _profit.text = $"{value}$";

        public void SetLevelUpPrice(float value)
            => _levelUp.SetPrice(value);

        private void OnLevelUpClicked()
            => Entity.Get<LevelUpEvent>();

        private void OnFirstUpgradeClicked()
            => Entity.Get<FirstUpgradePurchasedEvent>();

        private void OnSecondUpgradeClicked()
            => Entity.Get<SecondUpgradePurchasedEvent>();

        public void SetFirstUpgradePurchased(bool isPurchased)
            => _firstUpgrade.SetIsPurchased(isPurchased);

        public void SetFirstUpgradeEnabled(bool isEnabled)
            => _firstUpgrade.SetIsInteractable(isEnabled);

        public void SetSecondUpgradePurchased(bool isPurchased)
            => _secondUpgrade.SetIsPurchased(isPurchased);

        public void SetSecondUpgradeEnabled(bool isEnabled)
            => _secondUpgrade.SetIsInteractable(isEnabled);

        public void SetLevelUpEnabled(bool isEnabled)
            => _levelUp.SetEnabled(isEnabled);
    }
}