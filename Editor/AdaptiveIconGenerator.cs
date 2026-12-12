using UnityEngine;

internal static class AdaptiveIconGenerator
{
    private const float CornerInset = 0.12f;

    internal static Color[] Generate(Color[] source, int width, int size)
    {
        return FullBleed(source, width, width, size, Mathf.RoundToInt(size * (72f / 108f)));
    }

    private static Color[] FullBleed(Color[] source, int width, int height, int size, int artSize)
    {
        var art = new Texture2D(artSize, artSize, TextureFormat.RGBA32, false);
        try
        {
            art.SetPixels(Downscale(source, width, height, artSize));
            art.Apply();
            art.wrapMode = TextureWrapMode.Clamp;
            art.filterMode = FilterMode.Bilinear;
            var pixels = new Color[size * size];
            float offset = (size - artSize) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = Mirror((x + 0.5f - offset) / artSize);
                    float v = Mirror((y + 0.5f - offset) / artSize);
                    Color edge = art.GetPixelBilinear(Mathf.Clamp(u, CornerInset, 1f - CornerInset), Mathf.Clamp(v, CornerInset, 1f - CornerInset));
                    Color top = art.GetPixelBilinear(u, v);
                    pixels[y * size + x] = Color.Lerp(new Color(edge.r, edge.g, edge.b, 1f), new Color(top.r, top.g, top.b, 1f), top.a);
                }
            }
            return pixels;
        }
        finally
        {
            Object.DestroyImmediate(art);
        }
    }

    private static float Mirror(float t)
    {
        if (t < 0f)
        {
            return Mathf.Min(-t, 1f);
        }
        if (t > 1f)
        {
            return Mathf.Max(2f - t, 0f);
        }
        return t;
    }

    internal static Color[] Downscale(Color[] source, int width, int height, int size)
    {
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            int y0 = y * height / size;
            int y1 = Mathf.Max(y0 + 1, (y + 1) * height / size);
            for (int x = 0; x < size; x++)
            {
                int x0 = x * width / size;
                int x1 = Mathf.Max(x0 + 1, (x + 1) * width / size);
                float r = 0f, g = 0f, b = 0f, a = 0f;
                for (int sy = y0; sy < y1; sy++)
                {
                    for (int sx = x0; sx < x1; sx++)
                    {
                        Color c = source[sy * width + sx];
                        r += c.r * c.a;
                        g += c.g * c.a;
                        b += c.b * c.a;
                        a += c.a;
                    }
                }
                int count = (y1 - y0) * (x1 - x0);
                pixels[y * size + x] = a > 0f ? new Color(r / a, g / a, b / a, a / count) : Color.clear;
            }
        }
        return pixels;
    }
}
