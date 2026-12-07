using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DevButtons : MonoBehaviour
{
    private GameObject oilSlider;
    void Start()
    {
        oilSlider = GameObject.Find("LampOilSlider");
    }
    public void DevReset()
    {
        SceneManager.LoadScene("Labyrinth");
    }
    public void DevReduceOil()
    {
        float oilAmount = oilSlider.GetComponent<OilAmount>().CurrentOil;
        oilSlider.GetComponent<OilAmount>().CurrentOil = oilAmount - 400;
    }
    public void DevMoreOil()
    {
        float oilAmount = oilSlider.GetComponent<OilAmount>().CurrentOil;
        oilSlider.GetComponent<OilAmount>().CurrentOil = oilAmount + 400;
    }
    public void ReseLevels()
    {
        int levelValue = 1;
        int score = 0;
        PlayerPrefs.SetInt("cLevel",levelValue);
        PlayerPrefs.SetInt("pScore", score);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Labyrinth");
    }
    public void NextLevel()
    {
        int levelValue = PlayerPrefs.GetInt("cLevel");
        int playerScore = PlayerPrefs.GetInt("pScore");
        int highScore = PlayerPrefs.GetInt("hScore");
        levelValue++;
        playerScore++;
        PlayerPrefs.SetInt("cLevel",levelValue);
        PlayerPrefs.SetInt("pScore", playerScore);
        if (highScore < playerScore)
        {
            PlayerPrefs.SetInt("hScore", playerScore);
        }
        else
        {
            Debug.Log("");
        }
        PlayerPrefs.Save();
        SceneManager.LoadScene("Labyrinth");
    }
    public void ResetIntroCheck()
    {
        PlayerPrefs.DeleteKey("IntroPlayed");
    }
    public void LessLives()
    {

        oilSlider.GetComponent<PlayerLives>().LoseLife(1);
    }
    public void MoreLives()
    {
        oilSlider.GetComponent<PlayerLives>().GainLife(1);
    }
}
