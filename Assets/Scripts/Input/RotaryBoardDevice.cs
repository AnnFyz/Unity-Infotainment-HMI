using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

[StructLayout(LayoutKind.Sequential)]
public struct RotaryBoardState : IInputStateTypeInfo
{
    public FourCC format => new FourCC('R', 'O', 'T', 'B');

    [InputControl(layout = "Button", format = "FLT")]
    public float clockwise;

    [InputControl(layout = "Button", format = "FLT")]
    public float counterClockwise;

    [InputControl(layout = "Button", format = "FLT")]
    public float push;

    [InputControl(layout = "Button", format = "FLT")]
    public float up;

    [InputControl(layout = "Button", format = "FLT")]
    public float down;

    [InputControl(layout = "Button", format = "FLT")]
    public float left;

    [InputControl(layout = "Button", format = "FLT")]
    public float right;
}

#if UNITY_EDITOR
[UnityEditor.InitializeOnLoad]
#endif

[InputControlLayout(displayName = "Rotary Board", stateType = typeof(RotaryBoardState), canRunInBackground = true)]
public class RotaryBoardDevice : InputDevice
{
    public ButtonControl clockwise { get; private set; }
    public ButtonControl counterClockwise { get; private set; }
    public ButtonControl push { get; private set; }

    public ButtonControl up { get; private set; }
    public ButtonControl down { get; private set; }
    public ButtonControl left { get; private set; }
    public ButtonControl right { get; private set; }

    static RotaryBoardDevice()
    {
        InputSystem.RegisterLayout<RotaryBoardDevice>();
    }

    protected override void FinishSetup()
    {
        base.FinishSetup();

        clockwise = GetChildControl<ButtonControl>(nameof(clockwise));
        counterClockwise = GetChildControl<ButtonControl>(nameof(counterClockwise));
        push = GetChildControl<ButtonControl>(nameof(push));

        up = GetChildControl<ButtonControl>(nameof(up));
        down = GetChildControl<ButtonControl>(nameof(down));
        left = GetChildControl<ButtonControl>(nameof(left));
        right = GetChildControl<ButtonControl>(nameof(right));
    }

    [RuntimeInitializeOnLoadMethod]
    private static void InitializeInPlayer()
    {

    }
}