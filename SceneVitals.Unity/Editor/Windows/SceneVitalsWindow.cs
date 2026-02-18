using UnityEditor;
using UnityEngine;
using SceneVitals.Core;
using SceneVitals.Core.Models;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Results;
using SceneVitals.Unity.Editor.Presets;
using System.Linq;

namespace SceneVitals.Unity.Editor.Windows;

public class SceneVitalsWindow : EditorWindow
{
    private string _selectedPreset  = "";
    private SceneScore? _lastResult;
    private PresetEditorPanel _presetPanel = new();

    [MenuItem("Tools/SceneVitals")]
    public static void Open() => GetWindow<SceneVitalsWindow>("SceneVitals");

    private void OnEnable() => _presetPanel = new PresetEditorPanel();

    private void OnGUI()
    {
        GUILayout.Label("SceneVitals Analysis", EditorStyles.boldLabel);

        var presets = PresetStorage.ListNames().ToList();
        if (string.IsNullOrEmpty(_selectedPreset) && presets.Count > 0) _selectedPreset = presets[0];

        if (presets.Count > 0)
        {
            int idx     = Mathf.Max(0, presets.IndexOf(_selectedPreset));
            _selectedPreset = presets[EditorGUILayout.Popup("Active Preset", idx, presets.ToArray())];
        }

        GUILayout.Space(8);

        if (GUILayout.Button("Analyze Scene", GUILayout.Height(30)))
        {
            var preset = PresetStorage.Get(_selectedPreset);
            if (preset == null) { EditorUtility.DisplayDialog("SceneVitals", $"Preset '{_selectedPreset}' not found.", "OK"); return; }

            _lastResult = SceneVitalsEngine.Analyze(SceneSnapshotBuilder.Build(), preset.Target, _selectedPreset);
        }

        GUILayout.Space(8);
        _presetPanel.Draw();

        GUILayout.Space(8);
        if (_lastResult != null) SceneVitals.Unity.Editor.ResultsPanel.Draw(_lastResult);
    }
}