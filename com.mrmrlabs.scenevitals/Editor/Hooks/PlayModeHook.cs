using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Results;

namespace SceneVitals.Editor.Hooks
{
    [InitializeOnLoad]
    public static class PlayModeHook
    {
        static PlayModeHook()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode) return;
            if (!SceneVitalsPrefs.AutoAnalyze) return;

            var preset = PresetStorage.Get(SceneVitalsPrefs.SelectedPreset);
            if (preset == null) return;

            try
            {
                var result = SceneVitalsAutoAnalyzer.RunAnalysis();

                if (result.HasCritical)
                {
                    var config = SceneVitalsConfigLoader.Load();
                    if (config?.WarnOnCritical ?? true)
                    {
                        bool proceed = EditorUtility.DisplayDialog(
                            "SceneVitals - Critical Issues Detected",
                            $"Scene scored {result.Score}/100 and has critical performance issues.\n\nProceed into Play Mode anyway?",
                            "Play Anyway",
                            "Cancel");

                        if (!proceed)
                            EditorApplication.isPlaying = false;
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[SceneVitals] Play mode analysis failed: {e.Message}");
            }
        }
    }
}