using _Project.Scripts.Components;
using _Project.Scripts.Entities;
using Leopotam.Ecs;
using UnityEngine;

namespace _Project.Scripts.Systems
{
    public class ProfitProgressViewSystem : IEcsRunSystem
    {
        private EcsFilter<Business, Timer> _filter;

        public void Run()
        {
            foreach (var index in _filter)
            {
                ref Business business = ref _filter.Get1(index);
                ref Timer timer = ref _filter.Get2(index);

                if (Mathf.Approximately(timer.Timestamp, timer.StartTimeStamp))
                {
                    business.View.SetProgress(0f);
                    continue;
                }

                business.View.SetProgress((timer.Current - timer.StartTimeStamp)
                                          / (timer.Timestamp - timer.StartTimeStamp));
            }
        }
    }
}