using SceneVitals.Core.Models;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring.Rules;
using Xunit;

namespace SceneVitals.Tests.Rules;

public class DrawCallRuleTests
{
    [Fact]
    public void AboveLimit_GeneratesCritical()
    {
        var issues = new List<SceneIssue>();
        new DrawCallRule(TargetProfile.Mobile).Evaluate(new SceneSnapshot { DrawCallCount = 500 }, issues);
        Assert.Contains(issues, i => i.Severity == IssueSeverity.Critical);
    }

    [Fact]
    public void AtLimit_NoIssue()
    {
        var issues = new List<SceneIssue>();
        new DrawCallRule(TargetProfile.Mobile).Evaluate(new SceneSnapshot { DrawCallCount = 150 }, issues);
        Assert.Empty(issues);
    }
}