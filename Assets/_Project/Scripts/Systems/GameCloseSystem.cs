using _Project.Scripts.Components;
using _Project.Scripts.Components.Upgrades;
using _Project.Scripts.Entities;
using _Project.Scripts.Services;
using Leopotam.Ecs;

namespace _Project.Scripts.Systems
{
    public class GameCloseSystem : IEcsDestroySystem
    {
        private SaveLoadService _saveLoadService;
        private EcsFilter<Business, Timer> _businesses;
        private EcsFilter<Balance> _balance;

        public void Destroy()
        {
            SaveData saveData = new SaveData
            {
                Balance = _balance.Get1(0).Value
            };

            foreach (var index in _businesses)
            {
                BusinessData businessData = new BusinessData();
                EcsEntity entity = _businesses.GetEntity(index);
                businessData.HasFirstUpgrade = entity.Has<HasFirstUpgrade>();
                businessData.HasSecondUpgrade = entity.Has<HasSecondUpgrade>();

                ref Business business = ref _businesses.Get1(index);
                if (business.Level >= 1)
                {
                    ref Timer timer = ref _businesses.Get2(index);
                    businessData.RemainingTime = timer.Timestamp - timer.Current;
                }
                else
                    businessData.RemainingTime = 0f;


                businessData.Level = business.Level;
                saveData.Businesses.Add(businessData);
            }

            _saveLoadService.Save(saveData);
        }
    }
}