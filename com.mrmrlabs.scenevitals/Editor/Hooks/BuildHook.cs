using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using SceneVitals.Core.Presets;

namespace SceneVitals.Editor.Hooks
{
    public class BuildHook : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            var config = SceneVitalsConfigLoader.Load();
            if (config == null) return;

            var preset = PresetStorage.Get(config.DefaultPreset);
            if (preset == null)
            {
                Debug.LogWarning($"[SceneVitals] Build check skipped: preset '{config.DefaultPreset}' not found.");
                return;
            }

            try
            {
                var snapshot = SceneSnapshotBuilder.Build();
                var result   = SceneVitals.Core.SceneVitalsEngine.Analyze(snapshot, preset.Target, preset.Name);

                if (result.HasCritical)
                {
                    bool proceed = EditorUtility.DisplayDialog(
                        "SceneVitals - Critical Issues Detected",
                        $"Scene scored {result.Score}/100 and has {result.Issues.Count} issue(s).\n\nBuilding with critical performance issues is not recommended.\n\nProceed anyway?",
                        "Build Anyway",
                        "Cancel Build");

                    if (!proceed)
                        throw new BuildFailedException("[SceneVitals] Build cancelled due to critical scene issues.");
                }
                else
                {
                    Debug.Log($"[SceneVitals] Build check passed. Score: {result.Score}/100");
                }
            }
            catch (BuildFailedException)
            {
                throw;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[SceneVitals] Build check failed: {e.Message}");
            }
        }
    }
}