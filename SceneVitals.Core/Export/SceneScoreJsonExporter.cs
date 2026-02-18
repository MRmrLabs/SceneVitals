using System.Text.Json;
using System.Text.Json.Serialization;
using SceneVitals.Core.Results;

namespace SceneVitals.Core.Export;

public static class SceneScoreJsonExporter
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented        = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters           = { new JsonStringEnumConverter() }
    };

    public static string ToJson(SceneScore score) => JsonSerializer.Serialize(score, Options);
    public static void ToFile(SceneScore score, string path) => File.WriteAllText(path, ToJson(score));
}