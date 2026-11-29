using System.Collections.Generic;
using System.Windows.Input;

namespace VoenmehEscape.Managers
{
    public class GameInputManager
    {
        private Dictionary<Key, bool> keyStates = new Dictionary<Key, bool>();
        private HashSet<Key> pressedThisFrame = new HashSet<Key>();
        private bool mousePressed;
        private bool mouseJustPressed;

        public void SetKeyPressed(Key key, bool pressed)
        {
            bool wasPressed = keyStates.ContainsKey(key) && keyStates[key];
            if (pressed && !wasPressed)
                pressedThisFrame.Add(key);
            keyStates[key] = pressed;
        }

        public bool IsKeyPressed(Key key)
            => keyStates.ContainsKey(key) && keyStates[key];

        public bool IsKeyJustPressed(Key key)
            => pressedThisFrame.Contains(key);

        // Мышь
        public void SetMousePressed(bool pressed)
        {
            if (pressed && !mousePressed)
                mouseJustPressed = true;
            mousePressed = pressed;
        }

        public bool IsMouseJustPressed() => mouseJustPressed;

        public void ClearTriggers()
        {
            pressedThisFrame.Clear();
            mouseJustPressed = false;
        }

        public void Update() { }
    }
}