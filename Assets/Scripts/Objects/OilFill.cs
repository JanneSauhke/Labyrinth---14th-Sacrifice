using UnityEngine;

public class OilFill : MonoBehaviour
{
    private GameObject oilSlider;
    [SerializeField] private AudioClip[] oilGot;

    private void Start()
    {
        oilSlider = GameObject.Find("LampOilSlider");
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        {
            int canisters = oilSlider.GetComponent<OilAmount>().oilCanisters;
            if (canisters >= 3)
            {
                Debug.Log("Already at max canisters!");
            }
            else
            {
                SoundFXManager.Instance.PlaySoundFXClip(oilGot, transform, 1f);
                Debug.Log("+1 canister.");
                oilSlider.GetComponent<OilAmount>().oilCanisters++;
                oilSlider.GetComponent<OilAmount>().VaseUpdate();
                Destroy(gameObject);
            }
        }
    }
}
