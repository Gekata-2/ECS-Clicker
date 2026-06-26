using System;
using System.Collections.Generic;

namespace _Project.Scripts.Services
{
    [Serializable]
    public class SaveData
    {
        public float Balance;
        public List<BusinessData> Businesses = new();
    }
}