using SceneVitals.Core.Models;

namespace SceneVitals.Playground.FakeScenes;

public static class MobileScenes
{
    public static SceneSnapshot CasualGame() => new()
    {
        GameObjectCount = 120, ActiveRendererCount = 60, DrawCallCount = 90, LightCount = 1,
        Objects = [ new() { Name="Ground", TriangleCount=8_000,  IsStatic=true  },
                    new() { Name="Player", TriangleCount=18_000, IsStatic=false } ]
    };

    public static SceneSnapshot BossFight() => new()
    {
        GameObjectCount = 380, ActiveRendererCount = 220, DrawCallCount = 140, LightCount = 2,
        Objects = [ new() { Name="Boss",     TriangleCount=120_000, IsStatic=false },
                    new() { Name="Arena",    TriangleCount=90_000,  IsStatic=true  },
                    new() { Name="VFX_Fire", TriangleCount=30_000,  IsStatic=false } ]
    };
}