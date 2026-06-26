using _Project.Scripts.Components.Upgrades;
using _Project.Scripts.Configs;
using _Project.Scripts.Entities;
using _Project.Scripts.UI;
using Leopotam.Ecs;
using UnityEngine;

namespace _Project.Scripts.Systems
{
    public class BusinessViewCreationSystem : IEcsInitSystem
    {
        private EcsWorld _world;
        private SceneData _sceneData;
        private NamingsConfig _namingsConfig;

        private EcsFilter<Business> _filter = null;

        public void Init()
        {
            foreach (var index in _filter)
            {
                BusinessView view = Object.Instantiate(_sceneData.BusinessesPrefab, _sceneData.BusinessesContainer);
                BusinessNamingConfig namingConfig = _namingsConfig.Get(index);
                ref Business business = ref _filter.Get1(index);
                ref EcsEntity entity = ref _filter.GetEntity(index);
                view.Initialize(new BusinessInitializationData
                    {
                        BusinessName = namingConfig.BusinessName,
                        Lvl = business.Level,
                        Profit = business.Profit * business.ProfitMultiplier,
                        LvlUpPrice = business.LevelUpPrice,
                        Progress = 0
                    },
                    new UpgradeInitializationData
                    {
                        UpgradeName = namingConfig.FirstUpgradeName,
                        UpgradePrice = business.FirstUpgradePrice,
                        Effect = business.FirstUpgradeMultiplier,
                        IsBought = entity.Has<HasFirstUpgrade>()
                    },
                    new UpgradeInitializationData
                    {
                        UpgradeName = namingConfig.SecondUpgradeName,
                        UpgradePrice = business.SecondUpgradePrice,
                        Effect = business.SecondUpgradeMultiplier,
                        IsBought = entity.Has<HasSecondUpgrade>()
                    }
                );
                _filter.Get1(index).View = view;
                view.Entity = _filter.GetEntity(index);
            }
        }
    }
}