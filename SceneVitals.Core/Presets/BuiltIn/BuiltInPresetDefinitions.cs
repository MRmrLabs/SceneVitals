using SceneVitals.Core.Models;
using SceneVitals.Core.Presets.Models;

namespace SceneVitals.Core.Presets.BuiltIn;

public static class BuiltInPresetDefinitions
{
    public static IEnumerable<PresetDefinition> All() =>
    [
        new() { Name = "Mobile_Default", Target = TargetProfile.Mobile, Rules =
        [
            new() { RuleId = "DrawCall",        Weight = 2 },
            new() { RuleId = "LightCount",      Weight = 1 },
            new() { RuleId = "TriangleDensity", Weight = 2 },
            new() { RuleId = "StaticRatio",     Weight = 1 }
        ]},
        new() { Name = "PC_Default", Target = TargetProfile.PC, Rules =
        [
            new() { RuleId = "DrawCall",        Weight = 1 },
            new() { RuleId = "LightCount",      Weight = 1 },
            new() { RuleId = "TriangleDensity", Weight = 1 },
            new() { RuleId = "StaticRatio",     Weight = 1 }
        ]},
        new() { Name = "VR_Default", Target = TargetProfile.VR, Rules =
        [
            new() { RuleId = "DrawCall",        Weight = 3 },
            new() { RuleId = "LightCount",      Weight = 2 },
            new() { RuleId = "TriangleDensity", Weight = 2 },
            new() { RuleId = "StaticRatio",     Weight = 1 }
        ]}
    ];
}