using System;
using UnityEngine;

namespace _Project.Scripts.Configs
{
    [Serializable]
    public class BusinessNamingConfig
    {
        [field: SerializeField] public string BusinessName { get; private set; }
        [field: SerializeField] public string FirstUpgradeName { get; private set; }
        [field: SerializeField] public string SecondUpgradeName { get; private set; }
    }
}