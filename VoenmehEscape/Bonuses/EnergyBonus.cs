namespace VoenmehEscape.Bonuses
{
    public class EnergyBonus : TimedBonus
    {
        public EnergyBonus() { Type = BonusType.Energy; ScoreValue = 100; }
        protected override float Duration => 10f;
    }
}