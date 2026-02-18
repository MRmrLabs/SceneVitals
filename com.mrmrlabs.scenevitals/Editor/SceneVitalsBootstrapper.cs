using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Presets.BuiltIn;

namespace SceneVitals.Editor
{
    [InitializeOnLoad]
    public static class SceneVitalsBootstrapper
    {
        static SceneVitalsBootstrapper()
        {
            PresetStorage.Initialize(BuiltInPresetDefinitions.All());
            LoadCustomPresets();
            SyncConfigToPrefs();
            EditorApplication.projectChanged += OnProjectChanged;
        }

        private static void LoadCustomPresets()
        {
            var config      = SceneVitalsConfigLoader.Load();
            string presetsPath = config?.CustomPresetsFolder ?? "Assets/SceneVitals/Presets";

            if (!System.IO.Directory.Exists(presetsPath))
            {
                System.IO.Directory.CreateDirectory(presetsPath);
                return;
            }

            int loaded = 0;
            foreach (var file in System.IO.Directory.GetFiles(presetsPath, "*.json"))
            {
                try
                {
                    PresetStorage.LoadFromFile(file);
                    loaded++;
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[SceneVitals] Could not load preset '{file}': {e.Message}");
                }
            }

            if (loaded > 0)
                Debug.Log($"[SceneVitals] Loaded {loaded} custom preset(s) from {presetsPath}");
        }

        private static void SyncConfigToPrefs()
        {
            var config = SceneVitalsConfigLoader.Load();
            if (config == null) return;
            SceneVitalsPrefs.SelectedPreset = config.DefaultPreset;
            SceneVitalsPrefs.AutoAnalyze    = config.AutoAnalyze;
        }

        private static void OnProjectChanged()
        {
            PresetStorage.Reset();
            PresetStorage.Initialize(BuiltInPresetDefinitions.All());
            SceneVitalsConfigLoader.Invalidate();
            LoadCustomPresets();
            SyncConfigToPrefs();
        }
    }
}