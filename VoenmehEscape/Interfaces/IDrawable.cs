using System.Windows.Controls;
using VoenmehEscape.UI;

namespace VoenmehEscape.Interfaces
{
    public interface IDrawable
    {
        void Draw(Canvas canvas, Camera camera);
    }
}