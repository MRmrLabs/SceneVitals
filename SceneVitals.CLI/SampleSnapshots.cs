using SceneVitals.Core.Models;

public static class SampleSnapshots
{
    public static SceneSnapshot Mobile() => new()
    {
        GameObjectCount     = 200,
        ActiveRendererCount = 90,
        DrawCallCount       = 160,
        LightCount          = 3,
        Objects             =
        [
            new() { Name = "Ground",   TriangleCount = 8_000,  IsStatic = true  },
            new() { Name = "Player",   TriangleCount = 18_000, IsStatic = false },
            new() { Name = "Boss",     TriangleCount = 65_000, IsStatic = false },
            new() { Name = "Building", TriangleCount = 42_000, IsStatic = true  }
        ]
    };
}