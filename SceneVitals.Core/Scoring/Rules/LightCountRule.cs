using SceneVitals.Core.Models;
using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring.Rules;

public class LightCountRule : ISceneRule
{
    private readonly TargetProfile _target;
    public ScoreCategory Category => ScoreCategory.Lighting;
    public int Weight { get; private set; } = 1;
    public LightCountRule(TargetProfile target) => _target = target;
    public void SetWeight(int weight) => Weight = weight;

    public void Evaluate(SceneSnapshot snapshot, IList<SceneIssue> issues)
    {
        int max = SceneLimits.MaxLights(_target);
        if (snapshot.LightCount > max)
            issues.Add(new SceneIssue
            {
                Severity = IssueSeverity.Warning,
                Category = Category,
                Message  = $"Too many lights for {_target}. ({snapshot.LightCount} / {max}). Consider baking or removing lights."
            });
    }
}