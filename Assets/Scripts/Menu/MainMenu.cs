// 27.08.2026 Janne Sauhke


using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] GameObject Settings;
    [SerializeField] GameObject LevelSelect;
    [SerializeField] GameObject Credits;
    [SerializeField] GameObject Intro;
    [SerializeField] GameObject sPage;

    public void MainMenuLevelSelect()
    {
        LevelSelect.SetActive(true);
    }
    public void MainMenuExitLevelSelect()
    {
        LevelSelect.SetActive(false);
    }
    public void MainMenuTutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }
    public void MainMenuPlay()
    {

        if (PlayerPrefs.GetInt("cLevel") == 1)
        {
            Intro.SetActive(true);
        }
        else if (PlayerPrefs.HasKey("cLevel"))
        {
            SceneManager.LoadScene("Labyrinth");
        }
        else
        {
            Intro.SetActive(true);
        }
    }
    public void MainMenuSettings()
    {
        Settings.SetActive(true);
    }
    public void StorePage()
    {
        sPage.SetActive(true);
    }
    public void ExitStorePage()
    {
        sPage.SetActive(false);
    }
    public void MainMenuExitSettings()
    {
        Settings.SetActive(false);
    }
    public void MainMenuCredits()
    {
        Credits.SetActive(true);
    }
    public void MainMenuExitCredits()
    {
        Credits.SetActive(false);
    }
    public void MainMenuExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
