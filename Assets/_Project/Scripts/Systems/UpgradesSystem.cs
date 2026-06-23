using _Project.Scripts.Components.Upgrades;
using _Project.Scripts.Entities;
using Leopotam.Ecs;

namespace _Project.Scripts.Systems
{
    public class UpgradesSystem : IEcsRunSystem
    {
        private EcsWorld _world;

        private EcsFilter<Balance> _balance;
        private EcsFilter<Business, FirstUpgradePurchasedEvent> _firstUpgradeFilter;
        private EcsFilter<Business, SecondUpgradePurchasedEvent> _secondUpgradeFilter;

        public void Run()
        {
            ref Balance balance = ref _balance.Get1(0);

            foreach (var index in _firstUpgradeFilter)
            {
                ref Business business = ref _firstUpgradeFilter.Get1(index);
                if (balance.Value < business.FirstUpgradePrice)
                    continue;

                ref EcsEntity entity = ref _firstUpgradeFilter.GetEntity(index);
                entity.Get<HasFirstUpgrade>();

                business.ProfitMultiplier += business.FirstUpgradeMultiplier / 100f;
                balance.Value -= business.FirstUpgradePrice;
            }

            foreach (var index in _secondUpgradeFilter)
            {
                ref Business business = ref _secondUpgradeFilter.Get1(index);
                if (balance.Value < business.SecondUpgradePrice)
                    continue;

                ref EcsEntity entity = ref _secondUpgradeFilter.GetEntity(index);
                entity.Get<HasSecondUpgrade>();

                business.ProfitMultiplier += business.SecondUpgradeMultiplier / 100f;
                balance.Value -= business.SecondUpgradePrice;
            }
        }
    }
}