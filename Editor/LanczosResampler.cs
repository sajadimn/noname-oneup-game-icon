using System;
using UnityEngine;

internal static class LanczosResampler
{
    private const int Radius = 3;

    private readonly struct Filter
    {
        public readonly int First;
        public readonly float[] Weights;

        public Filter(int index, int width, int size)
        {
            double scale = (double)width / size;
            double step = Math.Max(1, scale);
            double center = (index + 0.5) * scale - 0.5;
            First = Math.Max(0, (int)Math.Ceiling(center - Radius * step));
            int last = Math.Min(width - 1, (int)Math.Floor(center + Radius * step));
            Weights = new float[last - First + 1];
            double sum = 0;
            for (int i = 0; i < Weights.Length; i++)
            {
                double x = (First + i - center) / step;
                double weight = Sinc(x) * Sinc(x / Radius);
                sum += weight;
                Weights[i] = (float)weight;
            }
            for (int i = 0; i < Weights.Length; i++)
                Weights[i] /= (float)sum;
        }

        private static double Sinc(double x)
        {
            return x == 0 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x);
        }
    }

    public static Color[] Resize(Color[] pixels, int width, int size)
    {
        if (width == size)
            return pixels;

        var filters = new Filter[size];
        for (int i = 0; i < size; i++)
            filters[i] = new Filter(i, width, size);

        var rows = new Color[width * size];
        for (int y = 0; y < width; y++)
        {
            for (int x = 0; x < size; x++)
            {
                var filter = filters[x];
                var sum = Color.clear;
                for (int i = 0; i < filter.Weights.Length; i++)
                {
                    var pixel = pixels[y * width + filter.First + i];
                    float weight = pixel.a * filter.Weights[i];
                    sum.r += pixel.r * weight;
                    sum.g += pixel.g * weight;
                    sum.b += pixel.b * weight;
                    sum.a += weight;
                }
                rows[y * size + x] = sum;
            }
        }

        var result = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            var filter = filters[y];
            for (int x = 0; x < size; x++)
            {
                var sum = Color.clear;
                for (int i = 0; i < filter.Weights.Length; i++)
                    sum += rows[(filter.First + i) * size + x] * filter.Weights[i];
                result[y * size + x] = sum.a > 0.00001f
                    ? new Color(sum.r / sum.a, sum.g / sum.a, sum.b / sum.a, Mathf.Clamp01(sum.a))
                    : Color.clear;
            }
        }
        return result;
    }
}
