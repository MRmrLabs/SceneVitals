using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring;

public class DefaultScoreCalculator : IScoreCalculator
{
    private const int MaxScore     = 100;
    private const int PassingScore = 60;

    public int CalculateScore(IEnumerable<SceneIssue> issues, IEnumerable<ISceneRule> rules, out bool hasCritical)
    {
        var weightByCategory = rules
            .GroupBy(r => r.Category)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Weight));

        int score = MaxScore;
        foreach (var issue in issues)
        {
            int w = weightByCategory.TryGetValue(issue.Category, out int v) ? v : 1;
            score -= PenaltyCalculator.Calculate(issue.Severity, w);
        }

        hasCritical = issues.Any(i => i.Severity == IssueSeverity.Critical);
        score = Math.Clamp(score, 0, MaxScore);
        if (hasCritical) score = Math.Min(score, PassingScore - 1);
        return score;
    }
}