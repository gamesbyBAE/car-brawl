using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Detects input from user and raises corresponding events
/// for other subscribed classes.
/// </summary>
[CreateAssetMenu(fileName = "Input Reader", menuName = "Input Reader")]
public class InputReader : ScriptableObject, MyInputActions.IPlayerActionMapActions
{
    [Header("Joystick Event")]
    [SerializeField] Vector2EventChannelSO stickMovement;

    [Header("Firing Bullet Events")]
    [SerializeField] VoidEventChannelSO firingBulletStartedEvent;
    [SerializeField] VoidEventChannelSO firingBulletStoppedEvent;

    [Header("Firing Missile Events")]
    [SerializeField] VoidEventChannelSO firingMissileStartedEvent;
    [SerializeField] VoidEventChannelSO firingMissileStoppedEvent;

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
            firingBulletStartedEvent.RaiseEvent();
        }
        if (context.phase == InputActionPhase.Canceled)
        {
            firingBulletStoppedEvent.RaiseEvent();
        }
    }

    public void OnMissile(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started)
        {
            firingMissileStartedEvent.RaiseEvent();
        }
        if (context.phase == InputActionPhase.Canceled)
        {
            firingMissileStoppedEvent.RaiseEvent();
        }
    }
}
