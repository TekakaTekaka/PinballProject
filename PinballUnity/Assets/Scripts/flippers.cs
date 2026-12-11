using UnityEngine;
using UnityEngine.InputSystem;

public class flippers : MonoBehaviour
{
    public GameObject flipperLeft;
    public GameObject flipperRight;
    public GameObject ballSender;

    SpringJoint2D senderSpring;

    public bool paused;

    void Start()
    {
        senderSpring = ballSender.GetComponent<SpringJoint2D>();
    }
    public void OnFlipperLeftUp(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            flipperLeft.GetComponent<HingeJoint2D>().useMotor = true;
        }
        if (context.canceled)
        {

            flipperLeft.GetComponent<HingeJoint2D>().useMotor = false;
        }
    }
    public void OnFlipperRightUp(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            flipperRight.GetComponent<HingeJoint2D>().useMotor = true;
        }
        if (context.canceled)
        {

            flipperRight.GetComponent<HingeJoint2D>().useMotor = false;
        }
    }

    public void OnBallSender(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            senderSpring.distance = 5;
        }
        if (context.canceled)
        {
            senderSpring.distance = 2;
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (paused)
        {
            paused = false;
            Time.timeScale = 1;
        }
        else if (!paused)
        {
            paused = true;
            Time.timeScale = 0;
        }
    }

    public void OnRetry(InputAction.CallbackContext context)
    {

    }
    void Update()
    {

    }
}
