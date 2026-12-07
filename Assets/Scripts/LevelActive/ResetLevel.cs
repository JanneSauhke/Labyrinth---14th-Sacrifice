using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetLevel : MonoBehaviour
{
    public void ResetCurrentLevel()
    {
        SceneManager.LoadScene("Random"); //Remember to change for final build
    }
}
