using UnityEditor;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Serialization;

namespace SceneVitals.Unity.Editor.Services;

public static class PresetSaveService
{
    public static void SavePreset(string presetName, TargetProfile baseProfile)
    {
        var path = EditorUtility.SaveFilePanel("Save SceneVitals Preset", "Assets", presetName, "json");
        if (string.IsNullOrEmpty(path)) return;

        var definition = PresetFactory.CreateFromProfile(presetName, baseProfile);
        PresetSerializer.Save(path, definition);
        PresetStorage.Register(definition);
    }
}