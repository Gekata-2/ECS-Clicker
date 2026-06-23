using System;
using UnityEngine;

namespace _Project.Scripts.Configs
{
    [Serializable]
    public class UpgradeConfig
    {
        [field: SerializeField] public float Price { get; private set; }
        [field: SerializeField] public float ProfitMultiplier { get; private set; }
    }
}