using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] private GameObject oilSlider;
    [SerializeField] private AudioClip[] keyGot;

    private void Start()
    {
        oilSlider = GameObject.Find("LampOilSlider");
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        {
            SoundFXManager.Instance.PlaySoundFXClip(keyGot, transform, 1f);
            oilSlider.GetComponent<OilAmount>().KeyUpdate();
            gameObject.SetActive(false);
        }
    }
}
