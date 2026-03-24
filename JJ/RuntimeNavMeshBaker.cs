using NavMeshPlus.Components;
using UnityEngine;
using UnityEngine.AI;

public class RuntimeNavMeshBaker : MonoBehaviour
{
    NavMeshSurface surface;

    void Awake()
    {
        surface = GetComponent<NavMeshSurface>();
    }

    public void Bake()
    {
        Physics2D.SyncTransforms();
        surface.BuildNavMeshAsync();
        Debug.Log("Baking navmesh...");
    }
}