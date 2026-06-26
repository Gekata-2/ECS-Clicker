using _Project.Scripts.Components;
using _Project.Scripts.Configs;
using _Project.Scripts.Entities;
using Leopotam.Ecs;

namespace _Project.Scripts.Systems
{
    public class BusinessInitializationSystem : IEcsInitSystem
    {
        private EcsWorld _world;
        private BusinessesConfig _businessesConfig;

        public void Init()
        {
            for (int i = 0; i < _businessesConfig.Configs.Count; i++)
            {
                EcsEntity entity = _world.NewEntity();
                ref Business business = ref entity.Get<Business>();
                entity.Get<Timer>();

                BusinessConfig config = _businessesConfig.Configs[i];
                business.Level = i == 0 ? 1 : 0;

                business.ProfitMultiplier = 1f;
                business.BaseCost = config.BaseCost;
                business.Cooldown = config.ProfitCooldown;
                business.Profit = config.BaseProfit;
                business.BaseProfit = config.BaseProfit;
                business.FirstUpgradePrice = config.FirstUpgrade.Price;
                business.FirstUpgradeMultiplier = config.FirstUpgrade.ProfitMultiplier;
                business.SecondUpgradePrice = config.SecondUpgrade.Price;
                business.SecondUpgradeMultiplier = config.SecondUpgrade.ProfitMultiplier;
            }
        }
    }
}