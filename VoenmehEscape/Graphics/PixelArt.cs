using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace VoenmehEscape.Graphics
{
    public static class PixelArt
    {
        private static readonly Dictionary<char, Color> Palette = new Dictionary<char, Color>
        {
            { '.', Colors.Transparent },
            { '#', Color.FromRgb(20, 20, 25) },
            { 'w', Color.FromRgb(245, 245, 245) },
            { 'r', Color.FromRgb(220, 60, 60) },
            { 'R', Color.FromRgb(150, 30, 30) },
            { 'o', Color.FromRgb(240, 130, 40) },
            { 'y', Color.FromRgb(240, 200, 60) },
            { 'Y', Color.FromRgb(200, 160, 40) },
            { 'g', Color.FromRgb(80, 200, 90) },
            { 'G', Color.FromRgb(40, 130, 60) },
            { 'b', Color.FromRgb(70, 130, 220) },
            { 'B', Color.FromRgb(40, 70, 140) },
            { 'c', Color.FromRgb(90, 220, 230) },
            { 'p', Color.FromRgb(220, 90, 200) },
            { 'v', Color.FromRgb(150, 90, 200) },
            { 'k', Color.FromRgb(120, 80, 50) },
            { 'K', Color.FromRgb(170, 120, 70) },
            { 's', Color.FromRgb(160, 160, 170) },
            { 'S', Color.FromRgb(90, 90, 100) },
            { 'f', Color.FromRgb(240, 200, 170) },
        };

        public static BitmapSource CreateBitmap(string[] grid)
        {
            int h = grid.Length;
            int w = grid[0].Length;
            var bmp = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
            byte[] pixels = new byte[w * h * 4];
            for (int y = 0; y < h; y++)
            {
                string row = grid[y];
                for (int x = 0; x < w; x++)
                {
                    char c = x < row.Length ? row[x] : '.';
                    Color col = Palette.TryGetValue(c, out var cc) ? cc : Colors.Transparent;
                    int idx = (y * w + x) * 4;
                    pixels[idx] = col.B; pixels[idx + 1] = col.G;
                    pixels[idx + 2] = col.R; pixels[idx + 3] = col.A;
                }
            }
            bmp.WritePixels(new Int32Rect(0, 0, w, h), pixels, w * 4, 0);
            bmp.Freeze();
            return bmp;
        }

        public static Image CreateImage(string[] grid, double width, double height)
        {
            var img = new Image
            {
                Source = CreateBitmap(grid),
                Width = width,
                Height = height,
                Stretch = Stretch.Fill
            };
            RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.NearestNeighbor);
            return img;
        }
    }
}