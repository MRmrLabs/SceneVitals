using SceneVitals.Core.Models;
using SceneVitals.Core.Scoring;

namespace SceneVitals.Core.Presets;

public record SceneVitalsPreset(string Name, TargetProfile Target, IReadOnlyList<ISceneRule> Rules, IScoreCalculator Calculator);