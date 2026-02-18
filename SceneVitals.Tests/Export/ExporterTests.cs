using SceneVitals.Core.Export;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring;
using Xunit;

namespace SceneVitals.Tests.Export;

public class ExporterTests
{
    [Fact]
    public void JsonExporter_ContainsExpectedFields()
    {
        var score = new SceneScore { Score = 95, HasCritical = false, Issues = new(), CategoryScores = Array.Empty<CategoryScore>() };
        var json  = SceneScoreJsonExporter.ToJson(score);
        Assert.Contains("\"score\": 95",         json);
        Assert.Contains("\"hasCritical\": false", json);
    }
}