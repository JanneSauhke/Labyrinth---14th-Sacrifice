// Used for deleting a few random wall pieces after regular maze generation. Gives more random variety and potentially multiple paths instead 1 long continous path
using UnityEngine;

public class DelRandomWall : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject wall = other.gameObject;
        if (other.CompareTag("Wall"))
        {
            wall.SetActive(false);
            Debug.Log("Wall set inactive");
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        GameObject wall = other.gameObject;
        if (other.CompareTag("Wall"))
        {
            wall.SetActive(false);
            Debug.Log("Wall set inactive");
        }
    }
}
