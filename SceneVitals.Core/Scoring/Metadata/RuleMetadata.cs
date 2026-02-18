using SceneVitals.Core.Results;

namespace SceneVitals.Core.Scoring.Metadata;

public record RuleMetadata(string Id, string DisplayName, string Description, ScoreCategory Category, bool RequiresTarget);