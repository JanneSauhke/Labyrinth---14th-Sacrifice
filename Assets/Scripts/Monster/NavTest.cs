using System.Collections;
using NavMeshPlus.Components;
using UnityEngine;

public class NavTest : MonoBehaviour
{
    private NavMeshSurface mazeSurface;

    public void StartGen()
    {
        mazeSurface = gameObject.GetComponent<NavMeshSurface>();
        mazeSurface.BuildNavMesh();
    }
}