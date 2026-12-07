using UnityEngine;
using UnityEngine.SceneManagement;


public class TutorialExit : MonoBehaviour
{
    [SerializeField] GameObject tutorialEndMessage;
    [SerializeField] GameObject pauseMenu;
    private GameObject keyCheck;
    private int keys;
    private void Start()
    {
        keyCheck = GameObject.Find("LampOilSlider");
        keys = keyCheck.GetComponent<OilAmount>().keys;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        keys = keyCheck.GetComponent<OilAmount>().keys;
        if (other.CompareTag("Player") && keys >= 1)
        {
            tutorialEndMessage.SetActive(true);
            pauseMenu.GetComponent<PauseMenu>().PauseGame();
        }
        else
        {
            Debug.Log("Something is touching the Exit");
        }
    }
    public void ChangeLevel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
    public void MainGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Labyrinth");
    }
}
