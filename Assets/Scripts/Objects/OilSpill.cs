using UnityEngine;
using System.Collections;

public class OilSpill : MonoBehaviour
{
    private float OilRadius = 0.25f;
    [SerializeField] private bool playerSlipping = false;
    private GameObject player;
    private GameObject playerFeet;
    private GameObject gamePrefs;
    [SerializeField] private AudioClip[] slipsound;
    private float playerMoveSpeed;

    private void Start()
    {
        player = GameObject.Find("Player(Clone)");
        playerFeet = GameObject.Find("PlayerFeetPosition");
        gamePrefs = GameObject.Find("GamePrefs");
        playerMoveSpeed = player.GetComponent<PlayerMove>().MoveSpeed;
    }
    private void Update()
    {
        Collider2D steppedon = Physics2D.OverlapCircle(gameObject.transform.position, OilRadius, LayerMask.GetMask("PlayerFeet"));
        if (steppedon != null)
        {
            if (playerSlipping == false && player.GetComponent<PlayerMove>().CurrentSpeed > 0.9)
            {
                //if player is not slipping, start slipping
                playerSlipping = true;
                StartCoroutine(OilSlip());
            }
        }
    }
    IEnumerator OilSlip()
    {
        player.GetComponent<PlayerMove>().GetJoystickDirection();
        player.GetComponent<PlayerMove>().InputDisabled = true;
        player.GetComponent<PlayerMove>().MoveSpeed = playerMoveSpeed - 50f;
        playerFeet.GetComponent<TrailRenderer>().emitting = true;
        SoundFXManager.Instance.PlaySoundFXClip(slipsound, transform, 1f);
        if (gamePrefs.GetComponent<GamePrefs>().vibrationEnabled == true)
        {
            Handheld.Vibrate();
        }
        yield return new WaitForSeconds(1f);
        player.GetComponent<PlayerMove>().InputDisabled = false;
        player.GetComponent<PlayerMove>().MoveSpeed = playerMoveSpeed;
        playerFeet.GetComponent<TrailRenderer>().emitting = false;
        yield return new WaitForSeconds(0.3f);
        playerSlipping = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, OilRadius);
    }
}
