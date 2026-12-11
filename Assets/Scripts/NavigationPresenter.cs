using UnityEngine;
using UnityEngine.InputSystem;
using HMI.Input;

public class NavigationPresenter : MonoBehaviour, HMIInputActions.INavigationActions
{
    private HMIInputActions _inputActions;

    private void Awake()
    {
        _inputActions = new HMIInputActions();
        _inputActions.Navigation.SetCallbacks(this);
    }

    private void OnEnable()
    {
        _inputActions.Navigation.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Navigation.Disable();
    }

    private void OnDestroy()
    {
        _inputActions.Navigation.SetCallbacks(null);
        _inputActions.Dispose();
    }

    public void OnNext(InputAction.CallbackContext context)
    {
        if (context.performed)
            Debug.Log("Next");
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
        if (context.performed)
            Debug.Log("Previous");
    }

    public void OnMoveUp(InputAction.CallbackContext context)
    {
        if (context.performed)
            Debug.Log("Move Up");
    }

    public void OnMoveDown(InputAction.CallbackContext context)
    {
        if (context.performed)
            Debug.Log("Move Down");
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.performed)
            Debug.Log("Submit");
    }
}