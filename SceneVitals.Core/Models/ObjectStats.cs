namespace SceneVitals.Core.Models;

public class ObjectStats
{
    public string Name { get; init; } = "";
    public int TriangleCount { get; init; }
    public bool HasCollider { get; init; }
    public bool IsStatic { get; init; }
}