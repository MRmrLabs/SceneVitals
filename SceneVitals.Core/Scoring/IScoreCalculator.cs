using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring;

public interface IScoreCalculator
{
    int CalculateScore(IEnumerable<SceneIssue> issues, IEnumerable<ISceneRule> rules, out bool hasCritical);
}