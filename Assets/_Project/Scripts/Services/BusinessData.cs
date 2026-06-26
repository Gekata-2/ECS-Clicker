using System;

namespace _Project.Scripts.Services
{
    [Serializable]
    public class BusinessData
    {
        public int Level;
        public bool HasFirstUpgrade;
        public bool HasSecondUpgrade;
        public float RemainingTime;
    }
}