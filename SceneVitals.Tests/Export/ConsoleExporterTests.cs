using SceneVitals.Core.Export;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring;
using Xunit;

namespace SceneVitals.Tests.Export;

public class ConsoleExporterTests
{
    [Fact]
    public void Print_DoesNotThrow()
    {
        var score = new SceneScore { Score = 80, HasCritical = false, Issues = new(), CategoryScores = Array.Empty<CategoryScore>() };
        Assert.Null(Record.Exception(() => SceneScoreConsolePrinter.Print(score)));
    }
}