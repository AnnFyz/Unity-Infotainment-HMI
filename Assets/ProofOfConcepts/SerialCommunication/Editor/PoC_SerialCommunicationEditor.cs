
using System;
using System.IO.Ports;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PoC_SerialCommunication))]
public class PoC_SerialCommunicationEditor : Editor
{
    private string[] _ports;
    private readonly int[] _baudRates =
    {
        9600, 19200, 38400, 57600, 115200
    };

    private void OnEnable()
    {
        _ports = SerialPort.GetPortNames();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        var poc = (PoC_SerialCommunication)target;

        var portName = serializedObject.FindProperty("portName");
        var baudRate = serializedObject.FindProperty("baudRate");

        EditorGUILayout.LabelField(
            "Serial Port Settings", EditorStyles.boldLabel);

        // Disable serial port settings while connected.
        using (new EditorGUI.DisabledScope(poc.IsConnected))
        {
            if (_ports.Length > 0)
            {
                int index = Array.IndexOf(_ports, portName.stringValue);

                index = EditorGUILayout.Popup(
                    "Port Name", index, _ports);

                if (index >= 0)
                    portName.stringValue = _ports[index];
            }
            else
            {
                EditorGUILayout.LabelField("No COM ports available");
            }

            baudRate.intValue = EditorGUILayout.IntPopup(
                "Baud Rate",
                baudRate.intValue,
                Array.ConvertAll(_baudRates, rate => rate.ToString()),_baudRates);

            DrawPropertiesExcluding(
                serializedObject,
                "m_Script",
                "portName",
                "baudRate",
                "testMessage");
        }

        // Test message remains editable
        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("testMessage"));

        serializedObject.ApplyModifiedProperties();

        EditorGUILayout.Space();

        EditorGUILayout.LabelField(
            "Status",
            poc.IsConnected ? "Connected" : "Disconnected");


        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            using (new EditorGUI.DisabledScope(poc.IsConnected))
            {
                if (GUILayout.Button("Connect"))
                    poc.Connect();
            }

            using (new EditorGUI.DisabledScope(!poc.IsConnected))
            {
                if (GUILayout.Button("Disconnect"))
                    poc.Disconnect();

                if (GUILayout.Button("Send Test Message"))
                    poc.SendTestMessage();
            }
        }
    }

    public override bool RequiresConstantRepaint()
    {
        return Application.isPlaying;
    }
}
