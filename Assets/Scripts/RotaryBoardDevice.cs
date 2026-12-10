using System.Runtime.InteropServices;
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
    public float arrowRight;

    [InputControl(layout = "Button", format = "FLT")]
    public float arrowLeft;

    [InputControl(layout = "Button", format = "FLT")]
    public float arrowUp;

    [InputControl(layout = "Button", format = "FLT")]
    public float arrowDown;
}