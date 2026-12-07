using UnityEngine;
using UnityEngine.InputSystem;

public class JoystickPositioner : MonoBehaviour
{
    private GameObject PlayerTarget;
    private Vector3 StickPosStart;
    public bool MoveJoystick = false;
    private bool joystickBeingSet = false;

    [SerializeField] private GameObject controlOptionsMenu;
    [SerializeField] private GameObject OptionsMenu;
    [SerializeField] private GameObject joyStickMenu;
    [SerializeField] private GameObject joyStickMockUp;

    private void Start()
    {
        PlayerTarget = GameObject.Find("JoyStick");
        StickPosStart = PlayerTarget.transform.position;
    }
    private void Update()
    {
        if (joystickBeingSet == true)
            if (Pointer.current.press.wasPressedThisFrame == true)
            {
              MoveJoystick = true;
              joystickBeingSet = false;
            }
        if (MoveJoystick == true)
        {
            PlayerTarget.transform.position = (new Vector3(Pointer.current.position.x.ReadValue(), Pointer.current.position.y.ReadValue(), 0));
            joyStickMockUp.transform.position = (new Vector3(Pointer.current.position.x.ReadValue(), Pointer.current.position.y.ReadValue(), 0));
            if (Pointer.current.press.wasReleasedThisFrame == true)
            {
                MoveJoystick = false;
                controlOptionsMenu.GetComponent<Canvas>().enabled = true;
                OptionsMenu.GetComponent<Canvas>().enabled = true;
                joyStickMenu.GetComponent<Canvas>().enabled = false;
            }
        }
    }

    public void SetJoystick()
    {
        joystickBeingSet = true;
    }

    public void DefaultPos()
    {
        PlayerTarget.transform.position = StickPosStart;
        joyStickMockUp.transform.position = StickPosStart;
    }
}
