namespace VoenmehEscape.Managers
{
    public class ScoreManager
    {
        private int currentScore = 0;
        public int Score => currentScore;

        public void AddScore(int amount) { currentScore += amount; }
        public void Reset() { currentScore = 0; }
    }
}