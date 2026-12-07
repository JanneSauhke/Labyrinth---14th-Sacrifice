using UnityEngine;
using UnityEngine.AI;

public class FloorMeshScaler : MonoBehaviour
{
    [SerializeField] private float floorMeshX; //Size of mesh X axis
    [SerializeField] private float floorMeshY; //Size of mesh Y axis

    private GameObject mazeGenerator;
    void Start()
    {
        mazeGenerator = GameObject.Find("LevelGenerator");
        if (mazeGenerator != null )
        {
            floorMeshX = mazeGenerator.GetComponent<MazeGenerator>().MRoomX;
            floorMeshY = mazeGenerator.GetComponent<MazeGenerator>().MRoomY;
        }
        // Scales floormesh size and position according to maze size
        gameObject.transform.localScale = new Vector3(floorMeshX * 2.521f, floorMeshY * 2.522f, 1);
        gameObject.transform.localPosition = new Vector3(floorMeshX - 0.2992f, floorMeshY -2.91f, 1);
    }
}
