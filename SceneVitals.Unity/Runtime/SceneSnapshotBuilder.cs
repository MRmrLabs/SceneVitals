using UnityEngine;
using System.Collections.Generic;
using SceneVitals.Core.Models;

public static class SceneSnapshotBuilder
{
    public static SceneSnapshot Build()
    {
        var stats = new List<ObjectStats>();
        foreach (var go in Object.FindObjectsOfType<GameObject>())
        {
            if (!go.activeInHierarchy) continue;
            var mesh = go.GetComponent<MeshFilter>();
            stats.Add(new ObjectStats
            {
                Name          = go.name,
                TriangleCount = (mesh?.sharedMesh != null) ? mesh.sharedMesh.triangles.Length / 3 : 0,
                IsStatic      = go.isStatic,
                HasCollider   = go.GetComponent<Collider>() != null
            });
        }

        int drawCalls = 0;
#if UNITY_EDITOR
        drawCalls = UnityEditor.UnityStats.drawCalls;
#else
        Debug.LogWarning("[SceneVitals] DrawCallCount unavailable at runtime. Defaulting to 0.");
#endif

        return new SceneSnapshot
        {
            Objects             = stats,
            LightCount          = Object.FindObjectsOfType<Light>().Length,
            GameObjectCount     = stats.Count,
            ActiveRendererCount = Object.FindObjectsOfType<Renderer>().Length,
            DrawCallCount       = drawCalls
        };
    }
}