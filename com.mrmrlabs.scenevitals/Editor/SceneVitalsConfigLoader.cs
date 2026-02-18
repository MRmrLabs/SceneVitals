using UnityEditor;
using UnityEngine;
using SceneVitals.Runtime;

namespace SceneVitals.Editor
{
    public static class SceneVitalsConfigLoader
    {
        private static SceneVitalsConfig _cached;

        public static SceneVitalsConfig Load()
        {
            if (_cached != null) return _cached;

            _cached = AssetDatabase.LoadAssetAtPath<SceneVitalsConfig>(SceneVitalsConfig.AssetPath);

            if (_cached == null)
                _cached = CreateDefault();

            return _cached;
        }

        private static SceneVitalsConfig CreateDefault()
        {
            const string dir = "Assets/SceneVitals";
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);

            var config = ScriptableObject.CreateInstance<SceneVitalsConfig>();
            AssetDatabase.CreateAsset(config, SceneVitalsConfig.AssetPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[SceneVitals] Created default config at " + SceneVitalsConfig.AssetPath);
            return config;
        }

        public static void Invalidate() => _cached = null;
    }
}