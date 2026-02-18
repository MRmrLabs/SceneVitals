using SceneVitals.Core.Models;

namespace SceneVitals.Playground.FakeScenes;

public static class VRScenes
{
    public static SceneSnapshot SmallRoom() => new()
    {
        GameObjectCount = 180, ActiveRendererCount = 110, DrawCallCount = 210, LightCount = 4,
        Objects = [ new() { Name="Room",  TriangleCount=40_000, IsStatic=true  },
                    new() { Name="Hands", TriangleCount=25_000, IsStatic=false } ]
    };
}