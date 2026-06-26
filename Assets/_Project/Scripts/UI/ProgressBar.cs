using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.UI
{
    public class ProgressBar : MonoBehaviour
    {
        [SerializeField] private Image _progress;

        public void SetProgress(float value) 
            => _progress.fillAmount = Mathf.Clamp01(value);
    }
}