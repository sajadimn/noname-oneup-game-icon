using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public sealed class GameIconWindow : EditorWindow
{
    private Texture2D asset;
    private Texture2D preview;
    private string filename;
    private string message;
    private MessageType severity;
    private GameIconSettings choices = GameIconSettings.All;

    [MenuItem("OneUp/Game Icon")]
    public static void Open()
    {
        var window = GetWindow<GameIconWindow>("Game Icon");
        window.minSize = new Vector2(360, 510);
    }

    public void SelectFile(string path)
    {
        var next = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        try
        {
            if (!next.LoadImage(File.ReadAllBytes(path)) || next.width != next.height)
                throw new ArgumentException("Choose a square PNG or JPEG.");
        }
        catch
        {
            DestroyImmediate(next);
            throw;
        }
        Clear();
        preview = next;
        filename = Path.GetFileName(path);
    }

    public void SelectAsset(Texture2D texture)
    {
        if (!texture)
        {
            Clear();
            return;
        }
        string path = AssetDatabase.GetAssetPath(texture);
        if (!string.IsNullOrEmpty(path) && File.Exists(path))
            SelectFile(path);
        else if (texture.isReadable)
        {
            Clear();
            preview = Instantiate(texture);
            filename = texture.name;
        }
        else
            throw new ArgumentException("Choose a PNG or JPEG asset.");
        asset = texture;
    }

    public void CreateIcons(GameIconSettings targets)
    {
        GameIconGenerator.Create(preview, targets);
        message = "Icons created and assigned in Player Settings.";
        severity = MessageType.Info;
    }

    private void Clear()
    {
        if (preview)
            DestroyImmediate(preview);
        preview = null;
        asset = null;
        filename = null;
        message = null;
    }

    private void OnDisable()
    {
        Clear();
    }

    private void Toggle(string label, GameIconSettings flag)
    {
        if (EditorGUILayout.ToggleLeft(label, choices.HasFlag(flag)))
            choices |= flag;
        else
            choices &= ~flag;
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Source artwork", EditorStyles.boldLabel);
        var rect = GUILayoutUtility.GetRect(140, 140, GUILayout.ExpandWidth(true));
        if (preview)
            GUI.DrawTexture(rect, preview, ScaleMode.ScaleToFit);
        else
            GUI.Box(rect, "Choose a square PNG or JPEG\n1024 × 1024 or larger recommended");
        if (preview)
            EditorGUILayout.LabelField($"{filename}   {preview.width} × {preview.height}", EditorStyles.centeredGreyMiniLabel);
        var selected = (Texture2D)EditorGUILayout.ObjectField("Source icon", asset, typeof(Texture2D), false);
        try
        {
            if (selected != asset)
                SelectAsset(selected);
            if (GUILayout.Button("Browse…"))
            {
                var path = EditorUtility.OpenFilePanelWithFilters("Select game icon", "", new[] { "Images", "png,jpg,jpeg" });
                if (!string.IsNullOrEmpty(path))
                    SelectFile(path);
            }
        }
        catch (Exception error)
        {
            Clear();
            message = error.Message;
            severity = MessageType.Error;
        }
        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Create and assign", EditorStyles.boldLabel);
        Toggle("Default icon", GameIconSettings.Default);
#if !UNITY_6000_7_OR_NEWER
        Toggle("Android legacy", GameIconSettings.Legacy);
        Toggle("Android round", GameIconSettings.Round);
#endif
        Toggle("Android adaptive", GameIconSettings.Adaptive);
        Toggle("iOS", GameIconSettings.iOS);
        EditorGUILayout.HelpBox($"Replaces matching files in {GameIconGenerator.Folder}. Legacy and round share files. Adaptive also writes 1024.png.", MessageType.Info);
        using (new EditorGUI.DisabledScope(!preview || choices == 0))
        {
            if (GUILayout.Button("Create Icon", GUILayout.Height(32)))
            {
                try
                {
                    CreateIcons(choices);
                }
                catch (Exception error)
                {
                    message = error.Message;
                    severity = MessageType.Error;
                    Debug.LogException(error);
                }
            }
        }
        if (!string.IsNullOrEmpty(message))
            EditorGUILayout.HelpBox(message, severity);
    }
}
