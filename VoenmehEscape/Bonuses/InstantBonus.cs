using VoenmehEscape.Entities;

namespace VoenmehEscape.Bonuses
{
    public abstract class InstantBonus : Bonus
    {
        public override void Apply(Player player)
        {
            ApplyInstant(player);
            player.AddScore(ScoreValue);
        }
        protected abstract void ApplyInstant(Player player);
    }
}