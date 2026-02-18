using SceneVitals.Core.Models;

namespace SceneVitals.Core.Scoring;

public static class SceneLimits
{
    public static int MaxDrawCalls(TargetProfile t) => t switch
    {
        TargetProfile.Mobile => 150,
        TargetProfile.PC     => 400,
        TargetProfile.VR     => 200,
        _                    => 300
    };

    public static int MaxLights(TargetProfile t) => t switch
    {
        TargetProfile.Mobile => 2,
        TargetProfile.VR     => 4,
        _                    => 8
    };

    public const int MaxTrianglesPerObject = 50_000;
    public const float MinStaticRatio      = 0.5f;
}