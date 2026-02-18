using SceneVitals.Core.Models;
using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring.Rules;

public class DrawCallRule : ISceneRule
{
    private readonly TargetProfile _target;
    public ScoreCategory Category => ScoreCategory.Rendering;
    public int Weight { get; private set; } = 2;
    public DrawCallRule(TargetProfile target) => _target = target;
    public void SetWeight(int weight) => Weight = weight;

    public void Evaluate(SceneSnapshot snapshot, IList<SceneIssue> issues)
    {
        int max = SceneLimits.MaxDrawCalls(_target);
        if (snapshot.DrawCallCount > max)
            issues.Add(new SceneIssue
            {
                Severity = IssueSeverity.Critical,
                Category = Category,
                Message  = $"Draw calls too high for {_target}. ({snapshot.DrawCallCount} / {max})"
            });
    }
}