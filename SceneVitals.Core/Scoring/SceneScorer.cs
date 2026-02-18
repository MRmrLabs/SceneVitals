using SceneVitals.Core.Models;
using SceneVitals.Core.Results;
using SceneVitals.Core.Presets;

namespace SceneVitals.Core.Scoring;

public class SceneScorer
{
    private readonly IReadOnlyList<ISceneRule> _rules;
    private readonly IScoreCalculator _calculator;

    public SceneScorer(SceneVitalsPreset preset)
    {
        _rules      = preset.Rules;
        _calculator = preset.Calculator;
    }

    public SceneScore Score(SceneSnapshot snapshot)
    {
        var issues = new List<SceneIssue>();
        foreach (var rule in _rules) rule.Evaluate(snapshot, issues);

        int score = _calculator.CalculateScore(issues, _rules, out bool hasCritical);

        return new SceneScore
        {
            Score          = score,
            HasCritical    = hasCritical,
            Issues         = issues,
            CategoryScores = BuildCategoryScores(issues)
        };
    }

    private IReadOnlyList<CategoryScore> BuildCategoryScores(IList<SceneIssue> issues)
    {
        const int Max = 100;
        var weightByCategory = _rules
            .GroupBy(r => r.Category)
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Weight));

        return Enum.GetValues<ScoreCategory>()
            .Select(cat =>
            {
                int s = Max;
                int w = weightByCategory.TryGetValue(cat, out int v) ? v : 1;
                foreach (var issue in issues.Where(i => i.Category == cat))
                    s -= PenaltyCalculator.Calculate(issue.Severity, w);
                return new CategoryScore { Category = cat, Score = Math.Clamp(s, 0, Max) };
            })
            .ToList();
    }
}