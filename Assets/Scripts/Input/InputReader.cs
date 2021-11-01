using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Detects input from user and raises corresponding events
/// for other subscribed classes.
/// </summary>
[CreateAssetMenu(fileName = "Input Reader", menuName = "Input Reader")]
public class InputReader : ScriptableObject, MyInputActions.IPlayerActionMapActions
{
    [SerializeField] Vector2EventChannelSO stickMovement;
    [SerializeField] VoidEventChannelSO firingStartedEvent;
    [SerializeField] VoidEventChannelSO firingStoppedEvent;

    MyInputActions inputActions;
    private void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new MyInputActions();

            inputActions.PlayerActionMap.SetCallbacks(this);
        }

        inputActions.Enable();
    }
    private void OnDisable()
    {
        inputActions.Disable();
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            stickMovement.RaiseEvent(inputActions.PlayerActionMap.Movement.ReadValue<Vector2>());
        }
    }

    public void OnAccelerate(InputAction.CallbackContext context)
    {

        if (context.phase == InputActionPhase.Performed)
        {
            Debug.Log("Performed");
        }

    }

    public void OnBrake(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started)
        {
            firingStartedEvent.RaiseEvent();
        }
        if (context.phase == InputActionPhase.Canceled)
        {
            firingStoppedEvent.RaiseEvent();
        }
    }

    public void OnMissile(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }
}
