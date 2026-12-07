/*
28.08.2026 Janne Sauhke 
Attach this to room prefabs
02.09 2026 Janne Sauhke
Attempts at figuring out why MazeGenerator can't read directions from prefabs
SetActive seems to be the one causing issues. SetDirFlags seems to run just fine but the moment it gets to SetActive it suddenly can't find the Directions
For whatever reason it seems to work if CreateMaze is called from a button press instead of start function
 */

using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public enum Directions
    {
        TOP,
        BOTTOM,
        LEFT,
        RIGHT,
        NONE,
    }
    [SerializeField] GameObject WallTop;
    [SerializeField] GameObject WallBottom;
    [SerializeField] GameObject WallLeft;
    [SerializeField] GameObject WallRight;
    Dictionary<Directions, GameObject> Walls = new Dictionary<Directions, GameObject>();
    Dictionary<Directions, bool> Directionflags = new Dictionary<Directions, bool>();
    public Vector2Int Index
    {
        get;
        set;
    }
    public bool Visited { get; set; } = false;
    private void Start()
    {
        Walls[Directions.TOP] = WallTop;
        Walls[Directions.BOTTOM] = WallBottom;
        Walls[Directions.LEFT] = WallLeft;
        Walls[Directions.RIGHT] = WallRight;
    }
    private void SetActive(Directions Dir, bool Flag)
    {
        Walls[Dir].SetActive(Flag); //This seems to be the one causing issues. Doesn't get Directions in time
    }
    public void SetDirFlag(Directions Dir, bool Flag)
    {
        Directionflags[Dir] = Flag;
        SetActive(Dir, Flag);
    }
}
