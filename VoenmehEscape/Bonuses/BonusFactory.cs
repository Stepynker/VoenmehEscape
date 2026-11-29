namespace VoenmehEscape.Bonuses
{
    public static class BonusFactory
    {
        public static Bonus Create(string type)
        {
            switch (type)
            {
                case "Health": return new HealthBonus();
                case "Ink": return new InkBonus();
                case "Page": return new PageBonus();
                case "Coffee": return new CoffeeBonus();
                case "Energy": return new EnergyBonus();
                case "Shield": return new ShieldBonus();
                default: return null;
            }
        }
    }
}