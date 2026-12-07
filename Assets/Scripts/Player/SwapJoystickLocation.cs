using UnityEngine;
using UnityEngine.SceneManagement;

public class SwapJoystickLocation : MonoBehaviour
{
    GameObject player;
    public void JoystickSwap()
    {
        player = GameObject.Find("Player(Clone)");
        player.GetComponent<PlayerMove>().UpdateJoystick();
    }
    public void TempBackToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}
