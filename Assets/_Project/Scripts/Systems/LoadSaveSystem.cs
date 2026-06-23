using _Project.Scripts.Components;
using _Project.Scripts.Components.Upgrades;
using _Project.Scripts.Configs;
using _Project.Scripts.Entities;
using _Project.Scripts.Services;
using Leopotam.Ecs;
using UnityEngine;

namespace _Project.Scripts.Systems
{
    public class LoadSaveSystem : IEcsInitSystem
    {
        private SaveData _save = null;

        private EcsFilter<Business, Timer> _filter;
        private BusinessesConfig _businessesConfig;

        public void Init()
        {
            if (_save == null)
                return;

            foreach (var index in _filter)
            {
                BusinessData businessData = _save.Businesses[index];
                BusinessConfig config = _businessesConfig.Configs[index];
                ref Business business = ref _filter.Get1(index);
                ref Timer timer = ref _filter.Get2(index);
                ref EcsEntity entity = ref _filter.GetEntity(index);

                business.Level = businessData.Level;
                business.Profit = businessData.Level * config.BaseProfit;

                if (business.Level >= 1)
                {
                    entity.Get<IsPurchased>();
                    timer.StartTimeStamp = Time.time;
                    timer.Timestamp = Time.time + business.Cooldown;
                    timer.Current = Time.time + business.Cooldown - businessData.RemainingTime;
                }

                if (businessData.HasFirstUpgrade)
                {
                    entity.Get<HasFirstUpgrade>();
                    business.ProfitMultiplier += config.FirstUpgrade.ProfitMultiplier / 100f;
                }

                if (businessData.HasSecondUpgrade)
                {
                    entity.Get<HasSecondUpgrade>();
                    business.ProfitMultiplier += config.SecondUpgrade.ProfitMultiplier / 100f;
                }
            }
        }
    }
}