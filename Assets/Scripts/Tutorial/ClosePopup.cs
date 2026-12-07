using UnityEngine;

public class ClosePopup : MonoBehaviour
{
    [SerializeField] GameObject popupMSG;
    [SerializeField] private GameObject oilSlider;
    void Start()
    {
        oilSlider = GameObject.Find("LampOilSlider");
    }
    public void CloseMSG()
    {
        if (gameObject == GameObject.Find("IntroMSG03"))
        {
            popupMSG.SetActive(false);
            oilSlider.GetComponent<OilAmount>().oilUpdated = true;
        }
        else
        {
            popupMSG.SetActive(false);
        }
    }
}
