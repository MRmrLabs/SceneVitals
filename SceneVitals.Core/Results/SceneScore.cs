using SceneVitals.Core.Scoring;

namespace SceneVitals.Core.Results;

public class SceneScore
{
    public int Score { get; init; }
    public bool HasCritical { get; init; }
    public List<SceneIssue> Issues { get; set; } = new();
    public IReadOnlyList<CategoryScore> CategoryScores { get; init; } = [];
}