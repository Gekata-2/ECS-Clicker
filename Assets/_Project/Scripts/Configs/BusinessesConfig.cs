using System.Collections.Generic;
using UnityEngine;

namespace _Project.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Business Config", fileName = "Business Config", order = 0)]
    public class BusinessesConfig : ScriptableObject
    {
        [field: SerializeField] public List<BusinessConfig> Configs { get; private set; }
    }
}