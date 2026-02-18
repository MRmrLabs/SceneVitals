using SceneVitals.Core.Models;
using SceneVitals.Core.Presets.Models;

namespace SceneVitals.Core.Presets;

public static class PresetFactory
{
    public static PresetDefinition CreateFromProfile(string name, TargetProfile target) => new()
    {
        Name   = name,
        Target = target,
        Rules  =
        [
            new() { RuleId = "DrawCall",        Weight = 2 },
            new() { RuleId = "LightCount",      Weight = 1 },
            new() { RuleId = "TriangleDensity", Weight = 2 },
            new() { RuleId = "StaticRatio",     Weight = 1 }
        ]
    };
}