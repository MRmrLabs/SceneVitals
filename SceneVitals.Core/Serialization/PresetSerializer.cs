using System.Text.Json;
using SceneVitals.Core.Presets.Models;

namespace SceneVitals.Core.Serialization;

public static class PresetSerializer
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, IncludeFields = true };

    public static void Save(string path, PresetDefinition def)
        => File.WriteAllText(path, JsonSerializer.Serialize(def, Options));
}