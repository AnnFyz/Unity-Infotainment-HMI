using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class SerialLogView : MonoBehaviour
{
    [SerializeField] private SerialInputHandler _handler;

    private PanelRenderer _panelRenderer;
    private VisualElement _panel;
    private ScrollView _scrollView;
    private Label _output;
    private Button _toggleButton;

    private bool _visible;
    private const int MaxMessages = 50;
    private readonly Queue<string> _messages = new();

    private void Awake()
    {
        _panelRenderer = GetComponent<PanelRenderer>();
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnEnable()
    {
        _handler.OnMessageReceived += AddMessage;
    }

    private void OnDisable()
    {
        _handler.OnMessageReceived -= AddMessage;
    }

    private void OnDestroy()
    {
        _panelRenderer.UnregisterUIReloadCallback(OnUIReload);

        if (_toggleButton != null)
            _toggleButton.clicked -= ToggleLog;
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        if (_toggleButton != null)
            _toggleButton.clicked -= ToggleLog;

        _panel = root.Q("SerialLogPanel");
        _scrollView = root.Q<ScrollView>("SerialLogScrollView");
        _output = root.Q<Label>("SerialLogOutput");
        _toggleButton = root.Q<Button>("ToggleLogButton");

        _output.enableRichText = false;
        _toggleButton.clicked += ToggleLog;

        UpdateVisibility();
    }

    private void AddMessage(string message)
    {
        _messages.Enqueue($"[{DateTime.Now:HH:mm:ss}] RX {message}");

        while (_messages.Count > MaxMessages)
            _messages.Dequeue();

        if (_visible && _output != null)
            RefreshLog();
    }

    private void ToggleLog()
    {
        _visible = !_visible;
        UpdateVisibility();
    }

    private void UpdateVisibility()
    {
        _panel.style.display = _visible ? DisplayStyle.Flex : DisplayStyle.None;
        _toggleButton.text = _visible ? "Hide Log" : "Show Log";

        if (_visible)
            RefreshLog();
    }

    private void RefreshLog()
    {
        _output.text = string.Join("\n", _messages);
        _scrollView.schedule.Execute(() => _scrollView.verticalScroller.value = _scrollView.verticalScroller.highValue);
    }
}