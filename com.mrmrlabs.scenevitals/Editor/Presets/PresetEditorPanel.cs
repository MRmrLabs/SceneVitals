using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Presets;
using SceneVitals.Editor.Services;

namespace SceneVitals.Editor.Presets
{
    public class PresetEditorPanel
    {
        private string        _presetName = "MyPreset";
        private TargetProfile _target     = TargetProfile.Mobile;

        public void Draw()
        {
            GUILayout.Label("Preset Editor", EditorStyles.boldLabel);
            _presetName = EditorGUILayout.TextField("Preset Name", _presetName);
            _target     = (TargetProfile)EditorGUILayout.EnumPopup("Base Profile", _target);
            GUILayout.Space(6);

            if (GUILayout.Button("Save Preset"))
                PresetSaveService.SavePreset(_presetName, _target);
        }
    }
}