using UnityEditor;

namespace SceneVitals.Editor
{
    public static class SceneVitalsPrefs
    {
        private const string KeySelectedPreset = "SceneVitals.SelectedPreset";
        private const string KeyAutoAnalyze    = "SceneVitals.AutoAnalyze";

        public static string SelectedPreset
        {
            get => EditorPrefs.GetString(KeySelectedPreset, "Mobile_Default");
            set => EditorPrefs.SetString(KeySelectedPreset, value);
        }

        public static bool AutoAnalyze
        {
            get => EditorPrefs.GetBool(KeyAutoAnalyze, false);
            set => EditorPrefs.SetBool(KeyAutoAnalyze, value);
        }

        public static void Reset()
        {
            EditorPrefs.DeleteKey(KeySelectedPreset);
            EditorPrefs.DeleteKey(KeyAutoAnalyze);
        }
    }
}