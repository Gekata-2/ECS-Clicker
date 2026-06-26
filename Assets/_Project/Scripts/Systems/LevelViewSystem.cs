using _Project.Scripts.Components;
using _Project.Scripts.Entities;
using Leopotam.Ecs;

namespace _Project.Scripts.Systems
{
    public class LevelViewSystem : IEcsRunSystem, IEcsInitSystem
    {
        private EcsFilter<Business> _businesses;
        private EcsFilter<Balance> _balance;
        private EcsFilter<Business, LevelUpEvent> _filter;

        public void Init()
        {
            foreach (var index in _businesses)
            {
                ref Business business = ref _businesses.Get1(index);
                business.View.SetLevelUpPrice(business.LevelUpPrice);
                business.View.SetLevel(business.Level);
            }
        }

        public void Run()
        {
            float balance = _balance.Get1(0).Value;

            foreach (var index in _businesses)
            {
                ref Business business = ref _businesses.Get1(index);
                business.View.SetLevelUpEnabled(balance >= business.LevelUpPrice);
            }

            foreach (var index in _filter)
            {
                ref Business business = ref _filter.Get1(index);

                business.View.SetLevel(business.Level);
                business.View.SetLevelUpPrice(business.LevelUpPrice);
            }
        }
    }
}