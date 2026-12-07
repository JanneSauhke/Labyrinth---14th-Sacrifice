using System.Collections;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class Winner : MonoBehaviour
{
    [SerializeField] private AudioClip[] stairs;
    private GameObject winScreen;
    private GameObject oilSlider;
    private GameObject joyStick;
    private GameObject monster;
    private bool gameWon = false;
    private int levelValue;
    private int nextLevelValue;
    private int playerScore;
    private int highScore;
    private int keyCheck;
    private float textFadeTimer = 1f;
    private float elapsedTime = 0f;
    private TextMeshProUGUI winCurrentlevelText;
    private TextMeshProUGUI winNextlevelText;
    private TMP_Text winCurrentlevel;
    private TMP_Text winNextlevel;
    private void Start()
    {
        levelValue = PlayerPrefs.GetInt("cLevel");
        playerScore = PlayerPrefs.GetInt("pScore");
        highScore = PlayerPrefs.GetInt("hScore");
        winScreen = GameObject.Find("Wiener");
        oilSlider = GameObject.Find("LampOilSlider");
        joyStick = GameObject.Find("JoyStick");
        monster = GameObject.Find("Monster(Clone)");
        winCurrentlevelText = GameObject.Find("CurrentLevel").GetComponent<TextMeshProUGUI>();
        winNextlevelText = GameObject.Find("NextLevel").GetComponent<TextMeshProUGUI>();
        winCurrentlevel = GameObject.Find("CurrentLevel").GetComponent<TMP_Text>();
        winNextlevel = GameObject.Find("NextLevel").GetComponent<TMP_Text>();
        keyCheck = oilSlider.GetComponent<OilAmount>().keys;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        keyCheck = oilSlider.GetComponent<OilAmount>().keys;
        if (other.CompareTag("Player") && keyCheck >= 1)
        {
            if (gameWon == false)
            {
                gameWon = true;
                monster.SetActive(false);
                nextLevelValue = levelValue + 1;
                winScreen.GetComponent<Image>().enabled = true;
                winCurrentlevelText.GetComponent<TextMeshProUGUI>().enabled = true;
                winCurrentlevelText.text = $"{"Level: "}{levelValue}";
                oilSlider.SetActive(false);
                joyStick.SetActive(false);
                gameObject.GetComponent<SpriteRenderer>().enabled = false;
                StartCoroutine(WinGame());
            }
        }
        else
        {
            Debug.Log("Something is touching the Exit");
        }
    }
    private YieldInstruction fadeInstruction = new YieldInstruction();
    IEnumerator WinGame()
    {
        SoundFXManager.Instance.PlaySoundFXClipGlobal(stairs, transform, 1f);
        levelValue++;
        playerScore++;
        Color ogCurLevel = winCurrentlevel.color;
        Color ogNextLevel = winNextlevel.color;
        elapsedTime = 0;
        yield return new WaitForSeconds(0.5f);
        while (elapsedTime < textFadeTimer)
        {
            yield return fadeInstruction;
            elapsedTime += Time.deltaTime;
            ogCurLevel.a = 1f - Mathf.Clamp01(elapsedTime / textFadeTimer);
            winCurrentlevel.color = ogCurLevel;
        }
        elapsedTime = 0;
        winNextlevelText.GetComponent<TextMeshProUGUI>().enabled = true;
        winNextlevelText.text = $"{"Next Level: "}{nextLevelValue}";
        while (elapsedTime < textFadeTimer)
        {
            yield return fadeInstruction;
            elapsedTime += Time.deltaTime;
            ogNextLevel.a = 0f + Mathf.Clamp01(elapsedTime / textFadeTimer);
            winNextlevel.color = ogNextLevel;
        }
        yield return new WaitForSeconds(0.5f);
        gameWon = false;
        PlayerPrefs.SetInt("cLevel", levelValue);
        PlayerPrefs.SetInt("pScore", playerScore);
        if(highScore < playerScore)
        {
            PlayerPrefs.SetInt("hScore", playerScore);
        }
        else
        {
            Debug.Log("WinGameElse");
        }
        PlayerPrefs.Save();
        SceneManager.LoadScene("Labyrinth"); //Remember to change this when adding this script to the final product

        //SceneManager.LoadScene("Level " + nextLevel); // nextLevel could be a simple integer for level number
    }
}
