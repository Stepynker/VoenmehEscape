namespace VoenmehEscape.Bonuses
{
    public class CoffeeBonus : TimedBonus
    {
        public CoffeeBonus() { Type = BonusType.Coffee; ScoreValue = 100; }
        protected override float Duration => 8f;
    }
}