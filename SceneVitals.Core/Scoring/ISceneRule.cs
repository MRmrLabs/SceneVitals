using SceneVitals.Core.Models;
using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring;

public interface ISceneRule
{
    ScoreCategory Category { get; }
    int Weight { get; }
    void SetWeight(int weight);
    void Evaluate(SceneSnapshot snapshot, IList<SceneIssue> issues);
}