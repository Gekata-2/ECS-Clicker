using _Project.Scripts.Entities;
using _Project.Scripts.UI;
using Leopotam.Ecs;

namespace _Project.Scripts.Systems
{
    public class BalanceViewSystem : IEcsRunSystem, IEcsInitSystem
    {
        private EcsFilter<Balance> _filter;

        private SceneUI _sceneUI;

        public void Init()
        {
            UpdateBalance();
        }

        public void Run()
        {
            UpdateBalance();
        }

        private void UpdateBalance()
        {
            foreach (var index in _filter)
                _sceneUI.BalanceView.SetBalance(_filter.Get1(index).Value);
        }
    }
}