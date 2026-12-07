using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroScript : MonoBehaviour
{
    [SerializeField] Transform introTargetPos01;
    [SerializeField] Transform introTargetPos02;
    [SerializeField] Transform introTargetPos03;
    [SerializeField] Transform introObject;
    float scrollSpeed = 550f;
    void Awake()
    {
        StartCoroutine(IntroSequence01());
    }
    public void SkipIntro()
    {
        SceneManager.LoadScene("Labyrinth");
    }
    IEnumerator IntroSequence01()
    {
        yield return new WaitForSeconds(2f);
        do
        {
            introObject.position = Vector3.MoveTowards(introObject.position, introTargetPos01.position, scrollSpeed * Time.deltaTime);
            yield return new WaitForSeconds(0.01f);
        } while (Vector3.Distance(introObject.position, introTargetPos01.position) >= 0.1f);
        yield return new WaitForSeconds(2f);
        StartCoroutine(IntroSequence02());
    }
    IEnumerator IntroSequence02()
    {
        do
        {
            introObject.position = Vector3.MoveTowards(introObject.position, introTargetPos02.position, scrollSpeed * Time.deltaTime);
            yield return new WaitForSeconds(0.01f);
        } while (Vector3.Distance(introObject.position, introTargetPos02.position) >= 0.1f);
        yield return new WaitForSeconds(2f);
        StartCoroutine(IntroSequence03());
    }
    IEnumerator IntroSequence03()
    {
        do
        {
            introObject.position = Vector3.MoveTowards(introObject.position, introTargetPos03.position, scrollSpeed * Time.deltaTime);
            yield return new WaitForSeconds(0.01f);
        } while (Vector3.Distance(introObject.position, introTargetPos03.position) >= 0.1f);
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("Labyrinth");
    }
}
