using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Presets;
using SceneVitals.Runtime;

namespace SceneVitals.Editor
{
    public static class SceneVitalsSettingsProvider
    {
        [SettingsProvider]
        public static SettingsProvider Create()
        {
            return new SettingsProvider("Project/SceneVitals", SettingsScope.Project)
            {
                label      = "SceneVitals",
                guiHandler = _ => DrawGUI(),
                keywords   = new HashSet<string> { "SceneVitals", "performance", "scene", "analysis" }
            };
        }

        private static void DrawGUI()
        {
            var config = SceneVitalsConfigLoader.Load();
            if (config == null)
            {
                EditorGUILayout.HelpBox("Could not load SceneVitals config.", MessageType.Error);
                return;
            }

            EditorGUI.BeginChangeCheck();

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Analysis", EditorStyles.boldLabel);

            var presets  = new List<string>(PresetStorage.ListNames());
            if (presets.Count > 0)
            {
                int current = Mathf.Max(0, presets.IndexOf(config.DefaultPreset));
                int next    = EditorGUILayout.Popup("Default Preset", current, presets.ToArray());
                config.DefaultPreset = presets[next];
            }
            else
            {
                EditorGUILayout.HelpBox("No presets registered yet.", MessageType.Warning);
            }

            config.AutoAnalyze   = EditorGUILayout.Toggle("Auto-Analyze", config.AutoAnalyze);
            config.WarnOnCritical = EditorGUILayout.Toggle("Warn On Critical", config.WarnOnCritical);

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Paths", EditorStyles.boldLabel);
            config.CustomPresetsFolder = EditorGUILayout.TextField("Presets Folder", config.CustomPresetsFolder);
            config.ExportFolder        = EditorGUILayout.TextField("Export Folder",  config.ExportFolder);

            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(config);
                AssetDatabase.SaveAssets();

                // Sync EditorPrefs so the window and auto-analyzer stay in sync
                SceneVitalsPrefs.SelectedPreset = config.DefaultPreset;
                SceneVitalsPrefs.AutoAnalyze    = config.AutoAnalyze;
            }

            EditorGUILayout.Space(12);

            if (GUILayout.Button("Reset to Defaults", GUILayout.Width(140)))
            {
                config.DefaultPreset       = "Mobile_Default";
                config.AutoAnalyze         = false;
                config.WarnOnCritical      = true;
                config.CustomPresetsFolder = "Assets/SceneVitals/Presets";
                config.ExportFolder        = "Assets/SceneVitals/Exports";
                EditorUtility.SetDirty(config);
                AssetDatabase.SaveAssets();
                SceneVitalsPrefs.Reset();
            }

            EditorGUILayout.Space(8);
            EditorGUILayout.HelpBox(
                "Settings are stored in Assets/SceneVitals/SceneVitalsConfig.asset and can be committed to version control.",
                MessageType.Info);
        }
    }
}