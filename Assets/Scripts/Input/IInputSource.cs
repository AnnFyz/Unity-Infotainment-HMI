using System;

namespace HMI.Input
{
    [Serializable]
    public class HMIInputEvent
    {
        public string button;
        public string @event;
    }

    public interface IInputSource
    {
        event Action<HMIInputEvent> OnInputReceived;
        event Action OnDisconnected;
    }
}