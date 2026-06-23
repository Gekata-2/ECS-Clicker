using _Project.Scripts.Components;
using _Project.Scripts.Entities;
using _Project.Scripts.Services;
using Leopotam.Ecs;

namespace _Project.Scripts.Systems
{
    public class BalanceSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsWorld _world;
        private SaveData _save;
        
        private EcsFilter<Balance> _balance;
        private EcsFilter<BalanceDeltaEvent> _profit;

        public void Init()
        {
            var entity = _world.NewEntity();
            ref Balance balance = ref entity.Get<Balance>();
            if (_save != null) 
                balance.Value = _save.Balance;
        }

        public void Run()
        {
            float delta = 0f;

            foreach (var index in _profit)
            {
                ref BalanceDeltaEvent balanceDelta = ref _profit.Get1(index);
                delta += balanceDelta.Value;
            }

            ref Balance balance = ref _balance.Get1(0);
            if (balance.Value + delta <= 0)
                balance.Value = 0f;
            else
                balance.Value += delta;
        }
    }
}