using NUnit.Framework.Internal.Filters;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class MazeMonster : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private AudioClip[] monsterSound;
    [SerializeField] private AudioClip[] monsterCrush;
    [SerializeField] private AudioClip[] playerHurt;

    [SerializeField] private Transform attackPosition;
    [SerializeField] public float hitRadius = 0.8f;
    [SerializeField] public float visionRadius = 3f;
    float totalchasetime = 5f;
    [SerializeField] private string patrolTarget = "Null";
    [SerializeField] private int monsterBoredom = 0;
    [SerializeField] private int chaseTimer = 0;

    int currentlevelcheck = 0;
    int difficulty = 0;
    public LayerMask occupiedTile;
    private Tilemap playerTeleSpots; //Used for teleporting player after getting hit
    private List<Vector3> validTelespots = new List<Vector3>();
    private GameObject playerTeleSpotsToggle;
    private GameObject gamePrefs;
    private GameObject oilSlider;
    private GameObject player;
    private GameObject playerFeet;
    private Rigidbody2D monsterBody;
    private GameObject levelGenerator;
    private Vector3 pos;
    private int patrolCorner = -1;
    private int currentCorner = -2;
    public Animator monsterAnimator;
    public SpriteRenderer monsterSprite;
    private bool playerInvincible = false;
    private void Start()
    {
        currentlevelcheck = PlayerPrefs.GetInt("cLevel");
        difficulty = currentlevelcheck / 2;
        if (difficulty > 5)
        {
            difficulty = 5;
        }
        //fetches gameobjects
        oilSlider = GameObject.Find("LampOilSlider");
        player = GameObject.Find("Player(Clone)");
        playerFeet = GameObject.Find("PlayerFeetPosition");
        monsterBody = GetComponent<Rigidbody2D>();
        gamePrefs = GameObject.Find("GamePrefs");
        playerTeleSpots = GameObject.Find("PlayerTeleSpotsMap").GetComponent<Tilemap>();
        playerTeleSpotsToggle = GameObject.Find("PlayerTeleSpotsMap");
        levelGenerator = GameObject.Find("LevelGenerator");
        FindValidTeleSpots();
        pos = transform.position;
        //disables agent features not relevant for 2D topdown game
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        PatrolCheck();
    }
    private void FindValidTeleSpots()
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
        yield return new WaitForSeconds(0.6f);
        SoundFXManager.Instance.PlaySoundFXClipGlobal(monsterCrush, transform, 1f);
        playerFeet.GetComponent<TrailRenderer>().emitting = false;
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
    }
    private void Update()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPosition.position, hitRadius, LayerMask.GetMask("Player"));
        if (hit != null)
        {
            if (playerInvincible == false)
            {
                //if player is not invincible, lose a life
                playerInvincible = true;
                StartCoroutine(LoseLife());
                StartCoroutine(TeleportPlayer());
            }
        }

        Vector2 moveDirection = agent.velocity.normalized;
        Vector3 velocity = agent.velocity;
        float currentSpeed = velocity.magnitude;

        monsterAnimator.SetFloat("MoveMagnitude", currentSpeed);

        if (moveDirection.magnitude > 0.5f)
        {
            {
                monsterAnimator.SetFloat("MoveX", moveDirection.x);
                monsterAnimator.SetFloat("MoveY", moveDirection.y);
            }
        }
        pos = transform.position;

    }
    private void PatrolCheck()
    {
        float difficultycheck = visionRadius + difficulty;
        Collider2D playerDetected = Physics2D.OverlapCircle(attackPosition.position, difficultycheck, LayerMask.GetMask("Player"));
        if (playerDetected != null || chaseTimer >= 1) // chase player if player is within monster chase radius or chasetimer is more than 1
        {
            if (playerDetected != null)
            {
                Debug.Log("Monster Found Player");
                chaseTimer = 0; // resets chase timer if player is within monster chase radius
            }
            StartCoroutine(TargetPlayer());
        }
        else
        {
            StartCoroutine(PatrolMaze());
        }
    }
    public void ForceChase()
    {
        StartCoroutine(TargetPlayer());
    }

    IEnumerator TargetPlayer()
    {
        totalchasetime = 5 + difficulty;
        chaseTimer++;
        if (chaseTimer >= totalchasetime) // if player is not within chase radius for 5 checks reset chasetimer and stop chasing
        {
            Debug.Log("Monster Lost Player");
            chaseTimer = 0;
            monsterBoredom = 30 + (difficulty * 10); // monster goes back to patrolling after chase fast but not always instantly
        }
        // makes sound and calibrates path to player every WaitForSeconds
        SoundFXManager.Instance.PlaySoundFXClip(monsterSound, transform, 1f);
        agent.SetDestination(player.transform.position);
        patrolTarget = "Player";
        yield return new WaitForSeconds(3.5f);
        PatrolCheck();
    }

    IEnumerator PatrolMaze()
    {
        // makes sound and calibrates path to corner of the maze every WaitForSeconds
        //SoundFXManager.Instance.PlaySoundFXClip(monstersound, transform, 1f);
        chaseTimer = 0;
        int patrolSwitcher = Random.Range(0, 41);
        Collider2D hitCorner = Physics2D.OverlapCircle(attackPosition.position, hitRadius, LayerMask.GetMask("Corner"));
        if (hitCorner != null)
        {
            monsterBoredom = monsterBoredom + 20; // 20 is added to monster boredom when idle on a corner
            Debug.Log("Corner is boring, monster now has " + monsterBoredom + " boredom.");
        }
        if (patrolCorner == -1 || (patrolSwitcher + monsterBoredom >= 80)) // Monster will patrol in one direction from 20 to 40 seconds before switching
        {
            Debug.Log("Monster Switching Patrol Route, boredom reset");
            monsterBoredom = 0;
            patrolCorner = Random.Range(0, 3); //Picks random corner to patrol to
            if (patrolCorner == currentCorner)
            {
                if (patrolCorner < 3)
                {
                    patrolCorner++;
                }
                else
                {
                    patrolCorner = 1;
                }
            }
            switch (patrolCorner)
            {
                case 0:
                    agent.SetDestination(new Vector3(-3.5f, -6.45f, 0f));
                    patrolTarget = "Bottom Left";
                    break;
                case 1:
                    agent.SetDestination(new Vector3(-3.5f, 31.65f, 0f));
                    patrolTarget = "Top Left";
                    break;
                case 2:
                    agent.SetDestination(new Vector3(34.9f, 31.65f, 0f));
                    patrolTarget = "Top Right";
                    break;
                case 3:
                    agent.SetDestination(new Vector3(34.9f, -6.45f, 0f));
                    patrolTarget = "Bottom Right";
                    break;
            }
        }
        else
        {
            monsterBoredom++; // adds 1 to current monster boredom, increasing chance of switching patrol route
        }
        currentCorner = patrolCorner;
        yield return new WaitForSeconds(0.5f);
        PatrolCheck();
    }

    private void PositionHitbox()
    {
        Vector2 direction = (player.transform.position - this.transform.position).normalized;

        //hitEffect = Instantiate(Effect, this.transform.position, Quaternion.identity);
        //Destroy(hitEffect, 0.4f);

        attackPosition.position = transform.position + (Vector3)(direction * hitRadius / 2);

        if (PlayerDetector(player, attackPosition, hitRadius / 2))
        {

            print("Hit");
            /*
            if (damageable != null)
            {
                damageable.TakeDamage(_damage);
                CameraShakeManager.instance.CameraShake();
            }
            */
        }

    }

    public bool PlayerDetector(GameObject target, Transform transform, float radius)
    {
        // Returns false, if there is no _target
        if (target == null) return false;

        Vector3 offset = target.transform.position - transform.position;

        // Faster? than normal Vector2.Distance()
        float sqrLen = offset.sqrMagnitude;

        // square the distance we compare with
        return sqrLen <= (radius * radius);
    }

    IEnumerator LoseLife()
    {
        SoundFXManager.Instance.PlaySoundFXClipGlobal(playerHurt, transform, 1f);
        oilSlider.GetComponent<PlayerLives>().LoseLife(1);
        if (gamePrefs.GetComponent<GamePrefs>().vibrationEnabled == true)
        {
            Handheld.Vibrate();
        }
        yield return new WaitForSeconds(2f);
        playerInvincible = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRadius);
    }
}
