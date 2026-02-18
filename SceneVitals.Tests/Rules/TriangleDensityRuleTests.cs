using SceneVitals.Core.Models;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring.Rules;
using Xunit;

namespace SceneVitals.Tests.Rules;

public class TriangleDensityRuleTests
{
    [Fact]
    public void AboveThreshold_GeneratesWarning()
    {
        var snapshot = new SceneSnapshot { Objects = [ new() { Name="HighPoly", TriangleCount=60_000 }, new() { Name="LowPoly", TriangleCount=10_000 } ] };
        var issues   = new List<SceneIssue>();
        new TriangleDensityRule().Evaluate(snapshot, issues);
        Assert.Single(issues);
        Assert.Contains("HighPoly", issues[0].Message);
    }

    [Fact]
    public void AtOrBelowThreshold_NoIssue()
    {
        var snapshot = new SceneSnapshot { Objects = [ new() { Name="A", TriangleCount=50_000 } ] };
        var issues   = new List<SceneIssue>();
        new TriangleDensityRule().Evaluate(snapshot, issues);
        Assert.Empty(issues);
    }
}