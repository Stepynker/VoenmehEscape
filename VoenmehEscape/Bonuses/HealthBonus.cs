using VoenmehEscape.Entities;
namespace VoenmehEscape.Bonuses
{
    public class HealthBonus : InstantBonus
    {
        public HealthBonus() { Type = BonusType.Health; ScoreValue = 50; }
        protected override void ApplyInstant(Player p) => p.Heal(1);
    }
}