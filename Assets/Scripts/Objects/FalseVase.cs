using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;

public class FalseVase : MonoBehaviour
{
    [SerializeField] GameObject faketaurNorth;
    [SerializeField] GameObject faketaurEast;
    [SerializeField] GameObject faketaurSouth;
    [SerializeField] GameObject faketaurWest;
    GameObject player;
    GameObject gamePrefs;
    public Transform faketaurTarget;
    public Transform faketaurpos;
    public AudioClip[] monstersound;
    public AudioClip[] vaseBreaking;
    float faketaurSpeed = 20f;
    float pMoveSpeed;
    private void Start()
    {
        player = GameObject.Find("Player(Clone)");
        gamePrefs = GameObject.Find("GamePrefs");
        pMoveSpeed = player.GetComponent<PlayerMove>().MoveSpeed;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            int rDir = Random.Range(0,3);
            switch (rDir)
            {
                case 0: StartCoroutine(FaketaurSpook(faketaurNorth)); break;
                case 1: StartCoroutine(FaketaurSpook(faketaurEast)); break;
                case 2: StartCoroutine(FaketaurSpook(faketaurSouth)); break;
                case 3: StartCoroutine(FaketaurSpook(faketaurWest)); break;
            }
            gameObject.GetComponent<BoxCollider2D>().enabled = false;
        }
    }
    IEnumerator FaketaurSpook(GameObject fakeTaur)
    {
        SoundFXManager.Instance.PlaySoundFXClip(monstersound, transform, 1f);
        player.GetComponent<PlayerMove>().MoveSpeed = 75;
        yield return new WaitForSeconds(0.25f);
        faketaurpos = fakeTaur.transform;
        SpriteRenderer ftaurSprite = fakeTaur.GetComponent<SpriteRenderer>();
        ftaurSprite.enabled = true;
        do
        {
            if (gamePrefs.GetComponent<GamePrefs>().vibrationEnabled == true)
            {
                Handheld.Vibrate();
            }
            faketaurpos.position = Vector3.MoveTowards(faketaurpos.position, faketaurTarget.position, faketaurSpeed * Time.deltaTime);
            yield return new WaitForSeconds(0.01f);
        } while (faketaurpos.position != faketaurTarget.position);
        SoundFXManager.Instance.PlaySoundFXClip(vaseBreaking, transform, 1f);
        ftaurSprite.enabled = false;
        gameObject.SetActive(false);
        player.GetComponent<PlayerMove>().MoveSpeed = pMoveSpeed;
    }
}
