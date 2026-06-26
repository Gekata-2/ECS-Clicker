using _Project.Scripts.Components;
using _Project.Scripts.Components.Upgrades;
using _Project.Scripts.Entities;
using Leopotam.Ecs;

namespace _Project.Scripts.Systems
{
    public class BusinessProfitViewSystem : IEcsRunSystem, IEcsInitSystem
    {
        private EcsFilter<Business> _businesses;
        private EcsFilter<Business, LevelUpEvent> _lvlUpFilter;
        private EcsFilter<Business, HasFirstUpgrade> _firstUpgradeFilter;
        private EcsFilter<Business, HasSecondUpgrade> _secondUpgradeFilter;

        public void Init()
        {
            foreach (var index in _businesses)
            {
                ref Business business = ref _businesses.Get1(index);
                UpdateProfit(business);
            }
        }

        public void Run()
        {
            foreach (var index in _lvlUpFilter)
            {
                ref Business business = ref _lvlUpFilter.Get1(index);
                UpdateProfit(business);
            }

            foreach (var index in _firstUpgradeFilter)
            {
                ref Business business = ref _firstUpgradeFilter.Get1(index);
                UpdateProfit(business);
            }

            foreach (var index in _secondUpgradeFilter)
            {
                ref Business business = ref _secondUpgradeFilter.Get1(index);
                UpdateProfit(business);
            }
        }

        private void UpdateProfit(Business business)
            => business.View.SetProfit(business.Profit * business.ProfitMultiplier);
    }
}