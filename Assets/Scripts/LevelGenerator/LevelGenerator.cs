/* 27.08.2026 Janne Sauhke
Script to generate a level. Use GenerateLevelObject script to generate the level.
Currently generates a big box surrounded by walls and populates it with 1 exit object, any item objects given and torch spawns. 
28.08.2026 Player spawn added. Attempts at making item and torch spawns rarer when the player gets further in levels.
02.09.2026 Small adjustments
08-09.09.2026 Fixing Item spawns to make sure nothing spawns inside walls
*/
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class LevelGenerator : MazeGenerator
{
    public Tilemap itemTilemap01; //Used in item generation
    public Tilemap itemTilemap02;
    public Tilemap itemTilemap03;
    public Tilemap itemTilemap04;
    public Tilemap torchTilemap01; //Used in torch generation
    public Tilemap torchTilemap02;
    public Tilemap torchTilemap03;
    public Tilemap torchTilemap04;
    public Tilemap exitTileMap01;
    public Tilemap exitTileMap02;
    public Tilemap exitTileMap03;
    public Tilemap exitTileMap04;
    public Tilemap playerSpawnTileMap01;
    public List<GameObject> tileMapsGameObject;
    public GameObject GameCamera;  // Main camera. Used to follow player after they have been spawned.
    private GameObject gameBrightness; // Brightness settings. Used to fetch all light sources from scene.
    public GameObject[] GameTiles;  // Array of base tile prefabs
    public GameObject[] WallTiles;  // Array of outer wall tile prefabs
    public GameObject[] PickupTiles;// Array of pick-up prefabs
    public GameObject[] trapTiles; // Array of Traptiles (fake exit, fake key etc..)
    public GameObject[] exitTiles; // Array for exit spawns
    public GameObject[] monsterTiles; // Array of monster tiles
    public GameObject[] pSpawmTiles; // Array for player spawns
    public GameObject key; //Key prefab
    public GameObject[] TorchTiles; // Array of torch tiles
    public GameObject PlayerSpawn;  // Player object. Will be used to place the player when level is generated.
    public GameObject Exit; //Exit object
    public GameObject Corner; //Corner of maze. Used for monster AI patrol paths.
    public GameObject Monster; //Maze Monster
    public LayerMask occupiedTile; //Used to check it tile is already occupied
    public int Columns = 30;         // Number of columns
    public int Rows = 30;            // Number of rows
    public int pickCorner;
    int itemsMax; // Used to set maximun amount of items that can spawn
    private Transform BoardHolder;  // Child all Level Tiles to help keep hierarchy clean
    private Transform ItemHolder01; // Child all "item" objects to help keep hierachy clean
    private Transform TorchHolder01;
    private List<Vector3> GridPositionsItems = new List<Vector3>(); // List all valid locations for tiles
    public List<Vector3> validItemSpawns01 = new List<Vector3>(); //List all valid item spawns
    public List<Vector3> validItemSpawns02 = new List<Vector3>();
    public List<Vector3> validItemSpawns03 = new List<Vector3>();
    public List<Vector3> validItemSpawns04 = new List<Vector3>();
    private List<Vector3> validTorchSpawns01 = new List<Vector3>();
    private List<Vector3> validTorchSpawns02 = new List<Vector3>();
    private List<Vector3> validTorchSpawns03 = new List<Vector3>();
    private List<Vector3> validTorchSpawns04 = new List<Vector3>();
    private List<Vector3> validExitSpawns01 = new List<Vector3>();
    private List<Vector3> validPlayerpawns01 = new List<Vector3>();

    void InitialiseList()
    {
        for(int i = 0; i < tileMapsGameObject.Count; i++)
        {
            tileMapsGameObject[i].SetActive(true);
        }
        GridPositionsItems.Clear(); // Clears GridPositions from previous generation

        // Create 2D array of valid tile locations
        for (int x = 2; x < Columns - 1; x++, x++, x++)
        {
            for (int y = 2; y < Rows - 1; y++, y++, y++)
            {
                GridPositionsItems.Add(new Vector3(x, y, 0f));
            }
        }
    }

    void BoardSetup() // Sets up the maze board
    {
        BoardHolder = new GameObject("Board").transform;

        for (int x = -2; x < Columns + 1; x++,x++,x++)
        {
            for (int y = -2; y < Rows + 1; y++, y++, y++)
            {
                // Chooses random floor tile to instantiate
                GameObject o = GameTiles[Random.Range(0, GameTiles.Length)];
                // Instantiate chosen tile at current grid position
                GameObject instance = Instantiate(o, new Vector3(x, y, 0f), Quaternion.identity) as GameObject;
                // Set parent for new instance object to BoardHolder
                instance.transform.SetParent(BoardHolder);
            }
        }
    }
    void LayoutObjectAtRandom01(GameObject[] tileArray, Tilemap itemTileMap,List<Vector3> validItemspots, int min, int max, int keyQ, string holdername)
    {
        Debug.Log("Placing Items01");
        ItemHolder01 = new GameObject(holdername).transform;
        // Random amount to instantiate depending on given range
        int objectCount = Random.Range(min, max + 1);
        // Places objects at random locations until it hits object count limit
        for (int i = 0; i < objectCount; i++)
        {
            int randomIndex = Random.Range(0, validItemspots.Count);
            Vector3 itemSpawnPos01 = validItemspots[randomIndex];
            // Picks random tile
            GameObject tileChoice = tileArray[Random.Range(0, tileArray.Length)];
            ItemHolder01.name = holdername + i.ToString() + "_" + i.ToString();
            // Instantiate the chosen tile and location
            GameObject items01 = Instantiate(tileChoice, itemSpawnPos01, Quaternion.identity);
            items01.transform.SetParent(ItemHolder01);
            validItemspots.RemoveAt(randomIndex);
            
        }
        if(keyQ == 1)
        {
            int randomKeyPos = Random.Range(0, validItemspots.Count);
            Vector3 keySpawn = validItemspots[randomKeyPos];
            GameObject key01 = Instantiate(key, keySpawn, Quaternion.identity);
            key01.transform.SetParent(ItemHolder01);
            validItemspots.RemoveAt(randomKeyPos);
        }
        for (int i = 0; i < tileMapsGameObject.Count; i++)
        {
            tileMapsGameObject[i].SetActive(false);
        }
    }
    void LayoutTorchAtRandom01(GameObject[] tileArray,Tilemap torchTileMap, List<Vector3> validTorchSpots, int min, int max)
    {
        Debug.Log("Placing Torch01");
        TorchHolder01 = new GameObject("Torch01").transform;
        // Random amount to instantiate depending on given range
        int objectCount = Random.Range(min, max + 1);

        // Places objects at random locations until it hits object count limit
        for (int i = 0; i < objectCount; i++)
        {
            int randomIndex = Random.Range(0, validTorchSpots.Count);
            Vector3 torchSpawnPos01 = validTorchSpots[randomIndex];
            // Picks random tile
            GameObject tileChoice = tileArray[Random.Range(0, tileArray.Length)];
            // Instantiate the chosen tile and location
            GameObject torch01 = Instantiate(tileChoice, torchSpawnPos01, Quaternion.identity);
            torch01.transform.SetParent(TorchHolder01);
            validTorchSpots.RemoveAt(randomIndex);
        }
        for (int i = 0; i < tileMapsGameObject.Count; i++)
        {
            tileMapsGameObject[i].SetActive(false);
        }
    }
    void FindValidItemSpawns01(Tilemap iteMTilemap, List<Vector3> validItemSpawns)
    {
        validItemSpawns.Clear();
        for (int x = iteMTilemap.cellBounds.xMin; x < iteMTilemap.cellBounds.xMax; x++)
        {
            for (int y = iteMTilemap.cellBounds.yMin; y < iteMTilemap.cellBounds.yMax; y++)
            {
                Vector3Int cellPosition = new Vector3Int(x, y, 0);

                if (iteMTilemap.HasTile(cellPosition))
                {
                    Vector3 worldPosition = iteMTilemap.GetCellCenterWorld(cellPosition);

                    // Check if the position is occupied by any object on the specified layer
                    Collider2D hit = Physics2D.OverlapCircle(worldPosition, 0.1f, occupiedTile);

                    if (hit == null)
                    {
                        validItemSpawns.Add(worldPosition);
                    }
                }
            }
        }
    }
    void FindValidTorchSpawns01(Tilemap torchTilemap,List<Vector3> validTorchSpawns)
    {
        //validItemSpawns01 = GameObject.Find("TorchTileMap01");
        validTorchSpawns.Clear();
        for (int x = torchTilemap.cellBounds.xMin; x < torchTilemap.cellBounds.xMax; x++)
        {
            for (int y = torchTilemap.cellBounds.yMin; y < torchTilemap.cellBounds.yMax; y++)
            {
                Vector3Int cellPosition = new Vector3Int(x, y, 0);

                if (torchTilemap.HasTile(cellPosition))
                {
                    Vector3 worldPosition = torchTilemap.GetCellCenterWorld(cellPosition);

                    // Check if the position is occupied by any object on the specified layer
                    Collider2D hit = Physics2D.OverlapCircle(worldPosition, 0.1f, occupiedTile);

                    if (hit == null)
                    {
                        validTorchSpawns.Add(worldPosition);
                    }
                }
            }
        }
    }
    public void SpawnPlayer()
    {
        InitialiseList();
        if(itemsMax >= 13)
        {
            itemsMax = 13;
        }
        int chosenItemMap = 0;
        SpriteRenderer[] floorTiles = BoardHolder.GetComponentsInChildren<SpriteRenderer>(); // Small optimization for level gen. FloorTile renderers are disabled during mazegen and toggled on when the game starts
        foreach (SpriteRenderer renderer in floorTiles)
        {
            renderer.enabled  = !renderer.enabled;
        }
        int playerrngspawn = Random.Range(0, 3); //Pick 1 of 4 spawnpoints for player
        switch (playerrngspawn)
        {
            case 0: FindValidItemSpawns01(playerSpawnTileMap01, validPlayerpawns01); LayoutObjectAtRandom01(pSpawmTiles, playerSpawnTileMap01, validPlayerpawns01, 1, 1, 0, "Player"); break;
            case 1: FindValidItemSpawns01(playerSpawnTileMap01, validPlayerpawns01); LayoutObjectAtRandom01(pSpawmTiles, playerSpawnTileMap01, validPlayerpawns01, 1, 1, 0, "Player"); break;
            case 2: FindValidItemSpawns01(playerSpawnTileMap01, validPlayerpawns01); LayoutObjectAtRandom01(pSpawmTiles, playerSpawnTileMap01, validPlayerpawns01, 1, 1, 0, "Player"); break;
            case 3: FindValidItemSpawns01(playerSpawnTileMap01, validPlayerpawns01); LayoutObjectAtRandom01(pSpawmTiles, playerSpawnTileMap01, validPlayerpawns01, 1, 1, 0, "Player"); break;
        }
        GameCamera = GameObject.Find("CinemachineCamera");
        GameCamera.GetComponent<CameraTarget>().FollowPlayer(); //for camera follow
        gameBrightness = GameObject.Find("GameBrightness");
        gameBrightness.GetComponent<GameBrightness>().SetBrightness(); // fetches lights from scene and sets correct brightness levels
        pickCorner = Random.Range(0, 3); //Picks random corner to place the exit in
        switch (pickCorner)
        {
            case 0: FindValidItemSpawns01(exitTileMap01, validExitSpawns01); LayoutObjectAtRandom01(exitTiles, exitTileMap01, validExitSpawns01, 1, 1, 0, "Exit"); FindValidTorchSpawns01(torchTilemap01, validTorchSpawns01); LayoutTorchAtRandom01(TorchTiles, torchTilemap01, validTorchSpawns01, 4, 8); chosenItemMap = 0; break;
            case 1: FindValidItemSpawns01(exitTileMap02, validExitSpawns01); LayoutObjectAtRandom01(exitTiles, exitTileMap02, validExitSpawns01, 1, 1, 0, "Exit"); FindValidTorchSpawns01(torchTilemap02, validTorchSpawns02); LayoutTorchAtRandom01(TorchTiles, torchTilemap02, validTorchSpawns02, 4, 8); chosenItemMap = 1; break;
            case 2: FindValidItemSpawns01(exitTileMap03, validExitSpawns01); LayoutObjectAtRandom01(exitTiles, exitTileMap03, validExitSpawns01, 1, 1, 0, "Exit"); FindValidTorchSpawns01(torchTilemap03, validTorchSpawns03); LayoutTorchAtRandom01(TorchTiles, torchTilemap03, validTorchSpawns03, 4, 8); chosenItemMap = 2; break;
            case 3: FindValidItemSpawns01(exitTileMap04, validExitSpawns01); LayoutObjectAtRandom01(exitTiles, exitTileMap04, validExitSpawns01, 1, 1, 0, "Exit"); FindValidTorchSpawns01(torchTilemap04, validTorchSpawns04); LayoutTorchAtRandom01(TorchTiles, torchTilemap04, validTorchSpawns04, 4, 8); chosenItemMap = 3; break;
        }
        switch (chosenItemMap)
        {
            case 0: FindValidItemSpawns01(itemTilemap01, validItemSpawns01); LayoutObjectAtRandom01(PickupTiles, itemTilemap01, validItemSpawns01, 14 - itemsMax, 21 - itemsMax, 1, "itemholder"); break;
            case 1: FindValidItemSpawns01(itemTilemap02, validItemSpawns02); LayoutObjectAtRandom01(PickupTiles, itemTilemap02, validItemSpawns02, 14 - itemsMax, 21 - itemsMax, 1, "itemholder"); break;
            case 2: FindValidItemSpawns01(itemTilemap03, validItemSpawns03); LayoutObjectAtRandom01(PickupTiles, itemTilemap03, validItemSpawns03, 14 - itemsMax, 21 - itemsMax, 1, "itemholder"); break;
            case 3: FindValidItemSpawns01(itemTilemap04, validItemSpawns04); LayoutObjectAtRandom01(PickupTiles, itemTilemap04, validItemSpawns04, 14 - itemsMax, 21 - itemsMax, 1, "itemholder"); break;
        }

        switch (chosenItemMap)
        {
            case 0: LayoutObjectAtRandom01(trapTiles, itemTilemap01, validItemSpawns01, 4 + itemsMax, 6 + itemsMax, 0, "trapholder"); break;
            case 1: LayoutObjectAtRandom01(trapTiles, itemTilemap02, validItemSpawns02, 4 + itemsMax, 6 + itemsMax, 0, "trapholder"); break;
            case 2: LayoutObjectAtRandom01(trapTiles, itemTilemap03, validItemSpawns03, 4 + itemsMax, 6 + itemsMax, 0, "trapholder"); break;
            case 3: LayoutObjectAtRandom01(trapTiles, itemTilemap04, validItemSpawns04, 4 + itemsMax, 6 + itemsMax, 0, "trapholder"); break;
        }
        GetComponent<MazeGenerator>().GenerateNavMesh();
        // Spawns corners of the maze
        Instantiate(Corner, new Vector3(-3.5f, -6.12f, 0f), Quaternion.identity);
        Instantiate(Corner, new Vector3(-3.5f, 32.27f, 0f), Quaternion.identity);
        Instantiate(Corner, new Vector3(34.9f, 32.27f, 0f), Quaternion.identity);
        Instantiate(Corner, new Vector3(34.9f, -6.12f, 0f), Quaternion.identity);

    }
    public void SetupScene(int level)
    {
        BoardSetup();
        itemsMax = level * 2;
    }
    public void SpawnMonster()
    {
        FindValidItemSpawns01(exitTileMap01, validExitSpawns01); LayoutObjectAtRandom01(monsterTiles, exitTileMap01, validExitSpawns01, 1, 1, 0, "Monster");
    }
}
