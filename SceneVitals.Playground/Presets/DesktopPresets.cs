using SceneVitals.Core.Models;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Scoring;
using SceneVitals.Core.Scoring.Rules;

namespace SceneVitals.Playground.Presets;

public static class DesktopPresets
{
    public static SceneVitalsPreset Default(TargetProfile target)
    {
        var rules = new List<ISceneRule>
        {
            new DrawCallRule(target),
            new LightCountRule(target),
            new TriangleDensityRule(),
            new StaticRatioRule()
        };
        return new SceneVitalsPreset("PC_Default", target, rules, new DefaultScoreCalculator());
    }
}