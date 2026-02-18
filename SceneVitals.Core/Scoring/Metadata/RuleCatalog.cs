namespace SceneVitals.Core.Scoring.Metadata;

public static class RuleCatalog
{
    public static IReadOnlyList<RuleMetadata> All { get; } =
    [
        new("DrawCall",        "Draw Calls",       "Detects excessive draw calls.",             ScoreCategory.Rendering, true),
        new("LightCount",      "Lights",            "Counts active lights.",                     ScoreCategory.Lighting,  true),
        new("TriangleDensity", "Triangle Density",  "Detects high triangle density per object.", ScoreCategory.Geometry,  false),
        new("StaticRatio",     "Static Objects",    "Evaluates static vs dynamic ratio.",        ScoreCategory.Static,    false)
    ];
}