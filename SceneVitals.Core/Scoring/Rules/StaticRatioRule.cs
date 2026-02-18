using SceneVitals.Core.Models;
using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring.Rules;

public class StaticRatioRule : ISceneRule
{
    public ScoreCategory Category => ScoreCategory.Static;
    public int Weight { get; private set; } = 1;
    public void SetWeight(int weight) => Weight = weight;

    public void Evaluate(SceneSnapshot snapshot, IList<SceneIssue> issues)
    {
        if (snapshot.Objects == null || snapshot.Objects.Count == 0) return;

        float ratio = (float)snapshot.Objects.Count(o => o.IsStatic) / snapshot.Objects.Count;

        if (ratio < SceneLimits.MinStaticRatio)
            issues.Add(new SceneIssue
            {
                Severity = IssueSeverity.Info,
                Category = Category,
                Message  = $"Only {ratio:P0} of objects are static. Mark static objects to improve batching."
            });
    }
}