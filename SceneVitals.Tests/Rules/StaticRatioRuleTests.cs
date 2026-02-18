using SceneVitals.Core.Models;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring.Rules;
using Xunit;

namespace SceneVitals.Tests.Rules;

public class StaticRatioRuleTests
{
    [Fact]
    public void BelowFiftyPercent_GeneratesInfo()
    {
        var snapshot = new SceneSnapshot { Objects = [ new() { IsStatic=false }, new() { IsStatic=false }, new() { IsStatic=true } ] };
        var issues   = new List<SceneIssue>();
        new StaticRatioRule().Evaluate(snapshot, issues);
        Assert.Single(issues);
        Assert.Equal(IssueSeverity.Info, issues[0].Severity);
    }

    [Fact]
    public void ExactlyFiftyPercent_NoIssue()
    {
        var snapshot = new SceneSnapshot { Objects = [ new() { IsStatic=true }, new() { IsStatic=false } ] };
        var issues   = new List<SceneIssue>();
        new StaticRatioRule().Evaluate(snapshot, issues);
        Assert.Empty(issues);
    }

    [Fact]
    public void EmptyScene_NoIssue()
    {
        var issues = new List<SceneIssue>();
        new StaticRatioRule().Evaluate(new SceneSnapshot { Objects = [] }, issues);
        Assert.Empty(issues);
    }
}