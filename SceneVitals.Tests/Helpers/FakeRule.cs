using SceneVitals.Core.Models;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring;

namespace SceneVitals.Tests.Helpers;

public class FakeRule : ISceneRule
{
    public ScoreCategory Category { get; }
    public int Weight { get; private set; }
    public FakeRule(ScoreCategory category, int weight) { Category = category; Weight = weight; }
    public void SetWeight(int weight) => Weight = weight;
    public void Evaluate(SceneSnapshot snapshot, IList<SceneIssue> issues) { }
}