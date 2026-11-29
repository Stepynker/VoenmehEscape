namespace VoenmehEscape.Bonuses
{
    public class BonusEffect
    {
        public BonusType Type { get; set; }
        public float Duration { get; set; }
        public float Remaining { get; set; }
        public bool IsExpired => Remaining <= 0;

        public void Update(float deltaTime)
        {
            if (Remaining > 0)
                Remaining -= deltaTime;
        }
    }
}