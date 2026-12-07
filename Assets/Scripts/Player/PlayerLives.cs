using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerLives : MonoBehaviour
{
    // player starts at 3 hearts. Taking damage removes one heart and gives one second of invincibility. Losing all hearts loses game.
    public int Lives = 3;
    private int lBCheck;
    int highScore;
    private bool invincibility = false;
    private GameObject blankHeart1;
    private GameObject blankHeart2;
    private GameObject blankHeart3;
    private GameObject musicManager;
    [SerializeField]private GameObject gameOverScreen;

    private void Start()
    {
        lBCheck = PlayerPrefs.GetInt("BoughtLives");
        musicManager = GameObject.Find("MusicManager");
        blankHeart1 = GameObject.Find("HeartBlank1");
        blankHeart2 = GameObject.Find("HeartBlank2");
        blankHeart3 = GameObject.Find("HeartBlank3");
        gameOverScreen = GameObject.Find("GameOverScreen");
        UpdateLives();
    }
    public void LoseLife(int livesLost)
    {
        if (invincibility == false)
        {
            Lives = Lives - livesLost;
            UpdateLives();
            StartCoroutine(InvincibilityWindow());
        }
    }

    IEnumerator InvincibilityWindow()
    {
        invincibility = true;
        yield return new WaitForSeconds(1f);
        invincibility = false;
    }

    public void GainLife(int livesGained)
    {
        if (Lives <= 3)
        {
            Lives = Lives + livesGained;
            UpdateLives();
        }
    }

    public void UpdateLives()
    {
        switch (Lives)
        {
            case 0:
                {
                    blankHeart1.SetActive(true);
                    blankHeart2.SetActive(true);
                    blankHeart3.SetActive(true);
                    if(lBCheck == 1)
                    {
                        Lives = 3;
                        UpdateLives();
                    }
                    else
                    {
                        gameOverScreen.GetComponent<Image>().enabled = true;
                        //oilSlider.SetActive(false);
                        //joyStick.SetActive(false);
                        PlayerPrefs.SetInt("cLevel", 1);
                        PlayerPrefs.SetInt("pScore", 0);
                        PlayerPrefs.Save();
                        StartCoroutine(DeathScreenWaitTimer());
                    }
                    break;
                }
            case 1:
                {
                    blankHeart1.SetActive(false);
                    blankHeart2.SetActive(true);
                    blankHeart3.SetActive(true);
                    Debug.Log("Lives left" + Lives);
                    break;
                }
            case 2:
                {
                    blankHeart1.SetActive(false);
                    blankHeart2.SetActive(false);
                    blankHeart3.SetActive(true);
                    Debug.Log("Lives left" + Lives);
                    break;
                }
            case 3:
                {
                    blankHeart1.SetActive(false);
                    blankHeart2.SetActive(false);
                    blankHeart3.SetActive(false);
                    Debug.Log("Lives left" + Lives);
                    break;
                }
            case 4:
                {
                    blankHeart1.SetActive(false);
                    blankHeart2.SetActive(false);
                    blankHeart3.SetActive(false);
                    Debug.Log("Lives left" + Lives);
                    break;
                }
            default:
                {
                    break;
                }
        }
    }
    IEnumerator DeathScreenWaitTimer()
    {
        yield return new WaitForSeconds(3);
        Destroy(musicManager); // Destroys musicManager to prevent data from current scene carrying over when it shouldnt
        SceneManager.LoadScene("MainMenu");
    }
}
