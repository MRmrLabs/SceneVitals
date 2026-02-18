using SceneVitals.Core.Models;
using SceneVitals.Core.Scoring;
using SceneVitals.Playground.Presets;
using Xunit;

namespace SceneVitals.Tests.Scorer;

public class SceneScorerTests
{
    [Fact]
    public void CriticalScene_ScoreBelowPassing()
    {
        var result = new SceneScorer(MobilePresets.BossFight(TargetProfile.Mobile))
            .Score(new SceneSnapshot { DrawCallCount = 500 });
        Assert.True(result.HasCritical);
        Assert.True(result.Score < 60);
    }

    [Fact]
    public void CleanScene_ScoreIs100()
    {
        var snapshot = new SceneSnapshot
        {
            DrawCallCount = 50, LightCount = 1,
            Objects = [ new() { TriangleCount=1_000, IsStatic=true }, new() { TriangleCount=1_000, IsStatic=true } ]
        };
        var result = new SceneScorer(MobilePresets.BossFight(TargetProfile.Mobile)).Score(snapshot);
        Assert.Equal(100, result.Score);
    }
}