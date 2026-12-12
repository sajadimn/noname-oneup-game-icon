using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;

public class GameIconTests
{
    private const string Folder = "Assets/Sprites/Icon/";
    [Test]
    public void GI04_WindowSources()
    {
        var window = ScriptableObject.CreateInstance<GameIconWindow>();
        var art = Art();
        var path = Path.Combine(Application.temporaryCachePath, "GameIconTest.png");
        File.WriteAllBytes(path, art.EncodeToPNG());
        try
        {
            window.SelectFile(path);
            window.CreateIcons(GameIconSettings.Default);
            var source = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "512.png");
            Assert.IsFalse(source.isReadable);
            window.SelectAsset(source);
            window.CreateIcons(GameIconSettings.Adaptive);
            var result = new Texture2D(2, 2);
            result.LoadImage(File.ReadAllBytes(Folder + "Adaptive/432.png"));
            Assert.AreEqual(.5f, result.GetPixel(216, 216).r, .03f);
            Object.DestroyImmediate(result);
        }
        finally
        {
            Object.DestroyImmediate(window);
            Object.DestroyImmediate(art);
        }
    }


    private static Texture2D Art(int height = 128)
    {
        var texture = new Texture2D(128, height);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < 128; x++)
                texture.SetPixel(x, y, new Color(x / 127f, y / 127f, 0));
        texture.Apply();
        return texture;
    }

    [Test]
    public void GI01_AssignAndReplace()
    {
        var product = PlayerSettings.productName;
        var art = Art();
        GameIconGenerator.Create(art, GameIconSettings.All);
        var path = Folder + "512.png";
        Assert.AreEqual(path, AssetDatabase.GetAssetPath(PlayerSettings.GetIcons(NamedBuildTarget.Unknown, IconKind.Application).First()));
        var guid = AssetDatabase.AssetPathToGUID(path);
        var bytes = File.ReadAllBytes(path);
        foreach (var target in new[] { NamedBuildTarget.Android, NamedBuildTarget.iOS })
        {
            int count = 0;
            foreach (var kind in PlayerSettings.GetSupportedIconKinds(target))
            foreach (var slot in PlayerSettings.GetPlatformIcons(target, kind))
            {
                count++;
                var layers = slot.GetTextures();
                Assert.AreEqual(slot.maxLayerCount, layers.Length);
                foreach (var layer in layers)
                {
                    Assert.IsNotNull(layer);
                    Assert.AreEqual(slot.width, layer.width);
                    Assert.AreEqual(slot.height, layer.height);
                    Assert.AreEqual(layers[0], layer);
                }
            }
            Assert.AreEqual(target == NamedBuildTarget.Android ? 18 : 19, count);
        }
        foreach (int n in new[] { 81, 108, 162, 216, 324, 432 })
        {
            var icon = new Texture2D(2, 2);
            icon.LoadImage(File.ReadAllBytes(Folder + "Adaptive/" + n + ".png"));
            Assert.IsTrue(icon.GetPixels32().All(p => p.a == 255));
            Assert.AreEqual(icon.GetPixel(n / 3 - 1, n / 2).r, icon.GetPixel(0, n / 2).r, .005f);
            Assert.Greater(icon.GetPixel(n / 2, n / 2).r, .45f);
            Object.DestroyImmediate(icon);
        }
        art.SetPixels(Enumerable.Repeat(Color.blue, 128 * 128).ToArray());
        art.Apply();
        GameIconGenerator.Create(art, GameIconSettings.All);
        Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(path));
        CollectionAssert.AreNotEqual(bytes, File.ReadAllBytes(path));
        Assert.AreEqual(product, PlayerSettings.productName);
        Object.DestroyImmediate(art);
    }

    [Test]
    public void GI02_RejectRectangle()
    {
        var art = Art(64);
        Assert.Throws<ArgumentException>(() => GameIconGenerator.Create(art, GameIconSettings.All));
        Object.DestroyImmediate(art);
    }

    [Test]
    public void GI03_DefaultOnly()
    {
        var path = Folder + "Adaptive/432.png";
        var before = File.Exists(path) ? File.ReadAllBytes(path) : null;
        var art = Art();
        GameIconGenerator.Create(art, GameIconSettings.Default);
        Assert.IsTrue(File.Exists(Folder + "512.png"));
        Assert.AreEqual(before, File.Exists(path) ? File.ReadAllBytes(path) : null);
        Object.DestroyImmediate(art);
    }
}
