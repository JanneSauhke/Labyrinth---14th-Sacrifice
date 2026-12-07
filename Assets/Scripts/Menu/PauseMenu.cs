using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static bool gamePausable = true; // is game able to be paused
    public static bool gamePaused = false; // is game paused
    private GameObject musicManager;
    [SerializeField] private GameObject masterVolumeSlider;
    [SerializeField] private GameObject brightnessSlider;
    //private GameObject gameData;

    private string target = "General";
    private GameObject targetMenu;
    private GameObject targetMenuBG;

    private GameObject gamePrefs;
    private GameObject soundMixer;
    private GameObject displayFPS;
    [SerializeField] private GameObject gameBrightness;

    private GameObject joyStick;
    private GameObject joyStickTarget;
    private GameObject joyStickBG;
    private GameObject joyStickMockup;
    [SerializeField] private GameObject joyStickMockupTarget;
    [SerializeField] private GameObject joyStickMockupBG;
    [SerializeField] private Slider joyStickOpacitySlider;
    [SerializeField] private Slider joyStickSizeSlider;
    // private GameObject targetMenuHighlight;
    private void Start()
    {
        targetMenu = GameObject.Find("GeneralOptionsMenu");
        targetMenuBG = GameObject.Find("PauseScreenBackgroundGeneral");
        displayFPS = GameObject.Find("FPSdisplay");
        gameBrightness.gameObject.SetActive(true);
        gameBrightness = GameObject.Find("GameBrightness");

        gamePrefs = GameObject.Find("GamePrefs");
        musicManager = GameObject.Find("MusicManager");

        joyStick = GameObject.Find("JoyStick");
        joyStickTarget = GameObject.Find("joystick");
        joyStickBG = GameObject.Find("joystickbackground");
        joyStickMockup = GameObject.Find("JoyStickMockUp");
        //gameData = GameObject.Find("GameData");

        if (PlayerPrefs.HasKey("brightness"))
        {
            brightnessSlider.GetComponent<Slider>().value = PlayerPrefs.GetFloat("brightness");
            gameBrightness.GetComponent<GameBrightness>().Brightness = brightnessSlider.GetComponent<Slider>().value;
        }
        else
        {
            brightnessSlider.GetComponent<Slider>().value = 50;
            gameBrightness.GetComponent<GameBrightness>().Brightness = brightnessSlider.GetComponent<Slider>().value;
        }

        StartCoroutine(FPScountercheck());
    }
    public void MenuOpen(string menu)
    {
        switch (menu)
        {
            case "Empty":
                DisablePreviousMenu();
                break;
            case "General":
                DisablePreviousMenu();
                target = menu;
                FindMenu();
                EnableCurrentMenu();
                break;
            case "Audio":
                DisablePreviousMenu();
                target = menu;
                FindMenu();
                EnableCurrentMenu();
                break;
            case "Controls":
                DisablePreviousMenu();
                target = menu;
                FindMenu();
                EnableCurrentMenu();
                break;
            case "Graphics":
                DisablePreviousMenu();
                target = menu;
                FindMenu();
                EnableCurrentMenu();
                break;
            default:
                Debug.LogWarning("Error, invalid menu name!");
                break;
        }
    }
    public void FindMenu()
    {
        targetMenu = GameObject.Find(target + "OptionsMenu");
        targetMenuBG = GameObject.Find("PauseScreenBackground" + target);
       // targetMenuHighlight = GameObject.Find(target + "Highlight");
    }
    public void DisablePreviousMenu()
    {
        targetMenu.GetComponent<Canvas>().enabled = false;
        targetMenuBG.GetComponent<Image>().enabled = false;
       // targetMenuHighlight.GetComponent<Image>().enabled = false;
    }

    public void EnableCurrentMenu()
    {
        targetMenu.GetComponent<Canvas>().enabled = true;
        targetMenuBG.GetComponent<Image>().enabled = true;
       // targetMenuHighlight.GetComponent<Image>().enabled = true;
    }
    public void PauseGame()
    {
        if (gamePaused == false)
        {
            gamePaused = true;
            Time.timeScale = 0f;
           // pauseMenuCanvas.GetComponent<Canvas>().enabled = true; DO VIA BUTTONS
            Debug.Log("Paused");
        }
        else
        {
            Debug.LogError("PAUSE MENU ERROR: Game already paused");
        }
    }
    public void ResumeGame()
    {
        if (gamePaused == true)
        {
            gamePaused = false;
            Time.timeScale = 1f;
           // pauseMenuCanvas.GetComponent<Canvas>().enabled = false; DO VIA BUTTONS
            Debug.Log("Unpaused");
        }
        else
        {
            Debug.LogError("PAUSE MENU ERROR: Game Unpaused while in menu");
        }
    }
    public void BackToMainMenu()
    {
        Destroy(musicManager); // Destroys musicManager to prevent data from current scene carrying over when it shouldnt
        //Destroy(gameData);
        gamePaused = false;
        Time.timeScale = 1f;
      // pauseMenuCanvas.GetComponent<Canvas>().enabled = false; DO VIA BUTTONS
        SceneManager.LoadScene("MainMenu");
    }

    public void MuteGame()
    {
       soundMixer = GameObject.Find("SoundMixerManager");
       if (masterVolumeSlider.GetComponent<Slider>().value > 0.0001f)
        {
            soundMixer.GetComponent<SoundMixerManager>().MuteGame();
        }
       else
        {
            soundMixer.GetComponent<SoundMixerManager>().UnMuteGame();
        }
    }

    public void MuteChecker()
    {
        GameObject muteButton = GameObject.Find("MuteButton");
        GameObject muteOff = GameObject.Find("MuteOff");
        GameObject muteText = GameObject.Find("MuteText");
        GameObject muteOffText = GameObject.Find("MuteOffText");
        if (masterVolumeSlider.GetComponent<Slider>().value == 0.0001f)
        {
            muteButton.GetComponent<Image>().enabled = false;
            muteText.GetComponent<Image>().enabled = false;
            muteOff.GetComponent<Image>().enabled = true;
            muteOffText.GetComponent<Image>().enabled = true;
        }
        else
        {
            muteButton.GetComponent<Image>().enabled = true;
            muteText.GetComponent<Image>().enabled = true;
            muteOff.GetComponent<Image>().enabled = false;
            muteOffText.GetComponent<Image>().enabled = false;
        }
    }
    public void DisableShadows()
    {
        var gamewalls = GameObject.FindGameObjectsWithTag("Wall"); // Walls
        foreach (var shadow in gamewalls)
        {
            shadow.GetComponent<ShadowCaster2D>().enabled = false;
        }
        var gamevases = GameObject.FindGameObjectsWithTag("Vase"); // Vases
        foreach (var shadow in gamevases)
        {
            shadow.GetComponent<ShadowCaster2D>().enabled = false;
        }
        PlayerPrefs.SetInt("GameShadows", 1); // false
    }

    public void EnableShadows()
    {
        var gamewalls = GameObject.FindGameObjectsWithTag("Wall"); // Walls
        foreach (var shadow in gamewalls)
        {
            shadow.GetComponent<ShadowCaster2D>().enabled = true;
        }
        var gamevases = GameObject.FindGameObjectsWithTag("Vase"); // Vases
        foreach (var shadow in gamevases)
        {
            shadow.GetComponent<ShadowCaster2D>().enabled = true;
        }
        PlayerPrefs.SetInt("GameShadows", 2); // true
    }

    public void DisplayFPS()
    {
        if (displayFPS.activeInHierarchy == false)
        {
            displayFPS.SetActive(true);
            gamePrefs.GetComponent<GamePrefs>().SetFPS();
        }
        else
        {
            displayFPS.SetActive(false);
            gamePrefs.GetComponent<GamePrefs>().SetFPS();
        }
    }

    public void SetBrightness()
    {
      gameBrightness.GetComponent<GameBrightness>().SetBrightness();
    }

    public void Vibration()
    {
        if (gamePrefs.GetComponent<GamePrefs>().vibrationEnabled == false)
        {
            Handheld.Vibrate();
            gamePrefs.GetComponent<GamePrefs>().vibrationEnabled = true;
            gamePrefs.GetComponent<GamePrefs>().SetVibration();
        }
        else
        {
            Handheld.Vibrate();
            gamePrefs.GetComponent<GamePrefs>().vibrationEnabled = false;
            gamePrefs.GetComponent<GamePrefs>().SetVibration();
        }
    }

    public void JoystickSize()
    {
       joyStick.GetComponent<RectTransform>().localScale = new Vector2(joyStickSizeSlider.value, joyStickSizeSlider.value);
       joyStickMockup.GetComponent<RectTransform>().localScale = new Vector2(joyStickSizeSlider.value, joyStickSizeSlider.value);
    }

    public void JoystickOpacity()
    {
        // could make array with getcomponentsinchildren but each parent only has 2 children and BG uses slightly different color values
        joyStickTarget.GetComponent<Image>().color = new Color(1, 1, 1, joyStickOpacitySlider.value);
        joyStickBG.GetComponent<Image>().color = new Color(0.73725490196f, 0.73725490196f, 0.73725490196f, joyStickOpacitySlider.value);
        joyStickMockupTarget.GetComponent<Image>().color = new Color(1, 1, 1, joyStickOpacitySlider.value);
        joyStickMockupBG.GetComponent<Image>().color = new Color(0.73725490196f, 0.73725490196f, 0.73725490196f, joyStickOpacitySlider.value);
    }

    public void ResetJoystick()
    {
        joyStickOpacitySlider.value = 1;
        joyStickSizeSlider.value = 2;
        JoystickSize();
        JoystickOpacity();
    }

    public void SavePrefs()
    {
        gamePrefs.GetComponent<GamePrefs>().SavePrefs();
    }

    public void ResetPrefs()
    {
        gamePrefs.GetComponent<GamePrefs>().ResetPrefs();
        ResetJoystick();
    }

    IEnumerator FPScountercheck()
    {
        yield return new WaitForSeconds(0.0001f); // dumb way to make sure scripts are able to initialize and fetch FPS counter before it is deactivated
        if (PlayerPrefs.HasKey("FPScounter") && PlayerPrefs.GetInt("FPScounter") == 1)
        {
            displayFPS.SetActive(true);
        }
        else
        {
            displayFPS.SetActive(false);
        }
    }
}
