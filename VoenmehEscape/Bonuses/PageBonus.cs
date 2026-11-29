using VoenmehEscape.Entities;
namespace VoenmehEscape.Bonuses
{
    public class PageBonus : InstantBonus
    {
        public PageBonus() { Type = BonusType.Page; ScoreValue = 0; } // очки даёт CollectPage
        protected override void ApplyInstant(Player p) => p.CollectPage();
    }
}