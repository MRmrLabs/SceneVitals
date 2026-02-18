using SceneVitals.Core.Models;
using SceneVitals.Core.Scoring;
using SceneVitals.Playground.FakeScenes;
using SceneVitals.Playground.Presets;
using Xunit;

namespace SceneVitals.Tests.Scorer;

public class PresetIntegrationTests
{
    [Fact]
    public void MobileBossFight_HasGeometryAndStaticIssues()
    {
        var result = new SceneScorer(MobilePresets.BossFight(TargetProfile.Mobile)).Score(MobileScenes.BossFight());
        Assert.Contains(result.Issues, i => i.Category == ScoreCategory.Geometry);
        Assert.Contains(result.Issues, i => i.Category == ScoreCategory.Static);
    }

    [Fact]
    public void PCIndieScene_ScoreInValidRange()
    {
        var result = new SceneScorer(DesktopPresets.Default(TargetProfile.PC)).Score(PCScenes.IndiePC());
        Assert.InRange(result.Score, 0, 100);
    }
}