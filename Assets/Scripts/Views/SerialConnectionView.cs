using System;
using System.IO.Ports;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class SerialConnectionView : MonoBehaviour
{
    [SerializeField] private SerialInputHandler _handler;

    private PanelRenderer _panelRenderer;

    private VisualElement _screen;
    private VisualElement _settings;

    private DropdownField _port;
    private DropdownField _baudRate;
    private DropdownField _parity;
    private DropdownField _dataBits;
    private DropdownField _stopBits;
    private DropdownField _handshake;

    private Button _connectButton;
    private Label _status;

    private Label _launcherStatus;

    private void Awake()
    {
        _panelRenderer = GetComponent<PanelRenderer>();
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDestroy()
    {
        _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        _screen = root.Q("SerialConnectionScreen");
        _settings = root.Q("ConnectionSettings");

        _port = root.Q<DropdownField>("PortDropdown");
        _baudRate = root.Q<DropdownField>("BaudRateDropdown");
        _parity = root.Q<DropdownField>("ParityDropdown");
        _dataBits = root.Q<DropdownField>("DataBitsDropdown");
        _stopBits = root.Q<DropdownField>("StopBitsDropdown");
        _handshake = root.Q<DropdownField>("HandshakeDropdown");

        _connectButton = root.Q<Button>("ConnectButton");
        _status = root.Q<Label>("ConnectionStatus");
        _launcherStatus = root.Q<Label>("LauncherConnectionStatus");

        root.Q<Button>("SerialConnectionButton").clicked += OpenSettings;
        root.Q<Button>("CloseButton").clicked += CloseSettings;
        root.Q<Button>("RefreshPortsButton").clicked += RefreshPorts;

        _connectButton.clicked += ToggleConnection;

        InitializeSettings();
        CloseSettings();
    }

    private void InitializeSettings()
    {
        RefreshPorts();

        SetOptions(_baudRate, new[] { "9600", "19200", "38400", "57600", "115200" }, _handler.BaudRate.ToString());
        SetOptions(_parity, Enum.GetNames(typeof(Parity)), _handler.PortParity.ToString());
        SetOptions(_dataBits, new[] { "5", "6", "7", "8" }, _handler.DataBits.ToString());
        SetOptions(_stopBits, new[] { "One", "OnePointFive", "Two" }, _handler.PortStopBits.ToString());
        SetOptions(_handshake, Enum.GetNames(typeof(Handshake)), _handler.PortHandshake.ToString());
    }

    private void SetOptions(DropdownField field, string[] options, string selectedValue)
    {
        field.choices = new List<string>(options);

        if (field.choices.Contains(selectedValue))
            field.SetValueWithoutNotify(selectedValue);
        else
            field.SetValueWithoutNotify(options.Length > 0 ? options[0] : string.Empty);
    }

    private void RefreshPorts()
    {
        string selectedPort = string.IsNullOrEmpty(_port.value) ? _handler.PortName : _port.value;

        SetOptions(_port, _handler.GetAvailablePorts(), selectedPort);
    }

    private void ToggleConnection()
    {
        if (_handler.IsConnected)
        {
            _handler.Disconnect();
            return;
        }

        if (string.IsNullOrEmpty(_port.value))
            return;

        _handler.Connect(
            _port.value,
            int.Parse(_baudRate.value),
            Enum.Parse<Parity>(_parity.value),
            int.Parse(_dataBits.value),
            Enum.Parse<StopBits>(_stopBits.value),
            Enum.Parse<Handshake>(_handshake.value));
    }

    private void Update()
    {
        if (_screen == null)
            return;

        bool connected = _handler.IsConnected;

        _settings.SetEnabled(!connected);
        _connectButton.SetEnabled(connected || !string.IsNullOrEmpty(_port.value));
        _connectButton.text = connected ? "Disconnect" : "Connect";
        _status.text = connected ? $"Connected to {_handler.PortName}" : "Disconnected";

        _launcherStatus.text = connected ? "● Connected" : "● Disconnected";

        _launcherStatus.EnableInClassList("serial-connection__status--connected", connected);
        _launcherStatus.EnableInClassList("serial-connection__status--disconnected", !connected);

        _status.EnableInClassList("serial-connection__status--connected", connected);
        _status.EnableInClassList("serial-connection__status--disconnected", !connected);
    }

    private void OpenSettings()
    {
        InitializeSettings();
        _screen.style.display = DisplayStyle.Flex;
    }

    private void CloseSettings()
    {
        _screen.style.display = DisplayStyle.None;
    }
}