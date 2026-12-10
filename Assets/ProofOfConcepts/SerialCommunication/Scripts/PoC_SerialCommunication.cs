using System;
using System.IO.Ports;
using System.Threading;
using System.Collections.Concurrent;
using UnityEngine;

public class PoC_SerialCommunication : MonoBehaviour
{
    public event Action<string> OnMessageReceived;

    [Header("Serial Port Settings")]
    [SerializeField] private string portName;
    [SerializeField] private int baudRate = 115200;
    [SerializeField] private Parity parity = Parity.None;
    [SerializeField] private int dataBits = 8;
    [SerializeField] private StopBits stopBits = StopBits.One;
    [SerializeField] private Handshake handshake = Handshake.None;

    [Header("Test Message")]
    [SerializeField] private string testMessage = "Hello from Unity!";

    private SerialPort _serialPort;
    private Thread _readThread;
    private volatile bool _continue;

    private readonly ConcurrentQueue<string> _messages = new();

    public bool IsConnected => _serialPort?.IsOpen == true;

    private void Start()
    {
        Application.runInBackground = true;

        foreach (string port in SerialPort.GetPortNames())
        {
            Debug.Log($"Available port: {port}");
        }
    }

    public void Connect()
    {
        if (_serialPort != null || _readThread?.IsAlive == true)
            return;

        if (Array.IndexOf(SerialPort.GetPortNames(), portName) < 0)
        {
            Debug.LogError("Selected COM port is not available.");
            return;
        }

        try
        {
            _serialPort = new SerialPort
            {
                PortName = portName,
                BaudRate = baudRate,
                Parity = parity,
                DataBits = dataBits,
                StopBits = stopBits,
                Handshake = handshake,
                ReadTimeout = 500,
                WriteTimeout = 500,
                NewLine = "\r\n"
            };

            _serialPort.Open();
            _serialPort.DiscardInBuffer();

            _continue = true;

            SerialPort port = _serialPort;
            _readThread = new Thread(() => Read(port));
            _readThread.IsBackground = true;
            _readThread.Start();

            Debug.Log($"Opened serial port: {portName}");
        }
        catch (Exception exception)
        {
            Debug.LogError(exception.Message);
            Disconnect();
        }
    }

    private void Read(SerialPort port)
    {
        while (_continue)
        {
            try
            {
                string message = port.ReadLine();
                _messages.Enqueue(message);
            }
            catch (TimeoutException) { }
            catch (Exception exception)
            {
                if (_continue)
                    _messages.Enqueue($"Serial error: {exception.Message}");

                _continue = false;
            }
        }
    }

    private void Update()
    {
        while (_messages.TryDequeue(out string message))
        {   
            Debug.Log(message);
            OnMessageReceived?.Invoke(message);
        }
    }

    public void SendTestMessage()
    {
        if (!IsConnected)
            return;

        try
        {
            _serialPort.WriteLine(testMessage);
            Debug.Log($"TX [{_serialPort.PortName}]: {testMessage}");
        }
        catch (Exception exception)
        {
            Debug.LogError(exception.Message);
        }
    }

    public void Disconnect()
    {
        _continue = false;

        if (_readThread?.IsAlive == true)
            _readThread.Join(1000);

        _serialPort?.Dispose();
        _serialPort = null;
    }

    private void OnDisable()
    {
        Disconnect();
    }
}

