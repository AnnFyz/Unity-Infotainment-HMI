using HMI.Input;
using HMI.Models;
using UnityEngine;
using UnityEngine.InputSystem;

public class NavigationPresenter : MonoBehaviour, HMIInputActions.INavigationActions
{
    [SerializeField]
    private NavigationView _view;
    private NavigationModel _model;
    private HMIInputActions _inputActions;
    private void Awake()
    {
        _model = new NavigationModel();

        _inputActions = new HMIInputActions();
        _inputActions.Navigation.SetCallbacks(this);
    }

    private void OnEnable()
    {
        _inputActions.Navigation.Enable();
    }

    private void OnDisable()
    {
        _inputActions?.Navigation.Disable();
    }

    private void OnDestroy()
    {
        _inputActions.Navigation.SetCallbacks(null);
        _inputActions.Dispose();
    }

    public void OnNext(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            NavigateContent(1);
            Debug.Log("Next");
        }

    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            NavigateContent(-1);
            Debug.Log("Previous");
        }
    }

    public void OnMoveUp(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            NavigateTabs(-1);
            Debug.Log("Move Up");
        }
    }

    public void OnMoveDown(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            NavigateTabs(1);
            Debug.Log("Move Down");
        }   
    }

    public void OnMoveLeft(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            NavigateContent(-1);
            Debug.Log("Move Left");
        }
    }

    public void OnMoveRight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            NavigateContent(1);
            Debug.Log("Move Right");
        }
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (!context.performed || !_view.IsReady)
            return;

        SynchronizeFocus();

        switch (_model.CurrentArea)
        {
            case NavigationArea.MainMenu:
                FocusContentCell(0);
                break;

            case NavigationArea.ContentGrid:
                if (_view.SetCellExpanded(_model.FocusedCellIndex, true))
                    _model.CurrentArea = NavigationArea.DetailView;
                break;

            case NavigationArea.DetailView:
                if (_view.SetCellExpanded(_model.FocusedCellIndex, false))
                    _model.CurrentArea = NavigationArea.ContentGrid;
                break;
        }
    }

    private void NavigateTabs(int direction)
    {
        if (!_view.IsReady || _view.TabCount == 0)
            return;

        if (_model.CurrentArea == NavigationArea.DetailView)
            _view.SetCellExpanded(_model.FocusedCellIndex, false);

        int currentIndex = _view.ActiveTabIndex;
        int nextIndex = (currentIndex + direction + _view.TabCount) % _view.TabCount;

        _model.FocusedTabIndex = nextIndex;
        _model.ActiveTabIndex = nextIndex;

        _view.SelectTab(nextIndex);
        _view.FocusTab(nextIndex);

        _model.CurrentArea = NavigationArea.MainMenu;
        _model.FocusedCellIndex = 0;
    }

    private void NavigateContent(int direction)
    {
        if (!_view.IsReady || _view.CellCount == 0)
            return;

        SynchronizeFocus();

        switch (_model.CurrentArea)
        {
            case NavigationArea.MainMenu:
                if (direction > 0)
                    FocusContentCell(0);
                break;

            case NavigationArea.ContentGrid:
                int nextIndex = (_model.FocusedCellIndex + direction + _view.CellCount) % _view.CellCount;
                FocusContentCell(nextIndex);
                break;

            case NavigationArea.DetailView:
                break;
        }
    }

    private void FocusContentCell(int index)
    {
        if (!_view.FocusCell(index))
            return;

        _model.CurrentArea = NavigationArea.ContentGrid;
        _model.FocusedCellIndex = index;
    }

    private void FocusMainMenu()
    {
        _model.CurrentArea = NavigationArea.MainMenu;
        _model.ActiveTabIndex = _view.ActiveTabIndex;
        _model.FocusedTabIndex = _view.ActiveTabIndex;

        _view.FocusTab(_model.FocusedTabIndex);
    }

    private void SynchronizeFocus()
    {
        if (_model.CurrentArea == NavigationArea.DetailView)
            return;

        int focusedIndex = _view.GetFocusedCellIndex();

        if (focusedIndex >= 0)
        {
            _model.CurrentArea = NavigationArea.ContentGrid;
            _model.FocusedCellIndex = focusedIndex;
        }
        else
        {
            _model.CurrentArea = NavigationArea.MainMenu;
        }
    }
}