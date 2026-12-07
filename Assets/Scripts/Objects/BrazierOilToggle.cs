using UnityEngine;

public class BrazierOilToggle : MonoBehaviour
{
    [SerializeField]private GameObject oilSlider;
    private void Start()
    {
        oilSlider = GameObject.Find("LampOilSlider");
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            oilSlider.GetComponent<OilAmount>().StopOilUpdate();
        }
        else
        {
            Debug.Log("Something is touching the Brazier");
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            oilSlider.GetComponent<OilAmount>().oilUpdated = true;
        }
        else
        {
            Debug.Log("Something is no longer touching the Brazier");
        }
    }
}
