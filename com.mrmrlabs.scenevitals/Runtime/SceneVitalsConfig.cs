using UnityEngine;

namespace SceneVitals.Runtime
{
    [CreateAssetMenu(fileName = "SceneVitalsConfig", menuName = "SceneVitals/Config")]
    public class SceneVitalsConfig : ScriptableObject
    {
        public const string AssetPath = "Assets/SceneVitals/SceneVitalsConfig.asset";

        [Tooltip("Preset used when analyzing. Must match the target platform.")]
        public string DefaultPreset = "Mobile_Default";

        [Tooltip("Automatically analyze on Play and Scene Save.")]
        public bool AutoAnalyze = false;

        [Tooltip("Log a warning to the console if the scene has critical issues.")]
        public bool WarnOnCritical = true;

        [Tooltip("Folder where custom JSON presets are stored.")]
        public string CustomPresetsFolder = "Assets/SceneVitals/Presets";

        [Tooltip("Folder where JSON exports are saved.")]
        public string ExportFolder = "Assets/SceneVitals/Exports";
    }
}