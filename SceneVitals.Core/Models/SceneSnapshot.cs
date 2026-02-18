namespace SceneVitals.Core.Models;

public class SceneSnapshot
{
    public int GameObjectCount { get; init; }
    public int ActiveRendererCount { get; init; }
    public int DrawCallCount { get; init; }
    public int LightCount { get; init; }
    public IReadOnlyList<ObjectStats> Objects { get; init; } = [];
}