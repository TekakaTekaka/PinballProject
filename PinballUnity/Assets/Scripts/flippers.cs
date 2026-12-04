using UnityEngine;
using UnityEngine.InputSystem;

public class flippers : MonoBehaviour
{
    [SerializeField] public GameObject flipperLeft;
    [SerializeField] public GameObject flipperRight;

    void Start()
    {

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

    void Update()
    {

    }
}
