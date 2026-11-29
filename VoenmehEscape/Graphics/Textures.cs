using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace VoenmehEscape.Graphics
{
    public static class Textures
    {
        private static string tilesPath;
        private static bool initialized = false;

        private static void Initialize()
        {
            if (initialized) return;
            tilesPath = Path.Combine(Directory.GetCurrentDirectory(), "Assets", "Sprites", "Tiles");
            initialized = true;
        }

        // Загрузка тайла с fallback на процедурную генерацию
        private static BitmapSource LoadTile(string filename, Func<BitmapSource> fallback)
        {
            Initialize();
            string path = Path.Combine(tilesPath, filename);
            if (File.Exists(path))
            {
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
                catch { return fallback(); }
            }
            return fallback();
        }

        // ===== ФОН =====
        public static BitmapSource CreateBackground(int width, int height)
        {
            return LoadTile("wall.png", () => CreateProceduralBackground(width, height));
        }

        // Старая процедурная генерация (fallback)
        private static BitmapSource CreateProceduralBackground(int width, int height)
        {
            var bmp = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);
            byte[] pixels = new byte[width * height * 4];
            var rng = new Random(42);

            for (int y = 0; y < height; y++)
            {
                float t = (float)y / height;
                byte r = (byte)(10 + 15 * t);
                byte g = (byte)(12 + 18 * t);
                byte b = (byte)(35 + 25 * (1 - t));

                for (int x = 0; x < width; x++)
                {
                    int idx = (y * width + x) * 4;
                    pixels[idx] = b; pixels[idx + 1] = g;
                    pixels[idx + 2] = r; pixels[idx + 3] = 255;
                }
            }

            int starCount = (width * height) / 400;
            for (int i = 0; i < starCount; i++)
            {
                int x = rng.Next(width);
                int y = rng.Next(height);
                int idx = (y * width + x) * 4;
                byte brightness = (byte)(180 + rng.Next(75));
                pixels[idx] = brightness; pixels[idx + 1] = brightness;
                pixels[idx + 2] = (byte)(brightness + 20); pixels[idx + 3] = 255;
            }

            bmp.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
            bmp.Freeze();
            return bmp;
        }

        // ===== ПЛАТФОРМА (стол) =====
        public static BitmapSource CreatePlatformTile()
        {
            return LoadTile("platform.png", () => CreateProceduralPlatformTile());
        }

        private static BitmapSource CreateProceduralPlatformTile()
        {
            const int w = 32, h = 32;
            var bmp = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
            byte[] pixels = new byte[w * h * 4];
            var rng = new Random(7);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int idx = (y * w + x) * 4;
                    byte r, g, b;

                    if (y == 0 || y == 1)
                    {
                        r = 180; g = 185; b = 200;
                    }
                    else if (y == 2)
                    {
                        r = 140; g = 145; b = 160;
                    }
                    else
                    {
                        byte noise = (byte)(rng.Next(40) - 20);
                        r = (byte)(100 + noise);
                        g = (byte)(100 + noise);
                        b = (byte)(115 + noise);
                    }

                    pixels[idx] = b; pixels[idx + 1] = g;
                    pixels[idx + 2] = r; pixels[idx + 3] = 255;
                }
            }
            bmp.WritePixels(new Int32Rect(0, 0, w, h), pixels, w * 4, 0);
            bmp.Freeze();
            return bmp;
        }

        // ===== ПОЛ (шахматная плитка) =====
        public static BitmapSource CreateFloorTile()
        {
            return LoadTile("floor.png", () => CreateProceduralFloorTile());
        }

        private static BitmapSource CreateProceduralFloorTile()
        {
            // Если floor.png нет — используем процедурную платформу как fallback
            return CreateProceduralPlatformTile();
        }

        // Создание Image для платформы/пола
        public static System.Windows.Shapes.Rectangle CreatePlatform(double width, double height)
        {
            // Определяем тип: если высота >= 40 — это пол, иначе платформа
            bool isFloor = height >= 40;
            var tile = isFloor ? CreateFloorTile() : CreatePlatformTile();

            var rect = new System.Windows.Shapes.Rectangle
            {
                Width = width,
                Height = height,
                Fill = new ImageBrush(tile)
                {
                    TileMode = TileMode.Tile,
                    Viewport = new Rect(0, 0, isFloor ? 32 : 64, isFloor ? 32 : 32),
                    ViewportUnits = BrushMappingMode.Absolute
                }
            };
            return rect;
        }
    }
}