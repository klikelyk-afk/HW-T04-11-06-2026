using System;

namespace Rgb
{
    public struct RgbColor
    {
        public int R;
        public int G;
        public int B;

        public RgbColor(int r, int g, int b)
        {
            R = r;
            G = g;
            B = b;
        }

        public string ToHex()
        {
            return $"#{R:X2}{G:X2}{B:X2}";
        }

        public string ToCmyk()
        {
            double rString = R / 255.0;
            double gString = G / 255.0;
            double bString = B / 255.0;

            double k = 1.0 - Math.Max(rString, Math.Max(gString, bString));

            if (k == 1.0)
            {
                return "C: 0%, M: 0%, Y: 0%, K: 100%";
            }

            double c = (1.0 - rString - k) / (1.0 - k);
            double m = (1.0 - gString - k) / (1.0 - k);
            double y = (1.0 - bString - k) / (1.0 - k);

            return $"C: {Math.Round(c * 100)}%, M: {Math.Round(m * 100)}%, Y: {Math.Round(y * 100)}%, K: {Math.Round(k * 100)}%";
        }

        public string ToHsl()
        {
            double rString = R / 255.0;
            double gString = G / 255.0;
            double bString = B / 255.0;

            double max = Math.Max(rString, Math.Max(gString, bString));
            double min = Math.Min(rString, Math.Min(gString, bString));
            double delta = max - min;

            double h = 0, s = 0, l = (max + min) / 2.0;

            if (delta != 0)
            {

                s = l > 0.5 ? delta / (2.0 - max - min) : delta / (max + min);

                if (max == rString)
                    h = (gString - bString) / delta + (gString < bString ? 6 : 0);
                else if (max == gString)
                    h = (bString - rString) / delta + 2;
                else
                    h = (rString - gString) / delta + 4;

                h /= 6.0;
            }

            return $"H: {Math.Round(h * 360)}°, S: {Math.Round(s * 100)}%, L: {Math.Round(l * 100)}%";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            RgbColor myColor = new RgbColor(255, 87, 51);

            Console.WriteLine($"--- Переведення кольору RGB({myColor.R}, {myColor.G}, {myColor.B}) ---");

            Console.WriteLine($"HEX format: {myColor.ToHex()}");

            Console.WriteLine($"CMYK format: {myColor.ToCmyk()}");

            Console.WriteLine($"HSL format: {myColor.ToHsl()}");

            Console.ReadLine();
        }
    }
}