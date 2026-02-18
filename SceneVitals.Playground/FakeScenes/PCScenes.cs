using SceneVitals.Core.Models;

namespace SceneVitals.Playground.FakeScenes;

public static class PCScenes
{
    public static SceneSnapshot IndiePC() => new()
    {
        GameObjectCount = 600, ActiveRendererCount = 320, DrawCallCount = 380, LightCount = 5,
        Objects = [ new() { Name="Terrain",  TriangleCount=150_000, IsStatic=true  },
                    new() { Name="Enemy_01", TriangleCount=45_000,  IsStatic=false } ]
    };
}