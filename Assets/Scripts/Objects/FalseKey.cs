using UnityEngine;

public class FalseKey : MonoBehaviour
{
    GameObject monster;
    [SerializeField] private AudioClip[] trapTriggered;
    private void Start()
    {
        monster = GameObject.Find("Monster(Clone)");
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SoundFXManager.Instance.PlaySoundFXClip(trapTriggered, transform, 1f);
            monster.GetComponent<MazeMonster>().ForceChase();
            gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("Something has touched the Fake Key");
        }
    }
}
