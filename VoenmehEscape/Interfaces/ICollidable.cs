using VoenmehEscape.Physics;

namespace VoenmehEscape.Interfaces
{
    public interface ICollidable
    {
        Rect Bounds { get; }
        void OnCollision(ICollidable other);
    }
}