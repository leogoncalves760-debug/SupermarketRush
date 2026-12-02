using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference grabAction;

    [Header("Hand Detection")]
    [SerializeField] private HandGrabSensor handSensor;

    public Animator handAnimator;

    private void OnEnable()
    {
        if (grabAction != null)
        {
            grabAction.action.performed += OnGrab;
            grabAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (grabAction != null)
        {
            grabAction.action.performed -= OnGrab;
            grabAction.action.Disable();
        }
    }

    private void OnGrab(InputAction.CallbackContext context)
    {
        if (handAnimator != null)
        {
            handAnimator.SetTrigger("Grab");
            Debug.Log("Grabbed!");
        }

        if (handSensor != null)
        {
            handSensor.TryGrab();
        }
    }
}
