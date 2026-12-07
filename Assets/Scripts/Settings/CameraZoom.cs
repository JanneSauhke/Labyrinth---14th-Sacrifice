
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.InputSystem.OnScreen;

// This script allows the player to zoom the camera in and out using the mouse scroll wheel
public class CameraZoom : MonoBehaviour
{
    // Zoom settings
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float smoothSpeed = 10f;
    [SerializeField] private float minZoom = 3.5f;
    [SerializeField] private float maxZoom = 30f;

    private CinemachineCamera cam;
    [SerializeField] private float targetZoom = 30;
    [SerializeField] private float scroll = 0;
    [SerializeField] private bool lockZoom = false;

    private float cameraX;
    private float cameraY; 

    private GameObject defaultLight;
    private GameObject canvasDarknessMask;
    private GameObject canvasBlackMask;
    private GameObject oilSlider;
    private GameObject levelGenerator;
    private GameObject joyStick;

    private void Awake()
    {
        // Get the camera component and set the initial target zoom to the current orthographic size
        cam = GetComponent<CinemachineCamera>();
        targetZoom = cam.Lens.OrthographicSize;
    }

    private void Start()
    {
        // finds all necessary gameobjects for function
        defaultLight = GameObject.Find("DefaultLight");
        canvasDarknessMask = GameObject.Find("DarknessMask");
        canvasBlackMask = GameObject.Find("BlackMask");
        oilSlider = GameObject.Find("LampOilSlider");
        levelGenerator = GameObject.Find("LevelGenerator");
        joyStick = GameObject.Find("joystick");
        canvasBlackMask.SetActive(false); // disables black mask at start during zoom-in phase so player can see the entire maze

        // sets camera X and Y to room X and Y
        cameraX = levelGenerator.GetComponent<MazeGenerator>().MRoomX;
        cameraY = levelGenerator.GetComponent<MazeGenerator>().MRoomY;
        // sets position of camera to be in middle of maze for zoom-in
        gameObject.transform.localPosition = new Vector3(cameraX + 0.95f, cameraY - 5.1f, -10);
    }

    public void LevelZoom()
    {
        StartCoroutine(LevelStartZoom());
    }

    IEnumerator LevelStartZoom()
    {
        lockZoom = true; // prevents changing zoom levels during zoom-in
        canvasBlackMask.SetActive(true);
        canvasDarknessMask.GetComponent<Image>().enabled = false;
        yield return new WaitForSeconds((maxZoom - minZoom) / zoomSpeed / 2f); // waits for the duration of zoom
        canvasBlackMask.SetActive(false);
        defaultLight.SetActive(false); // disables global light after zoom-in
        canvasDarknessMask.GetComponent<Image>().enabled = true;
        lockZoom = false;
        levelGenerator.GetComponent<LevelGenerator>().SpawnPlayer(); // Spawns player
        oilSlider.GetComponent<OilAmount>().GetTorch(); // Gets torch component from player
        oilSlider.GetComponent<OilAmount>().oilUpdated = true; // Starts oil slider
        joyStick.GetComponent<OnScreenStick>().enabled = true;
    }

    private void Update()
    {
        // Read the scroll value from the mouse input
        if (lockZoom == true)
        {
            scroll = 1;
        }
        else
        {
            scroll = Mouse.current.scroll.ReadValue().y;
        }

        // If there is scroll input, adjust the target zoom level
        if (scroll != 0)
        {
            targetZoom -= scroll * zoomSpeed * Time.deltaTime * 2;

            targetZoom = Mathf.Clamp(
                targetZoom,
                minZoom,
                maxZoom
            );
        }

        // Smoothly interpolate the camera's orthographic size towards the target zoom level
        cam.Lens.OrthographicSize = Mathf.Lerp(
            cam.Lens.OrthographicSize,
            targetZoom,
            smoothSpeed * Time.deltaTime
        );
    }
}