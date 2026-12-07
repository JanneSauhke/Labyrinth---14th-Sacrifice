using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] GameObject CanisterButton;
    private GameObject oilSlider;
    private int oilPCheck;
    public void UseCanister()
    {
        oilSlider = GameObject.Find("LampOilSlider");
        int canisters = oilSlider.GetComponent<OilAmount>().oilCanisters;
        if(canisters > 0)
        {
            oilPCheck = PlayerPrefs.GetInt("BoughtOil");
            oilSlider.GetComponent<OilAmount>().oilCanisters--;
            if(oilPCheck == 1)
            {
                oilSlider.GetComponent<OilAmount>().CurrentOil = oilSlider.GetComponent<OilAmount>().MaxPOil;
            }
            else
            {
                oilSlider.GetComponent<OilAmount>().CurrentOil = oilSlider.GetComponent<OilAmount>().MaxOil;
            }
            oilSlider.GetComponent<OilAmount>().VaseUpdate();
        }
        else
        {
            Debug.Log("Out of canisters!");
        }
    }
}
