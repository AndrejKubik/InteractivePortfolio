using System;
using Snek.GameUI;
using Snek.SingletonManager;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
public class AllProjectsMenu : SnekMonoBehaviour
{
    [SerializeField] private SnekUIVerticalScrollViewController _scrollViewController;
    [SerializeField] private VerticalLayoutGroup _verticalLayoutGroup;
    [SerializeField] private GameObject _raycastBlocker;

    private EventManager _eventManager;

    private PortfolioCategory[] _portfolioCategories = null;

    public static bool IsButtonHoverEnabled = true;

    protected override bool IsInitializedInStart() // initialized in start to ensure correct UI layout calculations
    {
        return true;
    }

    protected override void OnInitialize()
    {
        SnekSingletonManager.GetSingleton(out _eventManager);

        _portfolioCategories = GetComponentsInChildren<PortfolioCategory>();
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_scrollViewController, nameof(_scrollViewController));
        ValidateEssentialComponent(_verticalLayoutGroup, nameof(_verticalLayoutGroup));
        ValidateEssentialComponent(_raycastBlocker, nameof(_raycastBlocker));

        if (_portfolioCategories == null || _portfolioCategories.Length < 1)
            FailValidation("No portfolio categories found.");
    }

    protected override void OnInitializationSuccess()
    {
        _eventManager.OnRequestProjectOverview += OnRequestProjectOverview;
        _eventManager.OnRequestShowAllProjects += OnRequestShowAllProjects;

        LayoutRebuilder.ForceRebuildLayoutImmediate(_verticalLayoutGroup.transform as RectTransform); //prevents wrong layout calculations for project category pages

        foreach (PortfolioCategory category in _portfolioCategories)
            category.Initialize(new PortfolioCategory.Data(_scrollViewController.MoveScrollViewVertically));
    }

    protected override void OnDispose()
    {
        _eventManager.OnRequestProjectOverview -= OnRequestProjectOverview;
        _eventManager.OnRequestShowAllProjects -= OnRequestShowAllProjects;
    }

    private void OnRequestProjectOverview(PortfolioProject project)
    {
        _raycastBlocker.SetActive(true);

        IsButtonHoverEnabled = false;
    }

    private void OnRequestShowAllProjects()
    {
        _raycastBlocker.SetActive(false);

        IsButtonHoverEnabled = true;
    }

    protected override void OnUpdate()
    {
        _scrollViewController.AllowInertia(!IsDraggingAnyCategory());
    }

    private bool IsDraggingAnyCategory()
    {
        foreach (PortfolioCategory category in _portfolioCategories)
            if (category.IsDragging())
                return true;

        return false;
    }
}
