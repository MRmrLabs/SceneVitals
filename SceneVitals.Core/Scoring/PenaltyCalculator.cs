using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring;

public static class PenaltyCalculator
{
    public static int Calculate(IssueSeverity severity, int weight)
    {
        int base_ = severity switch
        {
            IssueSeverity.Critical => SeverityWeights.Critical,
            IssueSeverity.Warning  => SeverityWeights.Warning,
            IssueSeverity.Info     => SeverityWeights.Info,
            _                      => 0
        };
        return base_ * Math.Max(weight, 1);
    }
}