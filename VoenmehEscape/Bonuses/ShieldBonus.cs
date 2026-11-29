namespace VoenmehEscape.Bonuses
{
    public class ShieldBonus : TimedBonus
    {
        public ShieldBonus() { Type = BonusType.Shield; ScoreValue = 100; }
        protected override float Duration => 12f;
    }
}