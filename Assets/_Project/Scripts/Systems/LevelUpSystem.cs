using _Project.Scripts.Components;
using _Project.Scripts.Entities;
using Leopotam.Ecs;
using UnityEngine;

namespace _Project.Scripts.Systems
{
    public class LevelUpSystem : IEcsRunSystem, IEcsInitSystem
    {
        private EcsWorld _world;
        private EcsFilter<Balance> _balance;
        private EcsFilter<Business> _businesses;
        private EcsFilter<Business, Timer, LevelUpEvent> _filter;

        public void Init()
        {
            foreach (var index in _businesses)
            {
                ref EcsEntity entity = ref _businesses.GetEntity(index);
                ref Business business = ref _businesses.Get1(index);
                
                business.LevelUpPrice = GetLevelUpPrice(business);
                if (business.Level >= 1 && !entity.Has<IsPurchased>()) 
                    entity.Get<IsPurchased>();
            }
        }

        public void Run()
        {
            ref Balance balance = ref _balance.Get1(0);
            foreach (var index in _filter)
            {
                ref Business business = ref _filter.Get1(index);

                if (balance.Value < business.LevelUpPrice)
                    continue;

                business.Level++;
                business.Profit = business.Level * business.BaseProfit;

                balance.Value -= business.LevelUpPrice;
                business.LevelUpPrice = GetLevelUpPrice(business);

                ref EcsEntity entity = ref _filter.GetEntity(index);
                if (!entity.Has<IsPurchased>())
                {
                    ref Timer timer = ref _filter.Get2(index);
                    entity.Get<IsPurchased>();

                    timer.StartTimeStamp = Time.time;
                    timer.Current = Time.time;
                    timer.Timestamp = Time.time + business.Cooldown;
                }
            }
        }

        private float GetLevelUpPrice(Business b)
            => (b.Level + 1) * b.BaseCost;
    }
}