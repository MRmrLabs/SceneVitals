using UnityEditor;
using UnityEngine;

namespace SceneVitals.Editor.Windows
{
    public class SceneVitalsHelpWindow : EditorWindow
    {
        private Vector2 _scroll;

        [MenuItem("Tools/SceneVitals Help")]
        public static void Open() => GetWindow<SceneVitalsHelpWindow>("SceneVitals Help");

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            Section("Getting Started");
            Info("1. Open Tools > SceneVitals");
            Info("2. Select a preset (Mobile_Default, PC_Default, VR_Default)");
            Info("3. Click Analyze Scene");
            Info("4. Review the score, issues and category bars");

            Section("Score");
            Info("100     = perfect scene");
            Info("80-99   = good, minor issues");
            Info("60-79   = warning, should be addressed");
            Info("0-59    = fail, critical issues present");

            Section("Rules");
            Info("DrawCall        - Checks draw calls against platform limit");
            Info("                  Mobile: 150 | PC: 400 | VR: 200");
            Info("LightCount      - Checks active light count");
            Info("                  Mobile: 2 | PC: 8 | VR: 4");
            Info("TriangleDensity - Flags objects above 50,000 triangles");
            Info("StaticRatio     - Warns if fewer than 50% of objects are static");

            Section("Presets");
            Info("Built-in presets are read-only.");
            Info("Create custom presets via the Preset Editor in the main window.");
            Info("Custom presets are saved as JSON to Assets/SceneVitals/Presets/");
            Info("and are loaded automatically on Editor startup.");

            Section("Auto-Analyze");
            Info("Enable in the toolbar or Project Settings > SceneVitals.");
            Info("Fires on: Play, Scene Save, Scene Open.");
            Info("Build hook warns before building with critical issues.");

            Section("Settings");
            Info("Edit > Project Settings > SceneVitals");
            Info("Config stored at Assets/SceneVitals/SceneVitalsConfig.asset");
            Info("Commit this file so your team shares the same settings.");

            Section("Export");
            Info("Click Export JSON in the main window to save results.");
            Info("JSON can be consumed by CI pipelines or external tools.");

            EditorGUILayout.EndScrollView();
        }

        private static void Section(string title)
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
            var rect = EditorGUILayout.GetControlRect(false, 1);
            EditorGUI.DrawRect(rect, new Color(0.4f, 0.4f, 0.4f));
            EditorGUILayout.Space(2);
        }

        private static void Info(string text)
        {
            EditorGUILayout.LabelField(text, EditorStyles.wordWrappedLabel);
        }
    }
}