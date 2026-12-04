using Snek.GameUI;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
[RequireComponent(typeof(SnekUIPointerInputDispatcher))]
[RequireComponent(typeof(SnekUIMouseScrollInputDispatcher))]
[UseSnekInspector]
public class AllProjectsMenu : SnekMonoBehaviour
{
    private ScrollRect _scrollRect;
    private SnekUIPointerInputDispatcher _pointerInputDispatcher;
    private SnekUIMouseScrollInputDispatcher _mouseScrollInputDispatcher;

    private PortfolioCategory[] _portfolioCategories = null;

    [SerializeField] private float _scrollSensitivity = 10f;

    protected override bool IsInitializedInStart() // initialized in start to ensure correct UI layout calculations
    {
        return true;
    }

    protected override void OnInitialize()
    {
        GetEssentialComponent(out _scrollRect);
        GetEssentialComponent(out _pointerInputDispatcher);
        GetEssentialComponent(out _mouseScrollInputDispatcher);

        _portfolioCategories = GetComponentsInChildren<PortfolioCategory>(true);
    }

    protected override void Validate()
    {
        if (_portfolioCategories == null || _portfolioCategories.Length < 1)
            FailValidation("No portfolio categories found.");
    }

    protected override void OnInitializationSuccess()
    {
        _mouseScrollInputDispatcher.Initialize(new SnekUIMouseScrollInputDispatcher.Data(OnMouseScroll));

        foreach (PortfolioCategory category in _portfolioCategories)
            category.Initialize(new PortfolioCategory.Data(_scrollRect, _pointerInputDispatcher));
    }

    private void OnMouseScroll(PointerEventData eventData)
    {
        _scrollRect.velocity -= eventData.scrollDelta * _scrollSensitivity;
    }
}
