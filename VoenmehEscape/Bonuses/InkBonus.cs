using VoenmehEscape.Entities;
namespace VoenmehEscape.Bonuses
{
    public class InkBonus : InstantBonus
    {
        public InkBonus() { Type = BonusType.Ink; ScoreValue = 50; }
        protected override void ApplyInstant(Player p) => p.AddAmmo(6);
    }
}