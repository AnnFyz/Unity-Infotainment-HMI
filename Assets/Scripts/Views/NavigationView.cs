using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

[RequireComponent(typeof(PanelRenderer))]
public class NavigationView : MonoBehaviour
{
    private PanelRenderer _panelRenderer;
    private TabView _tabView;

    private FeaturePageView _featurePageView;

    public bool IsReady => _tabView != null;

    public int TabCount => _tabView?.childCount ?? 0;

    public int ActiveTabIndex => _tabView?.selectedTabIndex ?? -1;

    public int CellCount => GetActiveCells().Count;

    private void Awake()
    {
        _panelRenderer = GetComponent<PanelRenderer>();

        _panelRenderer.RegisterUIReloadCallback(OnUIReload);

        _featurePageView = GetComponent<FeaturePageView>();
    }

    private void OnDestroy()
    {
        _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    public void SelectTab(int index)
    {
        if (!IsValidTab(index))
            return;

        _tabView.activeTab = _tabView.GetTab(index);
    }

    public void FocusTab(int index)
    {
        if (!IsValidTab(index))
            return;

        var header = _tabView.GetTabHeader(index);

        header.focusable = true;
        header.schedule.Execute(() => header.Focus());
    }

    private bool IsValidTab(int index)
    {
        return IsReady && index >= 0 && index < TabCount;
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        _tabView = root.Q<TabView>();

        root.RegisterCallback<NavigationMoveEvent>(OnNativeNavigationMove, TrickleDown.TrickleDown);
        root.RegisterCallback<NavigationSubmitEvent>(OnNativeNavigationSubmit, TrickleDown.TrickleDown);
    }

    private void OnNativeNavigationMove(NavigationMoveEvent evt)
    {
        evt.StopImmediatePropagation();
        _tabView.focusController.IgnoreEvent(evt);
    }

    private void OnNativeNavigationSubmit(NavigationSubmitEvent evt)
    {
        evt.StopImmediatePropagation();
    }

    private List<VisualElement> GetActiveCells()
    {
        if (_tabView?.activeTab == null)
        {
            return new List<VisualElement>();
        }

        return _tabView.activeTab.Query<VisualElement>(className: "four-cell-layout__cell").ToList();
    }

    public bool FocusCell(int index)
    {
        var cells = GetActiveCells();

        if (index < 0 || index >= cells.Count)
            return false;

        if (!cells[index].canGrabFocus)
            return false;

        cells[index].Focus();
        return true;
    }

    public bool SetCellExpanded(int index, bool expanded)
    {
        if (!IsReady || _tabView.activeTab == null)
            return false;

        var cells = GetActiveCells();

        if (index < 0 || index >= cells.Count)
            return false;

        var page = _tabView.activeTab.Q<VisualElement>(className: "feature-page");

        if (page == null || _featurePageView == null)
            return false;

        _featurePageView.SetExpanded(page, cells[index], expanded);

        return true;
    }

    public int GetFocusedCellIndex()
    {
        var cells = GetActiveCells();
        var focusedElement = _tabView?.focusController?.focusedElement;

        return cells.FindIndex(cell => cell == focusedElement);
    }
}