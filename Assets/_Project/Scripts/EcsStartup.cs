using _Project.Scripts.Components;
using _Project.Scripts.Components.Upgrades;
using _Project.Scripts.Configs;
using _Project.Scripts.Services;
using _Project.Scripts.Systems;
using _Project.Scripts.UI;
using Leopotam.Ecs;
using UnityEngine;

namespace _Project.Scripts
{
    sealed class EcsStartup : MonoBehaviour
    {
        [SerializeField] private SceneData _sceneData;
        [SerializeField] private BusinessesConfig _businessesConfig;
        [SerializeField] private NamingsConfig _namingsConfig;
        [SerializeField] private SceneUI _sceneUI;
        [SerializeField] private bool _useFreshConfig;

        private EcsWorld _world;
        private EcsSystems _systems;

        private void Start()
        {
            SaveLoadService saveLoadService = new SaveLoadService();
            SaveData saveData = saveLoadService.Load();

            _world = new EcsWorld();
            _systems = new EcsSystems(_world);
#if UNITY_EDITOR
            Leopotam.Ecs.UnityIntegration.EcsWorldObserver.Create(_world);
            Leopotam.Ecs.UnityIntegration.EcsSystemsObserver.Create(_systems);
#endif
            _systems
                .Add(new BusinessInitializationSystem())
                .Add(new LoadSaveSystem())
                .Add(new BusinessViewCreationSystem())
                .Add(new LevelUpSystem())
                .Add(new ProfitSystem())
                .Add(new UpgradesSystem())
                .Add(new BalanceSystem())
                .Add(new ProfitProgressViewSystem())
                .Add(new LevelViewSystem())
                .Add(new BalanceViewSystem())
                .Add(new UpgradesViewSystem())
                .Add(new BusinessProfitViewSystem())
                .Add(new GameCloseSystem())
                .OneFrame<BalanceDeltaEvent>()
                .OneFrame<LevelUpEvent>()
                .OneFrame<FirstUpgradePurchasedEvent>()
                .OneFrame<SecondUpgradePurchasedEvent>()
                .Inject(_sceneData)
                .Inject(_businessesConfig)
                .Inject(_namingsConfig)
                .Inject(_sceneUI)
                .Inject(saveLoadService);

            if (!_useFreshConfig)
                _systems.Inject(saveData);

            _systems.Init();
        }

        private void Update()
        {
            _systems?.Run();
        }

        private void OnDestroy()
        {
            if (_systems != null)
            {
                _systems.Destroy();
                _systems = null;
                _world.Destroy();
                _world = null;
            }
        }
    }
}