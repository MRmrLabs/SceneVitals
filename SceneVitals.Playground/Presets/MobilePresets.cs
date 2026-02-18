using SceneVitals.Core.Models;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Scoring;
using SceneVitals.Core.Scoring.Rules;

namespace SceneVitals.Playground.Presets;

public static class MobilePresets
{
    public static SceneVitalsPreset BossFight(TargetProfile target)
    {
        var rules = new List<ISceneRule>
        {
            new DrawCallRule(target),
            new LightCountRule(target),
            new TriangleDensityRule(),
            new StaticRatioRule()
        };
        rules[0].SetWeight(2); rules[2].SetWeight(2);
        return new SceneVitalsPreset("Mobile_BossFight", target, rules, new DefaultScoreCalculator());
    }
}