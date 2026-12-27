using System;
using System.Collections.Generic;
using Snek.GameUI;
using Snek.SingletonManager;
using Snek.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(SnekUIPointerInputDispatcher))]
public class PortfolioCategory : SnekMonoBehaviour, ISnekInitializableWithData<PortfolioCategory.Data>
{
    public readonly struct Data
    {
        public readonly Action<float> OnVerticalDrag;

        public Data(Action<float> onVerticalDrag)
        {
            OnVerticalDrag = onVerticalDrag;
        }
    }

    [SerializeField] private PortfolioCategoryPagedCarousel _pagedCarousel;
    [SerializeField] private TextMeshProUGUI _categoryTitle;
    [SerializeField] private RectTransform _pagesContainer;
    

    [Space(10f)]
    [SerializeField] private PortfolioCategoryPage _categoryPagePrefab;
    [SerializeField] private PortfolioProjectButton _projectButtonPrefab;
    [SerializeField] private GameObject _projectButtonFillerPrefab;

    [Space(10f)]
    [SerializeField] private List<PortfolioProjectData> _projects = new();

    private EventManager _eventManager;
    private SnekUIPointerInputDispatcher _pointerInputDispatcher;

    private Action<float> _onVerticalDrag;

    public void PrepareInitializationData(Data data)
    {
        _onVerticalDrag = data.OnVerticalDrag;
    }

    protected override void OnInitialize()
    {
        SnekSingletonManager.GetSingleton(out _eventManager);

        GetEssentialComponent(out _pointerInputDispatcher);
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_eventManager, nameof(_eventManager));

        ValidateEssentialComponent(_pagedCarousel, nameof(_pagedCarousel));
        ValidateEssentialComponent(_categoryTitle, nameof(_categoryTitle));
        ValidateEssentialComponent(_pagesContainer, nameof(_pagesContainer));

        ValidateEssentialComponent(_categoryPagePrefab, nameof(_categoryPagePrefab));
        ValidateEssentialComponent(_projectButtonPrefab, nameof(_projectButtonPrefab));
        ValidateEssentialComponent(_projectButtonFillerPrefab, nameof(_projectButtonFillerPrefab));

        if (_projects.Count < 1)
            FailValidation("No projects assigned to the category.");

        if (_onVerticalDrag == null)
            FailValidation("Vertical drag callback not assigned.");
    }

    protected override void OnInitializationSuccess()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform); //enforces correct rect calculations down the line

        _categoryTitle.SetText(gameObject.name.Nicify());

        CreateCarouselContent();

        _pagedCarousel.Initialize();

        _pointerInputDispatcher.OnVerticalDragUpdate += OnVerticalDrag;
    }

    protected override void OnDispose()
    {
        _pointerInputDispatcher.OnVerticalDragUpdate -= OnVerticalDrag;
    }

    private void OnVerticalDrag(float dragDelta)
    {
        _onVerticalDrag.Invoke(dragDelta);
    }

    public bool IsDragging()
    {
        return _pointerInputDispatcher.IsDragging;
    }

    private void CreateCarouselContent()
    {
        var projectButtonPrefabTransform = _projectButtonPrefab.transform as RectTransform;
        float projectButtonWidth = projectButtonPrefabTransform.rect.width;

        List <PortfolioCategoryPage> createdPages = new();
        PortfolioCategoryPage currentPage = null;
        
        int maxButtonsPerPage = 0;
        int createdProjectButtons = 0;

        for (int i = 0; i < _projects.Count; i++)
        {
            PortfolioProjectData project = _projects[i];

            if (!currentPage || i % maxButtonsPerPage == 0)
            {
                currentPage = CreateNewCategoryPage();

                createdPages.Add(currentPage);

                if (i == 0)
                {
                    float pageTotalAvailableWidth = currentPage.GetTotalAvailableWidth();
                    float buttonSpacing = currentPage.GetElementSpacing();

                    maxButtonsPerPage = Mathf.FloorToInt((pageTotalAvailableWidth + buttonSpacing) / (projectButtonWidth + buttonSpacing));
                }
            }

            CreateNewProjectButton(currentPage, project);

            createdProjectButtons++;
        }

        int maxCapacity = createdPages.Count * maxButtonsPerPage;
        int requiredFillersCount = maxCapacity - createdProjectButtons;

        for (int i = 0; i < requiredFillersCount; i++)
            Instantiate(_projectButtonFillerPrefab, currentPage.transform);

        foreach (PortfolioCategoryPage page in createdPages)
            page.gameObject.SetActive(false);
    }

    private PortfolioCategoryPage CreateNewCategoryPage()
    {
        PortfolioCategoryPage currentPage = Instantiate(_categoryPagePrefab, _pagesContainer);
        currentPage.Initialize();

        return currentPage;
    }

    private void CreateNewProjectButton(PortfolioCategoryPage currentPage, PortfolioProjectData project)
    {
        PortfolioProjectButton newProjectButton = Instantiate(_projectButtonPrefab, currentPage.transform);
        newProjectButton.Initialize(new PortfolioProjectButton.Data(project, _eventManager));
    }
}
