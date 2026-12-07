using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraTarget : MonoBehaviour
{
    private GameObject playerObject;

    public void FollowPlayer()
    {
        playerObject = GameObject.Find("Player(Clone)");
        gameObject.GetComponent<CinemachineCamera>().Follow = playerObject.transform; // Camera's cinemachine component is set to follow player object
    }
}
