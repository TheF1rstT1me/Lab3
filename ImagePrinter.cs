using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Text;

namespace BasicProgram3
{
    static class ImagePrinter
    {
        private const string ImagesFolder = "Images";

        public static void Print(string imageName, int width = 60)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ImagesFolder, imageName);

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Изображение не найдено: {filePath}");
                return;
            }

            using Bitmap original = new Bitmap(filePath);

            int height = (int)(original.Height * ((double)width / original.Width) / 2);
            int pixelHeight = height * 2;

            using Bitmap resized = new Bitmap(width, pixelHeight);

            // Качественное масштабирование вместо Nearest Neighbor
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(original, 0, 0, width, pixelHeight);
            }

            StringBuilder sb = new StringBuilder();

            for (int y = 0; y < resized.Height; y += 2)
            {
                for (int x = 0; x < resized.Width; x++)
                {
                    Color top = resized.GetPixel(x, y);
                    Color bottom = (y + 1 < resized.Height) ? resized.GetPixel(x, y + 1) : Color.Black;

                    sb.Append($"\u001b[38;2;{top.R};{top.G};{top.B}m");
                    sb.Append($"\u001b[48;2;{bottom.R};{bottom.G};{bottom.B}m");
                    sb.Append('▀');
                }
                sb.Append("\u001b[0m\n");
            }

            Console.Write(sb.ToString());
        }
    }
}