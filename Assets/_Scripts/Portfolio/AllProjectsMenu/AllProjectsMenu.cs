using Snek.GameUI;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
public class AllProjectsMenu : SnekMonoBehaviour
{
    [SerializeField] private SnekUIVerticalScrollViewController _scrollViewController;
    [SerializeField] private VerticalLayoutGroup _verticalLayoutGroup;

    private PortfolioCategory[] _portfolioCategories = null;

    protected override bool IsInitializedInStart() // initialized in start to ensure correct UI layout calculations
    {
        return true;
    }

    protected override void OnInitialize()
    {
        _portfolioCategories = GetComponentsInChildren<PortfolioCategory>();
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_scrollViewController, nameof(_scrollViewController));
        ValidateEssentialComponent(_verticalLayoutGroup, nameof(_verticalLayoutGroup));

        if (_portfolioCategories == null || _portfolioCategories.Length < 1)
            FailValidation("No portfolio categories found.");
    }

    protected override void OnInitializationSuccess()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(_verticalLayoutGroup.transform as RectTransform); //prevents wrong layout calculations for project category pages

        foreach (PortfolioCategory category in _portfolioCategories)
            category.Initialize(new PortfolioCategory.Data(_scrollViewController.MoveScrollViewVertically));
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
