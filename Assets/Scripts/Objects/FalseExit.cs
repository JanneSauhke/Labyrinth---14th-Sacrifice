using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class FalseExit : MonoBehaviour
{
    [SerializeField]private GameObject player;
    [SerializeField] private GameObject playerTeleSpotsToggle;
    private GameObject levelGenerator;
    [SerializeField] private Tilemap playerTeleSpots;
    [SerializeField] private List<Vector3> validTelespots = new List<Vector3>();
    [SerializeField] private Vector3 pos;
    [SerializeField] public LayerMask occupiedTile;
    [SerializeField] private AudioClip[] trapTriggered;

    private void Start()
    {
        player = GameObject.Find("Player(Clone)");
        playerTeleSpots = GameObject.Find("PlayerTeleSpotsMap").GetComponent<Tilemap>();
        playerTeleSpotsToggle = GameObject.Find("PlayerTeleSpotsMap");
        levelGenerator = GameObject.Find("LevelGenerator");
        FindValidTeleSpots();
        pos = transform.position;
    }
    void FindValidTeleSpots()
    {
        int getCorner = levelGenerator.GetComponent<LevelGenerator>().pickCorner;
        switch (getCorner)
        {
            case 0: validTelespots = levelGenerator.GetComponent<LevelGenerator>().validItemSpawns01; break;
            case 1: validTelespots = levelGenerator.GetComponent<LevelGenerator>().validItemSpawns02; break;
            case 2: validTelespots = levelGenerator.GetComponent<LevelGenerator>().validItemSpawns03; break;
            case 3: validTelespots = levelGenerator.GetComponent<LevelGenerator>().validItemSpawns04; break;
        }
        //validTelespots.Clear();
        //for (int x = playerTeleSpots.cellBounds.xMin; x < playerTeleSpots.cellBounds.xMax; x++)
        //{
        //    for (int y = playerTeleSpots.cellBounds.yMin; y < playerTeleSpots.cellBounds.yMax; y++)
        //    {
        //        Vector3Int cellPosition = new Vector3Int(x, y, 0);

        //        if (playerTeleSpots.HasTile(cellPosition))
        //        {
        //            Vector3 worldPosition = playerTeleSpots.GetCellCenterWorld(cellPosition);

        //            // Check if the position is occupied by any object on the specified layer
        //            Collider2D hit = Physics2D.OverlapCircle(worldPosition, 0.1f, occupiedTile);

        //            if (hit == null)
        //            {
        //                validTelespots.Add(worldPosition);
        //            }
        //        }
        //    }
        //}
    }
    IEnumerator TeleportPlayer()
    {
        int tAttemps = 0;
        float mX = pos.x;
        float mY = pos.y;
        float pX, pY;
        float distanceX;
        float distanceY;
        do
        {
            int rndSpotCount = validTelespots.Count;
            int pckRndSpot = Random.Range(0, rndSpotCount);
            pX = validTelespots[pckRndSpot].x;
            pY = validTelespots[pckRndSpot].y;
            distanceX = mX - pX;
            distanceY = mY - pY;
            tAttemps++;
            if (tAttemps > 1000)
            {
                break;
            }
        } while (distanceX <= 7.5f && distanceY <= 7.5f || distanceX >= -7.5f && distanceY >= -7.5f);
        player.transform.position = new Vector2(pX, pY);
        yield return new WaitForSeconds(0.01f);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SoundFXManager.Instance.PlaySoundFXClip(trapTriggered, transform, 1f);
            StartCoroutine(TeleportPlayer());
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("Something has touched the Fake Exit");
        }
    }
}
