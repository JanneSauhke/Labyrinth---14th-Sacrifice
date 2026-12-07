using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class GameBrightness : MonoBehaviour
{
    private GameObject brightnessSlider;
    private GameObject globalLight;
    private GameObject pauseMenu;
    public float Brightness = 50f;
    public bool gameShadows = true;

    public static GameBrightness Instance;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        // fetches brightness slider and global light gameobjects
        brightnessSlider = GameObject.Find("Brightness Slider");
        globalLight = GameObject.Find("ConstantLight");
        pauseMenu = GameObject.Find("PauseMenu");
        // sets default brightness to slider value
        SetBrightness();
    }

    public void FetchLights()
    {
        pauseMenu = GameObject.Find("PauseMenu");
        var gamelights = GameObject.FindGameObjectsWithTag("AdjustableLight"); // Braziers and Player light
        foreach (var light in gamelights)
        {
            light.GetComponent<Light2D>().intensity = Brightness / 10 + 0.1f;
        }
        if (PlayerPrefs.GetInt("GameShadows") == 1) // false
        {
            gameShadows = false;
            pauseMenu.GetComponent<PauseMenu>().DisableShadows();
        }
        else if (PlayerPrefs.GetInt("GameShadows") == 2) // true
        {
            gameShadows = true;
            pauseMenu.GetComponent<PauseMenu>().EnableShadows();
        }
        else
        {

        }
    }

    public void SetBrightness()
    {
        brightnessSlider = GameObject.Find("Brightness Slider");
        globalLight = GameObject.Find("ConstantLight");
        Brightness = brightnessSlider.GetComponent<Slider>().value; // brightness gets value from brightness slider
        FetchLights(); // gets currently active lights
        globalLight.GetComponent<Light2D>().intensity = Brightness / 50; // default global light intensity is 1 so we divide by 50
        if (Brightness > 50) 
        {
             gameObject.GetComponent<Light2D>().intensity = (Brightness - 50) / 10; // default intensity is 5 so divide by 10
        }
        else
        {
            gameObject.GetComponent<Light2D>().intensity = 0; // prevents intensity from going into negatives
        }
        PlayerPrefs.SetFloat("brightness", Brightness);
        PlayerPrefs.Save();
    }

    public void DefaultBrightness()
    {
        brightnessSlider.GetComponent<Slider>().value = 50;
    }
}
