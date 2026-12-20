using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;

public static class GameIconGenerator
{
    public const string Folder = "Assets/Sprites/Icon";

    private const int MasterSize = 1024;

    public static void Create(Texture2D source, GameIconSettings choices)
    {
        if (source == null || source.width != source.height)
            throw new ArgumentException("Select a square image.");
        if (choices == 0)
            throw new ArgumentException("Select at least one icon type.");

        var plans = new List<(NamedBuildTarget target, PlatformIconKind kind, PlatformIcon[] slots, bool adaptive)>();
        void Include(NamedBuildTarget target, PlatformIconKind kind, bool adaptive = false)
        {
            var slots = PlayerSettings.GetPlatformIcons(target, kind);
            if (slots.Length == 0 || slots.Any(s => s.width != s.height || s.width <= 0))
                throw new InvalidOperationException($"Check installed {target.TargetName} build support and icon sizes.");
            plans.Add((target, kind, slots, adaptive));
        }

#if !UNITY_6000_7_OR_NEWER
        if (choices.HasFlag(GameIconSettings.Legacy))
            Include(NamedBuildTarget.Android, AndroidPlatformIconKind.Legacy);
        if (choices.HasFlag(GameIconSettings.Round))
            Include(NamedBuildTarget.Android, AndroidPlatformIconKind.Round);
#endif
        if (choices.HasFlag(GameIconSettings.Adaptive))
            Include(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, true);
        if (choices.HasFlag(GameIconSettings.iOS))
        {
            var kinds = PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.iOS);
            if (kinds == null || kinds.Length == 0)
                throw new InvalidOperationException("Install iOS Build Support or uncheck iOS.");
            foreach (var kind in kinds)
                Include(NamedBuildTarget.iOS, kind);
        }

        int width = source.width;
        var pixels = source.GetPixels();
        Color[] master = null;
        var outputs = new Dictionary<string, Texture2D>();
        Texture2D Export(int size, bool adaptive)
        {
            string path = adaptive ? $"{Folder}/Adaptive/{size}.png" : $"{Folder}/{size}.png";
            if (outputs.TryGetValue(path, out var existing))
                return existing;
            bool newAsset = !File.Exists(path + ".meta");
            var colors = adaptive
                ? AdaptiveIconGenerator.Generate(master, MasterSize, size)
                : LanczosResampler.Resize(pixels, width, size);
            var output = new Texture2D(size, size, adaptive ? TextureFormat.RGBA32 : TextureFormat.RGB24, false);
            try
            {
                output.SetPixels(colors);
                output.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(path, output.EncodeToPNG());
            }
            finally
            {
                Object.DestroyImmediate(output);
            }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            if (newAsset)
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.alphaIsTransparency = true;
                importer.maxTextureSize = Math.Max(importer.maxTextureSize, size);
                importer.SaveAndReimport();
            }
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (!texture || texture.width != size || texture.height != size)
                throw new InvalidOperationException($"Check texture import overrides for {path}.");
            outputs.Add(path, texture);
            return texture;
        }

        if (choices.HasFlag(GameIconSettings.Adaptive))
        {
            Export(MasterSize, false);
            var image = new Texture2D(2, 2, TextureFormat.RGB24, false);
            try
            {
                if (!image.LoadImage(File.ReadAllBytes($"{Folder}/{MasterSize}.png")) ||
                    image.width != MasterSize || image.height != MasterSize)
                    throw new InvalidOperationException("Cannot read the 1024.png adaptive icon source.");
                master = image.GetPixels();
            }
            finally
            {
                Object.DestroyImmediate(image);
            }
        }

        var fallback = choices.HasFlag(GameIconSettings.Default) ? Export(512, false) : null;
        foreach (var plan in plans)
            foreach (var slot in plan.slots)
                slot.SetTextures(Enumerable.Repeat(Export(slot.width, plan.adaptive), slot.maxLayerCount).ToArray());

        if (fallback)
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { fallback }, IconKind.Application);
        foreach (var plan in plans)
            PlayerSettings.SetPlatformIcons(plan.target, plan.kind, plan.slots);
        AssetDatabase.SaveAssets();
    }
}
