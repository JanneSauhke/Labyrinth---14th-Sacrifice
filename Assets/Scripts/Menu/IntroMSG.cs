using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class IntroMSG : MonoBehaviour
{
    [SerializeField] Image introMSG;
    [SerializeField] TMP_Text introTXT;
    float textFadeTimer = 2.5f;
    float imageFadeTimer = 1.5f;
    int introPlayed = 0;
    private void Start()
    {
        introPlayed = PlayerPrefs.GetInt("IntroPlayed");
        if(introPlayed == 0)
        {
            StartCoroutine(MSG());
        }
        else
        {
            introTXT.enabled = false;
            introMSG.enabled = false;
        }
    }
    private YieldInstruction fadeInstruction = new YieldInstruction();
    IEnumerator MSG()
    {
        yield return new WaitForSeconds(1);
        float elapsedTime = 0;
        Color newColor = introMSG.color;
        Color textColor = introTXT.color;
        while (elapsedTime < textFadeTimer)
        {
            yield return fadeInstruction;
            elapsedTime += Time.deltaTime;
            textColor.a = 1f - Mathf.Clamp01(elapsedTime / textFadeTimer);
            introTXT.color = textColor;
        }
        introTXT.enabled = false;
        elapsedTime = 0;
        while (elapsedTime < imageFadeTimer)
        {
            yield return fadeInstruction;
            elapsedTime += Time.deltaTime;
            newColor.a = 1f - Mathf.Clamp01(elapsedTime / imageFadeTimer);
            introMSG.color = newColor;
        }
        introMSG.enabled = false;
        PlayerPrefs.SetInt("IntroPlayed", 1);
    }
}
