using UnityEngine;

public class CosmeticCheck : MonoBehaviour
{
    private int CrownCheck;
    [SerializeField] SpriteRenderer crown;
    void Start()
    {
        CrownCheck = PlayerPrefs.GetInt("BoughtSkin");
        if(CrownCheck == 1)
        {
            crown.enabled = true;
        }
        else
        {
            crown.enabled = false;
        }
    }

}
