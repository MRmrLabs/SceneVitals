using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Presets;
using SceneVitals.Unity.Editor.Services;

namespace SceneVitals.Unity.Editor.Presets;

public class PresetEditorPanel
{
    private string _presetName    = "MyPreset";
    private TargetProfile _target = TargetProfile.Mobile;

    public void Draw()
    {
        GUILayout.Label("Preset Editor", EditorStyles.boldLabel);
        _presetName = EditorGUILayout.TextField("Preset Name", _presetName);
        _target     = (TargetProfile)EditorGUILayout.EnumPopup("Base Profile", _target);
        GUILayout.Space(10);
        if (GUILayout.Button("Save Preset"))
            PresetSaveService.SavePreset(_presetName, _target);
    }
}