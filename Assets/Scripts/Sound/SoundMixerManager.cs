using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    private GameObject masterVolumeSlider;
    private float sliderlevel;
    private float mutelevel = 0.5f;
    private void Start()
    {
        masterVolumeSlider = GameObject.Find("Master Volume Slider");
        if (PlayerPrefs.HasKey("masterVolume")) // all volume prefs are saved together so only checking master volume is necessary
        {

        }
        else
        {
            // sets volume to be 50% by default if not defined
            SetMasterVolume(0.5f);
            SetSoundFXVolume(0.5f);
            SetAmbienceVolume(0.5f);
            SetMusicVolume(0.5f);
        }
    }
    public void MuteGame()
    {
        mutelevel = masterVolumeSlider.GetComponent<Slider>().value;
        masterVolumeSlider.GetComponent<Slider>().value = 0.0001f;
        sliderlevel = masterVolumeSlider.GetComponent<Slider>().value;
        audioMixer.SetFloat("masterVolume", -80f);
    }
    public void UnMuteGame()
    {
        if (masterVolumeSlider.GetComponent<Slider>().value == 0.0001f)
        {
            masterVolumeSlider.GetComponent<Slider>().value = mutelevel;
            sliderlevel = masterVolumeSlider.GetComponent<Slider>().value;
            audioMixer.SetFloat("masterVolume", Mathf.Log10(sliderlevel) * 20f);
        }
    }
    public void SetMasterVolume(float level)
    {
        audioMixer.SetFloat("masterVolume", Mathf.Log10(level) * 20f); // sets master volume using a calculation to scale audio linearly rather than using a logarithmic curve
    }

    public void SetAmbienceVolume(float level)
    {
        audioMixer.SetFloat("ambienceVolume", Mathf.Log10(level) * 20f); // sets ambience volume using a calculation to scale audio linearly rather than using a logarithmic curve
    }

    public void SetSoundFXVolume(float level)
    {
        audioMixer.SetFloat("soundFXVolume", Mathf.Log10(level) * 20f); // sets sound effects volume using a calculation to scale audio linearly rather than using a logarithmic curve
    }

    public void SetMusicVolume(float level)
    {
        audioMixer.SetFloat("musicVolume", Mathf.Log10(level) * 20f); // sets music volume using a calculation to scale audio linearly rather than using a logarithmic curve
    }
}
