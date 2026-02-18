using SceneVitals.Core.Models;
using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring.Rules;

public class TriangleDensityRule : ISceneRule
{
    public ScoreCategory Category => ScoreCategory.Geometry;
    public int Weight { get; private set; } = 2;
    public void SetWeight(int weight) => Weight = weight;

    public void Evaluate(SceneSnapshot snapshot, IList<SceneIssue> issues)
    {
        foreach (var obj in snapshot.Objects)
            if (obj.TriangleCount > SceneLimits.MaxTrianglesPerObject)
                issues.Add(new SceneIssue
                {
                    Severity = IssueSeverity.Warning,
                    Category = Category,
                    Message  = $"Object '{obj.Name}' has high triangle count ({obj.TriangleCount:N0}). Consider LODs or mesh simplification."
                });
    }
}