using System.Collections;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OilAmount : MonoBehaviour
{
    [SerializeField] private AudioClip[] playerHurt;
    [SerializeField] private TextMeshProUGUI oilText;

    [SerializeField] private GameObject torchSize;
    private SpriteRenderer playerTorchOverlay;
    [SerializeField] private GameObject loseScreen;
    private GameObject oilVase01;
    private GameObject oilVase02;
    private GameObject oilVase03;
    private GameObject key;
    [SerializeField] private Slider oilSlider;
    [SerializeField] private Image sliderFill;
    public int oilCanisters;
    public int maxCanisters = 3;
    public int keys = 0;
    private int oilPCheck;
    public bool oilUpdated = false;
    public float MaxOil = 1000;
    public float MaxPOil = 2000;
    public float CurrentOil;
    public float DrainSpeed = 0.02f;
    private GameObject globalLight;
    private GameObject gameBrightness;

    Color oilBar = new Color(0.9245283f, 0.95f, 0.155f, 1f); // Oil bar color
    Color overlay = new Color(0.1094339f, 0.02217241f, 0.028f, 0.1f); // Darkness overlay starting color
    Color overlayFinal = new Color(0.1094339f, 0.02217241f, 0.028f, 0.9843137f); // Darkness overlay final color

    public void GetTorch() // finds necessary gameobjects after player is spawned in game world
    {
        torchSize = GameObject.Find("PlayerLight");
        //playerTorchOverlay = GameObject.Find("PlayerLightColorMask").GetComponent<SpriteRenderer>();
    }
   private void Start()
    {
        oilPCheck = PlayerPrefs.GetInt("BoughtOil");
        // all oil values start at max value, which is MaxOil
        if(oilPCheck == 1)
        {
            oilSlider.maxValue = MaxPOil;
            oilSlider.value = MaxPOil;
            CurrentOil = MaxPOil;
        }
        else
        {
            oilSlider.maxValue = MaxOil;
            oilSlider.value = MaxOil;
            CurrentOil = MaxOil;
        }
        sliderFill.color = oilBar;
        oilVase01 = GameObject.Find("OilVase01");
        oilVase02 = GameObject.Find("OilVase02");
        oilVase03 = GameObject.Find("OilVase03");
        key = GameObject.Find("Key");
        globalLight = GameObject.Find("ConstantLight");
        gameBrightness = GameObject.Find("GameBrightness");
        VaseUpdate();
    }
    private void Update()
    {
        oilSlider.value = CurrentOil;
        oilText.text = string.Format("{1} / {0}", MaxOil, CurrentOil); // value 1 is maximum oil, value 0 is current oil left
        sliderFill.color = Color.Lerp(Color.red, oilBar, oilSlider.value / (MaxOil / 2)); // define the color of oil slider from orange to red depending on how much oil is left
        if (oilUpdated == true)
        {
            oilUpdated = false;
            StartCoroutine(ReduceOil()); 
        }
    }
    public void StopOilUpdate()
    {
        StopAllCoroutines();
        oilUpdated = false;
    }
    IEnumerator ReduceOil()
    {
        yield return new WaitForSeconds(DrainSpeed); // customizable oil drain speed
        if (CurrentOil >= 1)
        {
            CurrentOil = CurrentOil - 1;
            //playerTorchOverlay.color = Color.Lerp(overlayFinal, overlay, oilSlider.value / MaxOil); // ingame torch color that changes depending on amount of oil left
            torchSize.GetComponent<Light2D>().pointLightOuterRadius = (0.3f + Mathf.Log(CurrentOil / 100 + 1f) * 3); // same as above but for torch size using logarithmic calculation to keep torch going for longer until it rapidly shrinks
            globalLight.GetComponent<Light2D>().intensity = (0.3f + Mathf.Log(CurrentOil / 100 + 1f) / 2.5f) * (gameBrightness.GetComponent<GameBrightness>().Brightness / 50f); // math isnt 100% correct but its close enough
            oilUpdated = true;
        }
        else // no oil, game lost
        {
            yield return new WaitForSeconds(2f);
            SoundFXManager.Instance.PlaySoundFXClipGlobal(playerHurt, transform, 1f);
            loseScreen.GetComponent<Image>().enabled = true;
            yield return new WaitForSeconds(1.5f);
            gameObject.GetComponent<PlayerLives>().LoseLife(3);
        }
    }
    public void VaseUpdate()
    {
        switch (oilCanisters)
        {
            case 0:
                {
                    oilVase01.SetActive(false);
                    oilVase02.SetActive(false);
                    oilVase03.SetActive(false);
                    break;
                }
            case 1:
                {
                    oilVase01.SetActive(true);
                    oilVase02.SetActive(false);
                    oilVase03.SetActive(false);
                    break;
                }
            case 2:
                {
                    oilVase01.SetActive(true);
                    oilVase02.SetActive(true);
                    oilVase03.SetActive(false);
                    break;
                }
            case 3:
                {
                    oilVase01.SetActive(true);
                    oilVase02.SetActive(true);
                    oilVase03.SetActive(true);
                    break;
                }
        }
    }
    public void KeyUpdate()
    {
        keys++;
        key.GetComponent<Image>().enabled = true;
    }

}
