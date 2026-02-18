using SceneVitals.Core.Scoring;

namespace SceneVitals.Core.Results;

public class CategoryScore
{
    public ScoreCategory Category { get; init; }
    public int Score { get; init; }
}