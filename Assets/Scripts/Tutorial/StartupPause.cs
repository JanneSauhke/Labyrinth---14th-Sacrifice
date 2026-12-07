using UnityEngine;

public class StartupPause : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;

    private void Start()
    {
        pauseMenu.GetComponent<PauseMenu>().PauseGame();
    }
}
