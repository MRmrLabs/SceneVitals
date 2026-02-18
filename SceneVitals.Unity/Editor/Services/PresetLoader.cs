using UnityEditor;
using System.IO;
using UnityEngine;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Serialization;

namespace SceneVitals.Unity.Editor.Services;

public static class PresetLoader
{
    private const string PresetsPath = "Assets/SceneVitals/Presets";

    [InitializeOnLoadMethod]
    public static void Initialize()
    {
        if (!Directory.Exists(PresetsPath)) { Directory.CreateDirectory(PresetsPath); return; }

        foreach (var file in Directory.GetFiles(PresetsPath, "*.json"))
        {
            try
            {
                var definition = PresetDeserializer.Load(file);
                PresetStorage.Register(definition);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[SceneVitals] Failed to load preset '{file}': {e.Message}");
            }
        }
    }
}