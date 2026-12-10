using System;
using UnityEngine;

public class PoC_JsonParsing : MonoBehaviour
{
    [Serializable]
    private class JsonMessage
    {
        public string button;
        public string @event;
    }

    public readonly struct HMIInputEvent
    {
        public readonly string Name;
        public readonly string Event;

        public HMIInputEvent(string name, string eventName)
        {
            Name = name;
            Event = eventName;
        }
    }


    [SerializeField]
    private PoC_SerialCommunication serialCommunication;

    private readonly JsonMessage _message = new();
    public event Action<HMIInputEvent> OnInputReceived;

    private void OnEnable()
    {
        serialCommunication.OnMessageReceived += ParseJson;
    }

    private void OnDisable()
    {
        serialCommunication.OnMessageReceived -= ParseJson;
    }

    public void ParseJson(string json)
    {
        _message.button = null;
        _message.@event = null;

        try
        {
            JsonUtility.FromJsonOverwrite(json, _message);
        }
        catch (ArgumentException exception)
        {
            Debug.LogWarning($"Invalid JSON: {exception.Message}");
            return;
        }

        if (string.IsNullOrEmpty(_message.button) || string.IsNullOrEmpty(_message.@event))
        {
            Debug.LogWarning($"Missing or empty JSON fields: {json}");
            return;
        }

        HMIInputEvent inputEvent = new(_message.button, _message.@event);

        OnInputReceived?.Invoke(inputEvent);

        Debug.Log($"ParseJson {inputEvent.Name}, {inputEvent.Event}");
    }
}