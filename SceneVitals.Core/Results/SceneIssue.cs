using SceneVitals.Core.Scoring;

namespace SceneVitals.Core.Results;

public enum IssueSeverity { Info, Warning, Critical }

public class SceneIssue
{
    public string Message { get; init; } = "";
    public IssueSeverity Severity { get; init; }
    public ScoreCategory Category { get; init; }
    public override string ToString() => $"[{Severity}] {Message}";
}