using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;

namespace VoenmehEscape.Managers
{
    public static class AudioManager
    {
        private static string soundsPath;
        private static MediaPlayer bgm;
        private static bool bgmPlaying = false;
        private static bool muted = false;
        private static readonly Dictionary<string, System.Media.SoundPlayer> sfxCache
            = new Dictionary<string, System.Media.SoundPlayer>();

        public static bool Muted { get => muted; set => muted = value; }

        public static void Initialize()
        {
            soundsPath = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Sounds");
        }

        // ===== ФОНОВАЯ МУЗЫКА =====
        public static void PlayBgm(string filename)
        {
            if (muted) return;
            string path = Path.Combine(soundsPath, "music", filename);
            if (!File.Exists(path)) return;

            if (bgm == null)
            {
                bgm = new MediaPlayer();
                bgm.MediaEnded += (s, e) => { bgm.Position = TimeSpan.Zero; bgm.Play(); };
            }

            bgm.Open(new Uri(path, UriKind.Absolute));
            bgm.Volume = 0.4;   // громкость фона 40%
            bgm.Play();
            bgmPlaying = true;
        }

        public static void StopBgm()
        {
            if (bgm != null && bgmPlaying)
            {
                bgm.Stop();
                bgmPlaying = false;
            }
        }

        // ===== ЗВУКОВЫЕ ЭФФЕКТЫ =====
        public static void PlaySfx(string filename)
        {
            if (muted) return;
            string path = Path.Combine(soundsPath, "sfx", filename);
            if (!File.Exists(path)) return;

            if (!sfxCache.TryGetValue(filename, out var player))
            {
                player = new System.Media.SoundPlayer(path);
                player.Load();
                sfxCache[filename] = player;
            }

            // SoundPlayer.Play() не блокирует и позволяет наложение
            player.Play();
        }

        // ===== УПРАВЛЕНИЕ =====
        public static void ToggleMute()
        {
            muted = !muted;
            if (muted) StopBgm();
            else if (bgm != null) PlayBgm("bgm.mp3");
        }
    }
}