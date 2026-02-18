using SceneVitals.Core.Models;
using SceneVitals.Core.Presets.Models;
using SceneVitals.Core.Scoring;
using SceneVitals.Core.Scoring.Rules;

namespace SceneVitals.Core.Presets;

public static class PresetBuilder
{
    public static SceneVitalsPreset Build(PresetDefinition def)
    {
        var rules = new List<ISceneRule>();
        foreach (var r in def.Rules)
        {
            var rule = r.RuleId switch
            {
                "DrawCall"        => (ISceneRule)new DrawCallRule(def.Target),
                "LightCount"      => new LightCountRule(def.Target),
                "TriangleDensity" => new TriangleDensityRule(),
                "StaticRatio"     => new StaticRatioRule(),
                _                 => null
            };
            if (rule == null) continue;
            rule.SetWeight(r.Weight);
            rules.Add(rule);
        }
        return new SceneVitalsPreset(def.Name, def.Target, rules, new DefaultScoreCalculator());
    }
}