using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SceneVitals.Core;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Results;

namespace SceneVitals.Editor
{
    [InitializeOnLoad]
    public static class SceneVitalsAutoAnalyzer
    {
        public static SceneScore LastResult { get; private set; }
        public static System.Action<SceneScore> OnAnalysisComplete;

        static SceneVitalsAutoAnalyzer()
        {
            // Hooks are now in separate classes under Editor/Hooks/
            // This class only owns the analysis logic
        }

        public static void ClearResult()
        {
            LastResult = null;
            OnAnalysisComplete?.Invoke(null);
        }

        public static SceneScore RunAnalysis()
        {
            var preset = PresetStorage.Get(SceneVitalsPrefs.SelectedPreset);
            if (preset == null)
                throw new System.InvalidOperationException(
                    $"Preset '{SceneVitalsPrefs.SelectedPreset}' not found.");

            var snapshot = SceneSnapshotBuilder.Build();
            LastResult   = SceneVitalsEngine.Analyze(snapshot, preset.Target, preset.Name);
            OnAnalysisComplete?.Invoke(LastResult);

            var config = SceneVitalsConfigLoader.Load();
            if (LastResult.HasCritical && (config?.WarnOnCritical ?? true))
                Debug.LogWarning($"[SceneVitals] Scene has critical issues. Score: {LastResult.Score}/100");

            return LastResult;
        }
    }
}