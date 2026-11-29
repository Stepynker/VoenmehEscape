using VoenmehEscape.Entities;

namespace VoenmehEscape.Bonuses
{
    public abstract class TimedBonus : Bonus
    {
        protected abstract float Duration { get; }

        public override void Apply(Player player)
        {
            player.AddEffect(new BonusEffect
            {
                Type = Type,
                Duration = Duration,
                Remaining = Duration
            });
            player.AddScore(ScoreValue);
        }
    }
}