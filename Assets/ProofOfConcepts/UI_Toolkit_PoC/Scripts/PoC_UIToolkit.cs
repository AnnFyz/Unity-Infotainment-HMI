
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class PoC_UIToolkit : MonoBehaviour
{
    [SerializeField]
    private PoC_JsonParsing jsonParsing;

    private PanelRenderer _panelRenderer;
    private TabView _tabView;

    private void Awake()
    {
        _panelRenderer = GetComponent<PanelRenderer>();
    }

    private void OnEnable()
    {
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
        jsonParsing.OnInputReceived += HandleInput;
    }

    private void OnDisable()
    {
        jsonParsing.OnInputReceived -= HandleInput;
        _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        _tabView = null;
    }

    private void OnUIReload(
        PanelRenderer renderer,
        VisualElement root,
        int version)
    {
        _tabView = root.Q<TabView>("main-tab-view");
    }

    private void HandleInput(PoC_JsonParsing.HMIInputEvent input)
    {
        if (_tabView == null)
            return;

        switch (input.Name, input.Event)
        {
            case ("rotary", "cw"):
            case ("right", "pressed"):
                Navigate(1);
                break;

            case ("rotary", "ccw"):
            case ("left", "pressed"):
                Navigate(-1);
                break;

            case ("push", "pressed"):
                _tabView.selectedTabIndex = 0;
                break;
        }
    }

    private void Navigate(int direction)
    {
        int count = _tabView.contentContainer.childCount;

        if (count == 0)
            return;

        int current = _tabView.selectedTabIndex;
        int next = (current + direction + count) % count;

        _tabView.selectedTabIndex = next;
    }
}