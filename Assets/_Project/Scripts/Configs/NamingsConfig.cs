using System.Collections.Generic;
using UnityEngine;

namespace _Project.Scripts.Configs
{
    [CreateAssetMenu(menuName = "Scriptable Objects/Namings Config", fileName = "Namings Config", order = 0)]
    public class NamingsConfig : ScriptableObject
    {
        [field: SerializeField] private List<BusinessNamingConfig> Namings { get; set; }

        [field: SerializeField] private BusinessNamingConfig DefaultNaming { get; set; }

        public BusinessNamingConfig Get(int idx) => idx < Namings.Count ? Namings[idx] : DefaultNaming;
    }
}