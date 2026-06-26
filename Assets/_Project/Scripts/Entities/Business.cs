using _Project.Scripts.UI;

namespace _Project.Scripts.Entities
{
    public struct Business
    {
        public int Level;
        public float Profit;
        public float ProfitMultiplier;
        public float BaseProfit;
        public float BaseCost;
        public float Cooldown;
        public float LevelUpPrice;
        public float FirstUpgradePrice;
        public float FirstUpgradeMultiplier;
        public float SecondUpgradePrice;
        public float SecondUpgradeMultiplier;
        public BusinessView View;
    }
}