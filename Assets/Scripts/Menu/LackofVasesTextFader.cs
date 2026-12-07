using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LackofVasesTextFader : MonoBehaviour
{
    [SerializeField] Image textFader;
    [SerializeField] TMP_Text vaseTXT;
    float textFadeTimer = 1f;
    float imageFadeTimer = 0.25f;
    public void NotEnough()
    {
        vaseTXT.enabled = true;
        textFader.enabled = true;
        Color newColor = textFader.color;
        Color textColor = vaseTXT.color;
        textColor.a = 255f;
        newColor.a = 255f;
        vaseTXT.color = textColor;
        textFader.color = newColor;
        StartCoroutine(Fade());
    }
    private YieldInstruction fadeInstruction = new YieldInstruction();
    IEnumerator Fade()
    {
        yield return new WaitForSeconds(1);
        float elapsedTime = 0;
        Color newColor = textFader.color;
        Color textColor = vaseTXT.color;
        while (elapsedTime < textFadeTimer)
        {
            yield return fadeInstruction;
            elapsedTime += Time.deltaTime;
            textColor.a = 1f - Mathf.Clamp01(elapsedTime / textFadeTimer);
            vaseTXT.color = textColor;
        }
        elapsedTime = 0;
        while (elapsedTime < imageFadeTimer)
        {
            yield return fadeInstruction;
            elapsedTime += Time.deltaTime;
            newColor.a = 1f - Mathf.Clamp01(elapsedTime / imageFadeTimer);
            textFader.color = newColor;
        }
        elapsedTime = 0;
        vaseTXT.enabled = false;
        textFader.enabled = false;

        gameObject.SetActive(false);
    }
}
