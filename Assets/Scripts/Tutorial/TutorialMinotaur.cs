using System.Collections;
using UnityEngine;

public class TutorialMinotaur : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;

    public Transform minotaurTarget;
    public Transform minotaurpos;
    public GameObject minotaur;
    public GameObject mnstrPopup01;
    public GameObject mnstrPopup02;
    public AudioClip[] monstersound;
    float minotaurSpeed = 50f; 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gameObject.GetComponent<BoxCollider2D>().enabled = false;
            StartCoroutine(MinotaurSpook());
        }
        else
        {
            Debug.Log("TM!");
        }
    }
    IEnumerator MinotaurSpook()
    {
        SoundFXManager.Instance.PlaySoundFXClip(monstersound, transform, 1f);
        do
        {
            minotaurpos.position = Vector3.MoveTowards(minotaurpos.position, minotaurTarget.position, minotaurSpeed * Time.deltaTime);
            yield return new WaitForSeconds(0.01f);
        } while (minotaurpos.position != minotaurTarget.position);
        pauseMenu.GetComponent<PauseMenu>().PauseGame();
        mnstrPopup01.SetActive(true);
        mnstrPopup02.SetActive(true);
    }
}
