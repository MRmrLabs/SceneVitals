using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring;
using SceneVitals.Tests.Helpers;
using Xunit;

namespace SceneVitals.Tests.Scoring;

public class ScoreCalculatorTests
{
    [Fact]
    public void CriticalIssue_ForcesScoreBelowPassing()
    {
        var issues = new[] { new SceneIssue { Severity = IssueSeverity.Critical, Category = ScoreCategory.Rendering } };
        int score  = new DefaultScoreCalculator().CalculateScore(issues, new ISceneRule[] { new FakeRule(ScoreCategory.Rendering, 1) }, out bool hasCritical);
        Assert.True(hasCritical);
        Assert.True(score < 60);
    }

    [Fact]
    public void HigherWeight_ProducesLowerScore()
    {
        var issues    = new[] { new SceneIssue { Severity = IssueSeverity.Warning, Category = ScoreCategory.Geometry } };
        int lowScore  = new DefaultScoreCalculator().CalculateScore(issues, new ISceneRule[] { new FakeRule(ScoreCategory.Geometry, 1) }, out _);
        int highScore = new DefaultScoreCalculator().CalculateScore(issues, new ISceneRule[] { new FakeRule(ScoreCategory.Geometry, 3) }, out _);
        Assert.True(highScore < lowScore);
    }

    [Fact]
    public void NoIssues_ScoreIs100()
    {
        int score = new DefaultScoreCalculator().CalculateScore([], [], out _);
        Assert.Equal(100, score);
    }
}