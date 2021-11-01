using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "Input Reader", menuName = "Input Reader")]
public class InputReader : ScriptableObject, MyInputActions.IPlayerActionMapActions
{
    [SerializeField] Vector2EventChannelSO stickMovement;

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

    public void OnMovement(InputAction.CallbackContext context)
    {
        stickMovement.RaiseEvent(inputActions.PlayerActionMap.Movement.ReadValue<Vector2>());
    }

    public void OnAccelerate(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnBrake(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }

    public void OnMissile(InputAction.CallbackContext context)
    {
        throw new System.NotImplementedException();
    }


}
