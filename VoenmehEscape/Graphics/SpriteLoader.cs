using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace VoenmehEscape.Graphics
{
    public static class SpriteLoader
    {
        private static string spritesPath;
        private static bool initialized = false;

        public static void Initialize()
        {
            if (initialized) return;
            spritesPath = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Sprites");
            initialized = true;
        }

        // Универсальная загрузка: category = "Player"/"Enemies"/"Bonuses"/...
        public static BitmapSource Load(string category, string filename)
        {
            Initialize();
            string path = Path.Combine(spritesPath, category, filename);
            if (!File.Exists(path))
                return null;

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(path, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[SpriteLoader] ОШИБКА " + filename + ": " + ex.Message);
                return null;
            }
        }

        // Загрузка с fallback на матрицу (если PNG нет — рисуем старый спрайт)
        public static BitmapSource LoadOrFallback(string category, string filename, string[] fallbackGrid)
        {
            var png = Load(category, filename);
            if (png != null) return png;
            return PixelArt.CreateBitmap(fallbackGrid);
        }

        // Готовый Image с пиксельным масштабированием
        public static System.Windows.Controls.Image CreateImage(string category, string filename,
            double width, double height, string[] fallbackGrid = null)
        {
            BitmapSource source;
            if (fallbackGrid != null)
                source = LoadOrFallback(category, filename, fallbackGrid);
            else
                source = Load(category, filename);

            if (source == null) return null;

            var img = new System.Windows.Controls.Image
            {
                Source = source,
                Width = width,
                Height = height,
                Stretch = Stretch.Fill
            };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.NearestNeighbor);
            return img;
        }
    }
}