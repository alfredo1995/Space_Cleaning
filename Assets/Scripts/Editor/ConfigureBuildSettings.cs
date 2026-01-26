using UnityEditor;
using UnityEngine;
using System.Linq;

public class ConfigureBuildSettings
{
    [MenuItem("Tools/Configure Build Settings")]
    public static void SetupBuildSettings()
    {
        var scenesToInclude = new[]
        {
            "Assets/Scenes/Scene.MainMenu.unity",
            "Assets/Scenes/Scene.Game.Debris.unity"
        };

        var existingScenes = scenesToInclude
            .Where(path => System.IO.File.Exists(path))
            .Select(path => new EditorBuildSettingsScene(path, true))
            .ToArray();

        EditorBuildSettings.scenes = existingScenes;

        Debug.Log($"✅ Build Settings configurado com {existingScenes.Length} cenas:");
        for (int i = 0; i < existingScenes.Length; i++)
        {
            Debug.Log($"   [{i}] {existingScenes[i].path}");
        }

        AssetDatabase.SaveAssets();
    }
}
