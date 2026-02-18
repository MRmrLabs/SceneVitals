using SceneVitals.Core.Presets.Models;
using SceneVitals.Core.Serialization;

namespace SceneVitals.Core.Presets;

public static class PresetStorage
{
    private static readonly Dictionary<string, SceneVitalsPreset> _cache = new();
    private static bool _initialized;

    public static void Initialize(IEnumerable<PresetDefinition> builtIn)
    {
        if (_initialized) return;
        foreach (var def in builtIn) Register(def);
        _initialized = true;
    }

    public static void Register(PresetDefinition definition)
        => _cache[PresetBuilder.Build(definition).Name] = PresetBuilder.Build(definition);

    public static void LoadFromFile(string path) => Register(PresetDeserializer.Load(path));

    public static SceneVitalsPreset? Get(string name)
        => _cache.TryGetValue(name, out var p) ? p : null;

    public static bool Exists(string name) => _cache.ContainsKey(name);

    public static IEnumerable<string> ListNames() => _cache.Keys;

    public static void Reset()
    {
        _cache.Clear();
        _initialized = false;
    }
}