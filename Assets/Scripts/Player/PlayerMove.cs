using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    private GameObject joyStick;
    private GameObject joyStickBackground;
    private GameObject joyStickSize;
    public Animator playerAnimator;
    public SpriteRenderer playerAnimSprite;
    private Vector2 moveVector;
    private Vector3 lockedMovement;
    public float MoveSpeed;
    public float CurrentSpeed;
    public float JoystickDistance;
    public float JoystickStuckPos;
    public bool InputDisabled = false;
    private int speedPCheck;

    private void Start()
    {
        speedPCheck = PlayerPrefs.GetInt("BoughMoveSpeed");
        joyStickSize = GameObject.Find("JoyStick");
        joyStick = GameObject.Find("joystick");
        joyStickBackground = GameObject.Find("joystickbackground");
    }
    public void UpdateJoystick()
    {
        joyStickSize = GameObject.Find("JoyStick");
        joyStick = GameObject.Find("joystick");
        joyStickBackground = GameObject.Find("joystickbackground");
        Vector3 movement = new Vector3(moveVector.x, moveVector.y, 0);
        movement.Normalize();
    }

    public void GetJoystickDirection()
    {
        JoystickStuckPos = JoystickDistance;
        lockedMovement = new Vector3(moveVector.x, moveVector.y, 0); // converts to Vector2
    }

    public void InputPlayer(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        float finalspeed;
        Vector3 movement = new Vector3(moveVector.x, moveVector.y, 0); // converts to Vector2
        movement.Normalize();
        JoystickDistance = Vector3.Distance(joyStick.transform.position, joyStickBackground.transform.position);
        if(speedPCheck == 1)
        {
            finalspeed = MoveSpeed * JoystickDistance / 80 / joyStickSize.transform.localScale.x;
        }
        else
        {
            finalspeed = MoveSpeed * JoystickDistance / 85 / joyStickSize.transform.localScale.x;
        }
        //transform.Translate(finalspeed * movement * Time.deltaTime); // old code, use if something breaks
        if (InputDisabled == false) // apply movement if not disabled
        {
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = (finalspeed * movement * Time.fixedDeltaTime); // player movement is joystick input multiplied by speed and timescale
            CurrentSpeed = gameObject.GetComponent<Rigidbody2D>().linearVelocity.magnitude;
        }
        else
        {
            float stuckspeed = MoveSpeed * JoystickStuckPos / 85 / joyStickSize.transform.localScale.x;
            gameObject.GetComponent<Rigidbody2D>().linearVelocity = (stuckspeed * (lockedMovement + movement / 1.5f) * Time.fixedDeltaTime); // uses a combination of joystick movement described above and joystick movement "frozen" at the start of the oil slide
            CurrentSpeed = gameObject.GetComponent<Rigidbody2D>().linearVelocity.magnitude;
        }
        if (moveVector.x > 0.01f && moveVector.y < moveVector.x)
        {
            playerAnimator.SetBool("moveR", true);
            playerAnimator.SetBool("moveL", false);
            playerAnimator.SetBool("moveU", false);
            playerAnimator.SetBool("moveD", false);
        }
        else if (moveVector.x < -0.01f && moveVector.y > moveVector.x)
        {
            playerAnimator.SetBool("moveL", true);
            playerAnimator.SetBool("moveR", false);
            playerAnimator.SetBool("moveU", false);
            playerAnimator.SetBool("moveD", false);
        }
        else if (moveVector.y > 0.01f && moveVector.x < moveVector.y)
        {
            playerAnimator.SetBool("moveU", true);
            playerAnimator.SetBool("moveR", false);
            playerAnimator.SetBool("moveL", false);
            playerAnimator.SetBool("moveD", false);
        }
        else if (moveVector.y < -0.01f && moveVector.x > moveVector.y)
        {
            playerAnimator.SetBool("moveD", true);
            playerAnimator.SetBool("moveR", false);
            playerAnimator.SetBool("moveL", false);
            playerAnimator.SetBool("moveU", false);
        }
        else
        {
            playerAnimator.SetBool("moveR", false);
            playerAnimator.SetBool("moveL", false);
            playerAnimator.SetBool("moveU", false);
            playerAnimator.SetBool("moveD", false);
        }
    }
}
