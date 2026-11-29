namespace VoenmehEscape.Interfaces
{
    public interface IDamageable
    {
        int HP { get; }
        void TakeDamage(int amount);
        bool IsAlive { get; }
    }
}