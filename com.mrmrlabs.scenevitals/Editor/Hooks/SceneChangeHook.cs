using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace SceneVitals.Editor.Hooks
{
    [InitializeOnLoad]
    public static class SceneChangeHook
    {
        static SceneChangeHook()
        {
            EditorSceneManager.sceneOpened += OnSceneOpened;
        }

        private static void OnSceneOpened(Scene scene, OpenSceneMode mode)
        {
            // Clear last result so stale data from the previous scene is not shown
            SceneVitalsAutoAnalyzer.ClearResult();

            if (!SceneVitalsPrefs.AutoAnalyze) return;

            // Small delay so Unity finishes loading the scene before we analyze
            EditorApplication.delayCall += () =>
            {
                try { SceneVitalsAutoAnalyzer.RunAnalysis(); }
                catch { }
            };
        }
    }
}