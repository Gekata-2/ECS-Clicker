using _Project.Scripts.Components.Upgrades;
using _Project.Scripts.Entities;
using Leopotam.Ecs;

namespace _Project.Scripts.Systems
{
    public class UpgradesViewSystem : IEcsRunSystem, IEcsInitSystem
    {
        private EcsFilter<Balance> _balance;
        private EcsFilter<Business> _businesses;
        private EcsFilter<Business, HasFirstUpgrade> _firstUpgradeFilter;

        private EcsFilter<Business, HasSecondUpgrade> _secondUpgradeFilter;
        
        public void Init()
        {
            UpdatePurchaseEnabled();
            UpdatePurchasedUpgrades();
        }

        public void Run()
        {
            UpdatePurchaseEnabled();
            UpdatePurchasedUpgrades();
        }

        private void UpdatePurchaseEnabled()
        {
            float balance = _balance.Get1(0).Value;

            foreach (var index in _businesses)
            {
                ref Business business = ref _businesses.Get1(index);
                EcsEntity entity = _businesses.GetEntity(index);
                if (!entity.Has<HasFirstUpgrade>())
                    business.View.SetFirstUpgradeEnabled(balance >= business.FirstUpgradePrice);

                if (!entity.Has<HasSecondUpgrade>())
                    business.View.SetSecondUpgradeEnabled(balance >= business.SecondUpgradePrice);
            }
        }

        private void UpdatePurchasedUpgrades()
        {
            foreach (var index in _firstUpgradeFilter)
            {
                ref Business business = ref _firstUpgradeFilter.Get1(index);
                business.View.SetFirstUpgradePurchased(true);
            }

            foreach (var index in _secondUpgradeFilter)
            {
                ref Business business = ref _secondUpgradeFilter.Get1(index);
                business.View.SetSecondUpgradePurchased(true);
            }
        }
    }
}