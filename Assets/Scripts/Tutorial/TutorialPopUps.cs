using UnityEngine;

public class TutorialPopUps : MonoBehaviour
{
    [SerializeField] GameObject tutorialPopUp;
    [SerializeField] private GameObject pauseMenu;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialPopUp.SetActive(true);
            pauseMenu.GetComponent<PauseMenu>().PauseGame();
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Something is touching the Exit");
        }
    }
}
