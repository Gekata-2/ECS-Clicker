using _Project.Scripts.Components;
using _Project.Scripts.Configs;
using _Project.Scripts.Entities;
using Leopotam.Ecs;
using UnityEngine;

namespace _Project.Scripts.Systems
{
    public class ProfitSystem : IEcsRunSystem, IEcsInitSystem
    {
        private EcsWorld _world;
        private EcsFilter<Business, Timer, IsPurchased> _filter;
        private BusinessesConfig _businessesConfig;

        public void Init()
        {
            foreach (var index in _filter)
            {
                ref Timer t = ref _filter.Get2(index);
                if (Mathf.Approximately(t.StartTimeStamp, t.Timestamp))
                {
                    t.StartTimeStamp = Time.time;
                    t.Timestamp = Time.time + _businessesConfig.Configs[index].ProfitCooldown;
                    t.Current = Time.time;
                }
            }
        }

        public void Run()
        {
            foreach (var index in _filter)
            {
                ref Business business = ref _filter.Get1(index);
                ref Timer timer = ref _filter.Get2(index);

                timer.Current += Time.deltaTime;

                if (timer.Current >= timer.Timestamp)
                {
                    float correctionDelta = timer.Current - timer.Timestamp;
                    timer.StartTimeStamp = Time.time;
                    timer.Current = Time.time;
                    timer.Timestamp = Time.time + business.Cooldown - correctionDelta;
                    EcsEntity entity = _world.NewEntity();
                    ref BalanceDeltaEvent deltaEvent = ref entity.Get<BalanceDeltaEvent>();
                    deltaEvent.Value = business.Profit * business.ProfitMultiplier;
                }
            }
        }
    }
}