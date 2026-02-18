using SceneVitals.Core.Models;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring.Rules;
using Xunit;

namespace SceneVitals.Tests.Rules;

public class LightCountRuleTests
{
    [Theory]
    [InlineData(TargetProfile.Mobile, 3,  true)]
    [InlineData(TargetProfile.Mobile, 2,  false)]
    [InlineData(TargetProfile.PC,     9,  true)]
    [InlineData(TargetProfile.PC,     5,  false)]
    [InlineData(TargetProfile.VR,     5,  true)]
    [InlineData(TargetProfile.VR,     4,  false)]
    public void ExceedMaxLights_GeneratesWarning(TargetProfile target, int count, bool expectIssue)
    {
        var issues = new List<SceneIssue>();
        new LightCountRule(target).Evaluate(new SceneSnapshot { LightCount = count }, issues);
        if (expectIssue) Assert.Contains(issues, i => i.Severity == IssueSeverity.Warning);
        else Assert.Empty(issues);
    }
}