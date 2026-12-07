using TMPro;
using UnityEngine;
using System.Collections;

public class DisplayFPS : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI fpsText;
    [SerializeField] private TextMeshProUGUI bestfpsText;
    [SerializeField] private TextMeshProUGUI lowestfpsText;
    private int bestFps;
    private int lowestFps;

    private float currentFPS;

    private void Start()
    {
        lowestFps = 100;
    }

    private void Update()
    {
        if (Time.timeScale == 1f) // prevents weirdness when game is paused
        {
            currentFPS = 1f / Time.deltaTime;
            UpdateFPS();
        }
    }

    private void UpdateFPS()
    {
        if (currentFPS >= bestFps)
        {
            bestFps = (int)currentFPS;
            bestfpsText.text = $"Best FPS: {bestFps}";
        }

        if (lowestFps >= currentFPS)
        {
            lowestFps = (int)currentFPS;
            lowestfpsText.text = $"Lowest FPS: {lowestFps}";
        }

        fpsText.text = "Current FPS: " + Mathf.RoundToInt(currentFPS);
    }
}
