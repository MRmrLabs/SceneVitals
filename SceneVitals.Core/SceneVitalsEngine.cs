using SceneVitals.Core.Models;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring;

namespace SceneVitals.Core;

public static class SceneVitalsEngine
{
    public static SceneScore Analyze(SceneSnapshot snapshot, TargetProfile target, string presetName)
        => new SceneScorer(PresetResolver.Resolve(target, presetName)).Score(snapshot);
}