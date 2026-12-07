using UnityEngine;

public class ButtonAnimator : MonoBehaviour
{
    public void MuteOn()
    {
        gameObject.GetComponent<Animator>().SetBool("MuteOn", true);
    }
    public void MuteOff()
    {
        gameObject.GetComponent<Animator>().SetBool("MuteOn", false);
    }
}
