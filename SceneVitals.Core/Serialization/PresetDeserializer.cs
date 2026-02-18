using System.Text.Json;
using SceneVitals.Core.Presets.Models;

namespace SceneVitals.Core.Serialization;

public static class PresetDeserializer
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static PresetDefinition Load(string path)
    {
        if (!File.Exists(path)) throw new FileNotFoundException($"Preset not found: {path}");
        return JsonSerializer.Deserialize<PresetDefinition>(File.ReadAllText(path), Options)
               ?? throw new InvalidDataException($"Invalid preset: {path}");
    }
}