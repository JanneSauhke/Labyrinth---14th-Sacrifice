using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager Instance;

    [SerializeField] private AudioSource SoundFXObject;
    [SerializeField] private AudioSource SoundFXObjectGlobal;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public void PlaySoundFXClipGlobal(AudioClip[] audioClip, Transform spawnTransform, float volume)
    {
        //assign random index
        int rand = Random.Range(0, audioClip.Length);
        //spawn in gameObject
        AudioSource audiosource = Instantiate(SoundFXObjectGlobal, spawnTransform.position, Quaternion.identity, SoundFXManager.Instance.transform);
        //assign the audioclip
        audiosource.clip = audioClip[rand];
        //assign volume
        audiosource.volume = volume;
        //play sound
        audiosource.Play();
        //get length of sound FX clip
        float clipLength = audiosource.clip.length;
        //destroy the clip after it is done playing
        Destroy(audiosource.gameObject, clipLength);
    }

    public void PlaySoundFXClip(AudioClip[] audioClip, Transform spawnTransform, float volume)
    {
        //assign random index
        int rand = Random.Range(0, audioClip.Length);
        //spawn in gameObject
        AudioSource audiosource = Instantiate(SoundFXObject, spawnTransform.position, Quaternion.identity, SoundFXManager.Instance.transform);
        //assign the audioclip
        audiosource.clip = audioClip[rand];
        //assign volume
        audiosource.volume = volume;
        //play sound
        audiosource.Play();
        //get length of sound FX clip
        float clipLength = audiosource.clip.length;
        //destroy the clip after it is done playing
        Destroy(audiosource.gameObject, clipLength);
    }
}