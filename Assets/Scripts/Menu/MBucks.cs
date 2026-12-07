using TMPro;
using UnityEngine;

public class MBucks : MonoBehaviour
{
    public int mBucks = 0;
    private int boughtLives;
    private int boughtOil;
    private int boughtSpeed;
    private int boughtTrap;
    private int boughtCosmetic;
    public GameObject visualBucks;
    [SerializeField] TextMeshProUGUI cash;
    [SerializeField] GameObject notEnoughBucks;
    [SerializeField] GameObject boughtLiv;
    [SerializeField] GameObject boughtOi;
    [SerializeField] GameObject boughtSpe;
    [SerializeField] GameObject boughtTra;
    [SerializeField] GameObject boughtCos;

    private void UpdateBucks()
    {
        mBucks = PlayerPrefs.GetInt("PaidBucks");
        cash.text = $"{"Vases: "}{mBucks}";
    }
    public void PurchaseBucks()
    {
        mBucks = mBucks + 100;
        PlayerPrefs.SetInt("PaidBucks", mBucks);
        UpdateBucks();
    }
    public void PurchaseLives()
    {
        if(mBucks >= 75)
        {
            mBucks = mBucks - 75;
            PlayerPrefs.SetInt("BoughtLives", 1);
            boughtLiv.SetActive(false);
        }
        else
        {
            notEnoughBucks.SetActive(true);
        }
    }
    public void PurchaseOilCap()
    {
        if (mBucks >= 100)
        {
            mBucks = mBucks - 100;
            PlayerPrefs.SetInt("BoughtOil", 1);
            boughtOi.SetActive(false);
        }
        else
        {
            notEnoughBucks.SetActive(true);
        }
    }
    public void PurchaseMoveSpeed()
    {
        if (mBucks >= 150)
        {
            mBucks = mBucks - 150;
            PlayerPrefs.SetInt("BoughMoveSpeed", 1);
            boughtSpe.SetActive(false);
        }
        else
        {
            notEnoughBucks.SetActive(true);
        }
    }
    public void PurchaseTraps()
    {
        if (mBucks >= 155)
        {
            mBucks = mBucks - 155;
            PlayerPrefs.SetInt("BoughtTraps", 1);
            boughtTra.SetActive(false);
        }
        else
        {
            notEnoughBucks.SetActive(true);
        }
    }
    public void newSkinPlayer()
    {
        if (mBucks >= 399)
        {
            mBucks = mBucks - 399;
            PlayerPrefs.SetInt("BoughtSkin", 1);
            boughtCos.SetActive(false);
        }
        else
        {
            notEnoughBucks.SetActive(true);
        }
    }
    public void DevClearPurchases()
    {
        PlayerPrefs.SetInt("BoughtLives", 0);
        PlayerPrefs.SetInt("BoughtOil", 0);
        PlayerPrefs.SetInt("BoughMoveSpeed", 0);
        PlayerPrefs.SetInt("BoughtTraps", 0);
        PlayerPrefs.SetInt("BoughtSkin", 0);
    }
    private void Start()
    {
        boughtLives = PlayerPrefs.GetInt("BoughtLives");
        boughtOil = PlayerPrefs.GetInt("BoughtOil");
        boughtSpeed = PlayerPrefs.GetInt("BoughMoveSpeed");
        boughtTrap = PlayerPrefs.GetInt("BoughtTraps");
        boughtCosmetic = PlayerPrefs.GetInt("BoughtSkin");
        mBucks = PlayerPrefs.GetInt("PaidBucks");
        if(boughtLives == 1)
        {
            boughtLiv.SetActive(false);
        }
        if (boughtOil == 1)
        {
            boughtOi.SetActive(false);
        }
        if (boughtSpeed == 1)
        {
            boughtSpe.SetActive(false);
        }
        if (boughtTrap == 1)
        {
            boughtTra.SetActive(false);
        }
        if (boughtCosmetic == 1)
        {
            boughtCos.SetActive(false);
        }
        cash.text = $"{"Vases: "}{mBucks}";
    }
}
