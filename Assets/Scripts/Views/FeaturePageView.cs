using UnityEngine;
using UnityEngine.UIElements;

public class FeaturePageView : MonoBehaviour
{
    private PanelRenderer _panelRenderer;
    private int _uiVersion = -1;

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
        if (_uiVersion == version)
            return;

        _uiVersion = version;

        var pages = root.Query<VisualElement>(
            className: "feature-page").ToList();

        foreach (var page in pages)
        {
            InitializePage(page);
        }
    }

    private void InitializePage(VisualElement page)
    {
        var cells = page.Query<VisualElement>(className: "four-cell-layout__cell").ToList();

        foreach (var cell in cells)
        {
            var preview = cell.Q("CellPreview");
            var backButton = cell.Q<Button>("BackButton");

            void SetExpanded(bool expanded)
            {
                page.EnableInClassList("feature-page--expanded", expanded);
                cell.parent.EnableInClassList("four-cell-layout__row--active", expanded);
                cell.EnableInClassList("four-cell-layout__cell--active", expanded);

                if (expanded)
                    backButton.Focus();
                else
                    cell.Focus();
            }

            preview.RegisterCallback<ClickEvent>(_ => SetExpanded(true));

            cell.RegisterCallback<NavigationSubmitEvent>(evt =>
            {
                if (evt.target != cell)
                    return;

                SetExpanded(true);
                evt.StopPropagation();
            });

            backButton.clicked += () => SetExpanded(false);
        }
    }
}