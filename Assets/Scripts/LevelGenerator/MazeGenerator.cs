/*
 28.08.2026 Janne Sauhke
 02.09.2026 Added dev button (Spacebar) that somehow fixes everything in Mazegeneration code???
 Perhaps CreateMaze only gets Directions after it's already attempting to build the maze
 03.09.2026 Seems that the code doesn't get Directions in time when building the maze for first time
 Double invoking the CreateMaze has fixed that and works as a patchwork solution for now.
 Made MazeHolder for childing all Maze Room prefabs into a "Maze" parent when generating a new maze. Less clutter in Unity hierarchy
 */

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class MazeGenerator : MonoBehaviour
{
    private GameObject navMesh;
    private GameObject cinemachineCam;

    [SerializeField] GameObject RoomPrefab;
    [SerializeField] GameObject RWallDeletor01;
    [SerializeField] GameObject RWallDeletor02;
    [SerializeField] GameObject RWallDeletor03;
    [SerializeField] GameObject RWallDeletor04;
    [SerializeField] GameObject RWallDeletor05;
    Room[,] Rooms = null; //Grid
    private Transform MazeHolder;
    public int MRoomX = 30; //Size of maze X axis
    public int MRoomY = 30; //Size of maze Y axis
    float MRoomWidth;
    float MRoomHeight;
    Stack<Room> stack = new Stack<Room>(); // Backtrack during generation
    bool Generating = false;

    private void GetRoomSize() //Gets wanted room size
    {
        SpriteRenderer[] SpriteRenderers = RoomPrefab.GetComponentsInChildren<SpriteRenderer>();

        Vector3 MinBounds = Vector3.positiveInfinity;
        Vector3 MaxBounds = Vector3.negativeInfinity;

        foreach(SpriteRenderer Ren in SpriteRenderers)
        {
            MinBounds = Vector3.Min(MinBounds, Ren.bounds.min);
            MaxBounds = Vector3.Max(MaxBounds, Ren.bounds.max);
        }
        MRoomWidth = MaxBounds.x - MinBounds.x;
        MRoomHeight = MaxBounds.y - MinBounds.y;
    }

    private void Start() // Start first gets wanted room size from GetRoomSize an gives that info to CreateMaze;
    {
        Time.timeScale = 1;
        navMesh = GameObject.Find("NavMesh");
        cinemachineCam = GameObject.Find("CinemachineCamera");

        GetRoomSize();

        Rooms = new Room[MRoomX, MRoomY];
        MazeHolder = new GameObject("Maze").transform;
        for(int i = 0; i < MRoomX; ++i)
        {
            for(int j = 0; j < MRoomY; ++j)
            {
                GameObject Room = Instantiate(RoomPrefab, new Vector3(i * MRoomWidth -4f, j * MRoomHeight - 3f, 0.0f), Quaternion.identity);
                Room.name = "Room_" + i.ToString() + "_" + j.ToString();
                Rooms[i, j] = Room.GetComponent<Room>();
                Rooms[i, j].Index = new Vector2Int(i, j);
                Room.transform.SetParent(MazeHolder); //Creates "MazeHolder" into the scene hierarchy and childs all Room instantiates into it. Less clutter in the Unity hieararchy
            }
        }
        Debug.Log("End of start function");
        //Invoke("CreateMaze", 0.01f); // I'll leave this here just incase it stops functioning again without double invokement
        Invoke("CreateMaze", 0.02f);
    }
    private void RemoveRoomWall(int x, int y, Room.Directions Dir) 
    {
        if (Dir != Room.Directions.NONE)
        {
            Rooms[x, y].SetDirFlag(Dir, false);
        }
        Room.Directions opp = Room.Directions.NONE;
        switch (Dir)
        {
            case Room.Directions.TOP:
                if (y < MRoomY - 1)
                {
                    opp = Room.Directions.BOTTOM;
                    ++y;
                }
                break;
            case Room.Directions.BOTTOM:
                if (y > 0)
                {
                    opp = Room.Directions.TOP;
                    --y;
                }
                break;
            case Room.Directions.LEFT:
                if (x > 0)
                {
                    opp = Room.Directions.RIGHT;
                    --x;
                }
                break;
            case Room.Directions.RIGHT:
                if (x < MRoomX - 1)
                {
                    opp = Room.Directions.LEFT;
                    ++x;
                }
                break;
        }
        if (opp != Room.Directions.NONE)
        {
            Rooms[x, y].SetDirFlag(opp, false);
        }
    }
    public List<Tuple<Room.Directions, Room>> GetNeighboursVisits(int cx, int cy)
    {
        List<Tuple<Room.Directions, Room>> Neighbours = new List<Tuple<Room.Directions, Room>>();
        foreach(Room.Directions Dir in Enum.GetValues(typeof(Room.Directions)))
        {
            int x = cx;
            int y = cy;
            switch (Dir)
            {
                case Room.Directions.TOP:
                    if (y < MRoomY - 1)
                    {
                        ++y;
                        if (!Rooms[x, y].Visited)
                        {
                            Neighbours.Add(new Tuple<Room.Directions, Room>(Room.Directions.TOP, Rooms[x, y]));
                        }
                    }
                    break;
                case Room.Directions.BOTTOM:
                    if (y > 0)
                    {
                        --y;
                        if (!Rooms[x, y].Visited)
                        {
                            Neighbours.Add(new Tuple<Room.Directions, Room>(Room.Directions.BOTTOM, Rooms[x, y]));
                        }
                    }
                    break;
                case Room.Directions.LEFT:
                    if (x > 0)
                    {
                        --x;
                        if (!Rooms[x, y].Visited)
                        {
                            Neighbours.Add(new Tuple<Room.Directions, Room>(Room.Directions.LEFT, Rooms[x, y]));
                        }
                    }
                    break;
                case Room.Directions.RIGHT:
                    if (x < MRoomX - 1)
                    {
                        ++x;
                        if (!Rooms[x, y].Visited)
                        {
                            Neighbours.Add(new Tuple<Room.Directions, Room>(Room.Directions.RIGHT, Rooms[x, y]));
                        }
                    }
                    break;
            }
        }
        return Neighbours;
    }
    private bool GenerateStep()
    {
        if (stack.Count == 0) return true; // If all the rooms have directions visited return true and end coroutine
        Room R = stack.Peek(); // Sets R as the next Room in stack
        var Neighbours = GetNeighboursVisits(R.Index.x, R.Index.y); // Get list of neighboring room walls x y coordinates
        if(Neighbours.Count != 0)
        {
            var Index = 0;
            if(Neighbours.Count > 1) // If more than 1 neighbour left pick random neighbour from the ones left
            {
                Index = Random.Range(0, Neighbours.Count);
            }
            var Item = Neighbours[Index];
            Room Neighbour = Item.Item2;
            Neighbour.Visited = true; // Marks as visited (in Room script)
            RemoveRoomWall(R.Index.x, R.Index.y, Item.Item1);
            stack.Push(Neighbour);
        }
        else
        {
            stack.Pop();
        }
        return false;
    }
    public void CreateMaze()
    {
        if (Generating) return; // Ensures that this can't be called if generation is already in progress
        stack.Push(Rooms[0, 0]);
        StartCoroutine(Coroutine_Generate01()); //Quadrupled coroutines to speed up mazegen on phone. Seems to function just fine. More testing needed.
        StartCoroutine(Coroutine_Generate02());
        StartCoroutine(Coroutine_Generate03());
        StartCoroutine(Coroutine_Generate04());
    }
    public void DeleteRandomWall() // Uses hidden boxes in gamescene to delete random walls after mazegen
    {
        SpriteRenderer[] SpriteRenderers = RoomPrefab.GetComponentsInChildren<SpriteRenderer>();
        int random = Random.Range(0,5);
        switch (random)
        {
            case 0: BoxCollider2D[] wallDel01 = RWallDeletor01.GetComponentsInChildren<BoxCollider2D>(); foreach (BoxCollider2D del in wallDel01) { if (del != null) { del.enabled = true; } }; break;
            case 1: BoxCollider2D[] wallDel02 = RWallDeletor02.GetComponentsInChildren<BoxCollider2D>(); foreach (BoxCollider2D del in wallDel02) { if (del != null) { del.enabled = true; } }; break;
            case 2: BoxCollider2D[] wallDel03 = RWallDeletor03.GetComponentsInChildren<BoxCollider2D>(); foreach (BoxCollider2D del in wallDel03) { if (del != null) { del.enabled = true; } }; break;
            case 3: BoxCollider2D[] wallDel04 = RWallDeletor04.GetComponentsInChildren<BoxCollider2D>(); foreach (BoxCollider2D del in wallDel04) { if (del != null) { del.enabled = true; } }; break;
            case 4: BoxCollider2D[] wallDel05 = RWallDeletor05.GetComponentsInChildren<BoxCollider2D>(); foreach (BoxCollider2D del in wallDel05) { if (del != null) { del.enabled = true; } }; break;
        }
    }
    IEnumerator Coroutine_Generate01()
    {
        Generating = true;
        bool Flag = false;
        while (!Flag)
        {
            Flag = GenerateStep();
            yield return null; // Use either null or new wait
        }
        Generating = false;
    }
    IEnumerator Coroutine_Generate02()
    {
        Generating = true;
        bool Flag = false;
        while(!Flag)
        {
            Flag = GenerateStep();
            yield return null;
        }
        Generating = false;
        StartGame();
        DeleteRandomWall(); // Added later to add extra paths after generation
    }
    IEnumerator Coroutine_Generate03()
    {
        Generating = true;
        bool Flag = false;
        while (!Flag)
        {
            Flag = GenerateStep();
            yield return null;
        }
        Generating = false;
    }
    IEnumerator Coroutine_Generate04()
    {
        Generating = true;
        bool Flag = false;
        while (!Flag)
        {
            Flag = GenerateStep();
            yield return null;
        }
        Generating = false;
    }
    public void StartGame()
    {
        cinemachineCam.GetComponent<CameraZoom>().LevelZoom(); // Zooms camera in and starts game
    }
    public void GenerateNavMesh()
    {
        navMesh.GetComponent<NavTest>().StartGen(); // Generates navmesh for monster
        GetComponent<LevelGenerator>().SpawnMonster(); // Spawns monster
    }
}
