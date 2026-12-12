using HMI.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class RotaryBoardInputAdapter : MonoBehaviour
{
    [SerializeField] private MonoBehaviour _inputSourceComponent;

    private IInputSource _inputSource;
    private RotaryBoardDevice _device;

    private void OnEnable()
    {
        _inputSource = _inputSourceComponent as IInputSource;

        if (_inputSource == null)
        {
            Debug.LogError("Invalid input source.");
            return;
        }

        _device = InputSystem.AddDevice<RotaryBoardDevice>();
        _inputSource.OnInputReceived += ProcessInput;
        _inputSource.OnDisconnected += ResetState;
    }

    private void OnDisable()
    {
        if (_inputSource != null)
        {
            _inputSource.OnInputReceived -= ProcessInput;
            _inputSource.OnDisconnected -= ResetState;
        }

        if (_device != null && _device.added)
            InputSystem.RemoveDevice(_device);

        _device = null;
    }

    private void ProcessInput(HMIInputEvent inputEvent)
    {
        if (inputEvent.button == "rotary")
        {
            if (inputEvent.@event == "cw")
                SimulateButtonPress(_device.clockwise);
            else if (inputEvent.@event == "ccw")
                SimulateButtonPress(_device.counterClockwise);

            return;
        }

        if (inputEvent.@event != "pressed" && inputEvent.@event != "released")
            return;

        ButtonControl control = inputEvent.button switch
        {
            "up" => _device.up,
            "down" => _device.down,
            "left" => _device.left,
            "right" => _device.right,
            "push" => _device.push,
            _ => null
        };

        if (control != null)
            InputSystem.QueueDeltaStateEvent(control, inputEvent.@event == "pressed" ? 1f : 0f);
    }

    private void SimulateButtonPress(ButtonControl control)
    {
        InputSystem.QueueDeltaStateEvent(control, 1f);
        InputSystem.QueueDeltaStateEvent(control, 0f);
    }

    private void ResetState()
    {
        if (_device != null && _device.added)
            InputSystem.QueueStateEvent(_device, new RotaryBoardState());
    }
}