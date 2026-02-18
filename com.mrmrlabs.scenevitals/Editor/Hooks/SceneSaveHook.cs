using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using SceneVitals.Core.Presets;

namespace SceneVitals.Editor.Hooks
{
    [InitializeOnLoad]
    public static class SceneSaveHook
    {
        static SceneSaveHook()
        {
            EditorSceneManager.sceneSaved += OnSceneSaved;
        }

        private static void OnSceneSaved(Scene scene)
        {
            if (!SceneVitalsPrefs.AutoAnalyze) return;

            var preset = PresetStorage.Get(SceneVitalsPrefs.SelectedPreset);
            if (preset == null) return;

            try
            {
                var result = SceneVitalsAutoAnalyzer.RunAnalysis();
                Debug.Log($"[SceneVitals] Scene saved. Score: {result.Score}/100 | Issues: {result.Issues.Count}");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[SceneVitals] Scene save analysis failed: {e.Message}");
            }
        }
    }
}