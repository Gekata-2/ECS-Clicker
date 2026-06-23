using _Project.Scripts.UI;
using UnityEngine;

namespace _Project.Scripts
{
    public class SceneData : MonoBehaviour
    {
        [field: SerializeField] public Transform BusinessesContainer { get; private set; }
        [field: SerializeField] public BusinessView BusinessesPrefab { get; private set; }
    }
}