using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class GamePrefs : MonoBehaviour
{
    [SerializeField] private GameObject masterVolumeSlider;
    [SerializeField] private GameObject SFXVolumeSlider;
    [SerializeField] private GameObject musicVolumeSlider;
    [SerializeField] private GameObject ambientVolumeSlider;

    private GameObject joyStick;
    private float joyStickPosX;
    private float joyStickPosY;
    private GameObject mockupJoystick;
    private GameObject joyStickSizeSlider;
    private GameObject joyStickOpacitySlider;

    public bool vibrationEnabled = false;
    public int Vibration = 0;
    public int FPScounter = 0;

    private GameObject displayFPS;
    private GameObject fpsOnButton;
    private GameObject fpsOnButtonText;
    private GameObject fpsOffButton;
    private GameObject fpsOffButtonText;

    private GameObject vibrateOnButton;
    private GameObject vibrateOnButtonText;
    private GameObject vibrateOffButton;
    private GameObject vibrateOffButtonText;

    private GameObject gameBrightness;

    private void Start()
    {
        masterVolumeSlider = GameObject.Find("Master Volume Slider");
        SFXVolumeSlider = GameObject.Find("Effects Volume Slider");
        musicVolumeSlider = GameObject.Find("Music Volume Slider");
        ambientVolumeSlider = GameObject.Find("Ambient Volume Slider");
        displayFPS = GameObject.Find("FPSdisplay");
        fpsOnButton = GameObject.Find("FPSOnButton");
        fpsOffButton = GameObject.Find("FPSOffButton");
        fpsOnButtonText = GameObject.Find("FPSOnText");
        fpsOffButtonText = GameObject.Find("FPSOffText");
        vibrateOnButton = GameObject.Find("VibrateOnButton");
        vibrateOffButton = GameObject.Find("VibrateOffButton");
        vibrateOnButtonText = GameObject.Find("VibrateOnText");
        vibrateOffButtonText = GameObject.Find("VibrateOffText");
        mockupJoystick = GameObject.Find("JoyStickMockUp");
        joyStick = GameObject.Find("JoyStick");
        joyStickSizeSlider = GameObject.Find("JoyStickSize Slider");
        joyStickOpacitySlider = GameObject.Find("JoyStickOpacity Slider");
        gameBrightness = GameObject.Find("GameBrightness");

        StartCoroutine(Initialize());
    }

    public void ResetPrefs()
    {
        PlayerPrefs.DeleteKey("vibration");
        PlayerPrefs.DeleteKey("FPScounter");
        PlayerPrefs.DeleteKey("masterVolume");
        PlayerPrefs.DeleteKey("joystickSize");
        PlayerPrefs.DeleteKey("joystickOpacity");
        PlayerPrefs.DeleteKey("joystickposX");
        PlayerPrefs.DeleteKey("joystickposY");
        LoadVolumePrefs();
        LoadGeneralPrefs();
        DefaultBrightness();
        displayFPS.SetActive(false);
    }

    public void SavePrefs()
    {
        PlayerPrefs.Save();
    }
    private void LoadGeneralPrefs()
    {
        if (PlayerPrefs.HasKey("vibration"))
        {
            Vibration = PlayerPrefs.GetInt("vibration");
            if (Vibration == 1)
            {
                vibrateOnButton.GetComponent<Image>().enabled = true;
                vibrateOnButtonText.GetComponent<Image>().enabled = true;
                vibrateOffButton.GetComponent<Image>().enabled = false;
                vibrateOffButtonText.GetComponent<Image>().enabled = false;
                vibrationEnabled = true;
            }
            else
            {
                vibrateOnButton.GetComponent<Image>().enabled = false;
                vibrateOnButtonText.GetComponent<Image>().enabled = false;
                vibrateOffButton.GetComponent<Image>().enabled = true;
                vibrateOffButtonText.GetComponent<Image>().enabled = true;
                vibrationEnabled = false;
            }
        }
        if (PlayerPrefs.HasKey("FPScounter"))
        {
            FPScounter = PlayerPrefs.GetInt("FPScounter");
            if (FPScounter == 1)
            {
                fpsOnButton.GetComponent<Image>().enabled = true;
                fpsOnButtonText.GetComponent<Image>().enabled = true;
                fpsOffButton.GetComponent<Image>().enabled = false;
                fpsOffButtonText.GetComponent<Image>().enabled = false;
            }
            else
            {
                fpsOnButton.GetComponent<Image>().enabled = false;
                fpsOnButtonText.GetComponent<Image>().enabled = false;
                fpsOffButton.GetComponent<Image>().enabled = true;
                fpsOffButtonText.GetComponent<Image>().enabled = true;
            }
        }
    }
    private void LoadVolumePrefs()
    {
        if (masterVolumeSlider != null)
        {
            if (PlayerPrefs.HasKey("masterVolume")) // all sound prefs are saved and handled together so only checking one is necessary
            {
                masterVolumeSlider.GetComponent<Slider>().value = PlayerPrefs.GetFloat("masterVolume");
                SFXVolumeSlider.GetComponent<Slider>().value = PlayerPrefs.GetFloat("SFXVolume");
                musicVolumeSlider.GetComponent<Slider>().value = PlayerPrefs.GetFloat("musicVolume");
                ambientVolumeSlider.GetComponent<Slider>().value = PlayerPrefs.GetFloat("ambientVolume");
                if (masterVolumeSlider.GetComponent<Slider>().value == 0.0001f)
                {
                    GameObject muteButton = GameObject.Find("MuteButton");
                    GameObject muteOff = GameObject.Find("MuteOff");
                    GameObject muteText = GameObject.Find("MuteText");
                    GameObject muteOffText = GameObject.Find("MuteOffText");
                    muteButton.GetComponent<Image>().enabled = false;
                    muteText.GetComponent<Image>().enabled = false;
                    muteOff.GetComponent<Image>().enabled = true;
                    muteOffText.GetComponent<Image>().enabled = true;
                }
            }
            else
            {
                masterVolumeSlider.GetComponent<Slider>().value = 0.5f;
                SFXVolumeSlider.GetComponent<Slider>().value = 0.5f;
                musicVolumeSlider.GetComponent<Slider>().value = 0.5f;
                ambientVolumeSlider.GetComponent<Slider>().value = 0.5f;
            }
        }
    }

    private void LoadJoystickPrefs()
    {
        if (joyStickSizeSlider != null)
        {
            if (PlayerPrefs.HasKey("joystickSize"))
            {
                joyStickSizeSlider.GetComponent<Slider>().value = PlayerPrefs.GetFloat("joystickSize");
            }
            else
            {
                joyStickSizeSlider.GetComponent<Slider>().value = 2f;
            }
        }
        if (joyStickOpacitySlider != null)
        {
            if (PlayerPrefs.HasKey("joystickOpacity"))
            {
                joyStickOpacitySlider.GetComponent<Slider>().value = PlayerPrefs.GetFloat("joystickOpacity");
            }
            else
            {
                joyStickOpacitySlider.GetComponent<Slider>().value = 1f;
            }
        }
        if (joyStick != null)
        {
            if (PlayerPrefs.HasKey("joystickposX"))
            {
                joyStickPosX = PlayerPrefs.GetFloat("joystickposX");
            }
            else
            {
                joyStickPosX = joyStick.transform.position.x;
            }
            if (PlayerPrefs.HasKey("joystickposY"))
            {
                joyStickPosY = PlayerPrefs.GetFloat("joystickposY");
            }
            else
            {
                joyStickPosY = joyStick.transform.position.y;
            }
            Vector3 Position = new Vector3(joyStickPosX, joyStickPosY, 0f);
            joyStick.transform.position = Position;
            mockupJoystick.transform.localPosition = Position; // regular position does not work here because reasons
        }

    }
    private void DefaultBrightness()
    {
        gameBrightness.GetComponent<GameBrightness>().DefaultBrightness();
    }
    public void JoystickApply()
    {
        PlayerPrefs.SetFloat("joystickposX", joyStick.GetComponent<Transform>().position.x);
        PlayerPrefs.SetFloat("joystickposY", joyStick.GetComponent<Transform>().position.y);
        PlayerPrefs.SetFloat("joystickSize", joyStickSizeSlider.GetComponent<Slider>().value);
        PlayerPrefs.SetFloat("joystickOpacity", joyStickOpacitySlider.GetComponent<Slider>().value);
        PlayerPrefs.Save();
    }

    public void VolumeApply()
    {
        PlayerPrefs.SetFloat("masterVolume", masterVolumeSlider.GetComponent<Slider>().value);
        PlayerPrefs.SetFloat("SFXVolume", SFXVolumeSlider.GetComponent<Slider>().value);
        PlayerPrefs.SetFloat("musicVolume", musicVolumeSlider.GetComponent<Slider>().value);
        PlayerPrefs.SetFloat("ambientVolume", ambientVolumeSlider.GetComponent<Slider>().value);
        PlayerPrefs.Save();
    }

    public void SetVibration()
    {
        if (vibrationEnabled == false)
        {
            Vibration = 0;
        }
        else
        {
            Vibration = 1;
        }
        PlayerPrefs.SetInt("vibration", Vibration);
        PlayerPrefs.Save();
    }

    public void SetFPS()
    {
        if (displayFPS.activeInHierarchy == false)
        {
            FPScounter = 0;
        }
        else
        {
            FPScounter = 1;
        }
        PlayerPrefs.SetInt("FPScounter", FPScounter);
        PlayerPrefs.Save();
    }

    public void ScoreCounter()
    {
        //PlayerPrefs.SetInt("score", PlayerPrefs.GetInt("score") + 1);
    }

    IEnumerator Initialize()
    {
        yield return new WaitForSeconds(0.001f);
        LoadVolumePrefs();
        LoadGeneralPrefs();
        LoadJoystickPrefs();
        Debug.Log("//PLAYER PREFS//");
        Debug.Log("Master Volume = " + PlayerPrefs.GetFloat("masterVolume"));
        Debug.Log("Vibration = " + PlayerPrefs.GetInt("vibration"));
        Debug.Log("FPS = " + PlayerPrefs.GetInt("FPScounter"));
        Debug.Log("Joystick Size = " + PlayerPrefs.GetFloat("joystickSize"));
        Debug.Log("Joystick Opacity = " + PlayerPrefs.GetFloat("joystickOpacity"));
        Debug.Log("Joystick X = " + PlayerPrefs.GetFloat("joystickposX"));
        Debug.Log("Joystick Y = " + PlayerPrefs.GetFloat("joystickposY"));
        Debug.Log("//PLAYER PREFS//");
    }
}