using System;
using UnityEngine;

namespace _Project.Scripts.Configs
{
    [Serializable]
    public class BusinessConfig
    {
        [field: SerializeField] public float ProfitCooldown { get; private set; }
        [field: SerializeField] public float BaseCost { get; private set; }
        [field: SerializeField] public float BaseProfit { get; private set; }
        [field: SerializeField] public UpgradeConfig FirstUpgrade { get; private set; }
        [field: SerializeField] public UpgradeConfig SecondUpgrade { get; private set; }
    }
}