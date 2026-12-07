using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;

public class StartTutorialScripts : MonoBehaviour
{
    public GameObject GameCamera;
    [SerializeField]private GameObject defaultLight;
    [SerializeField]private GameObject canvasDarknessMask;
    [SerializeField] private GameObject canvasBlackMask;
    [SerializeField] private GameObject oilSlider;
    [SerializeField] private GameObject joyStick;
    void Start()
    {
        defaultLight = GameObject.Find("DefaultLight");
        canvasDarknessMask = GameObject.Find("DarknessMask");
        canvasBlackMask = GameObject.Find("BlackMask");
        oilSlider = GameObject.Find("LampOilSlider");
        joyStick = GameObject.Find("joystick");
        GameCamera = GameObject.Find("CinemachineCamera");
        canvasBlackMask.SetActive(false);
        GameCamera.GetComponent<CameraTarget>().FollowPlayer();
        oilSlider.GetComponent<OilAmount>().GetTorch();
        oilSlider.GetComponent<OilAmount>().oilUpdated = false;
        joyStick.GetComponent<OnScreenStick>().enabled = true;
    }
}
