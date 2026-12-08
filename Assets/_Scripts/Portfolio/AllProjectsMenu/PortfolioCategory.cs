using System;
using System.Collections.Generic;
using Snek.GameUI;
using Snek.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
public class PortfolioCategory : SnekMonoBehaviour, ISnekInitializableWithData<PortfolioCategory.Data>
{
    public readonly struct Data
    {
        public readonly SnekUIPointerInputDispatcher PointerInputDispatcher;
        public readonly Action<float> OnVerticalDrag;

        public Data(SnekUIPointerInputDispatcher pointerInputDispatcher, Action<float> onVerticalDrag)
        {
            PointerInputDispatcher = pointerInputDispatcher;
            OnVerticalDrag = onVerticalDrag;
        }
    }

    [SerializeField] private PortfolioCategoryCarouselController _projectButtonsCarouselController;
    [SerializeField] private TextMeshProUGUI _categoryTitle;

    [Space(10f)]
    [SerializeField] private PortfolioProjectButton _projectButtonPrefab;

    [Space(10f)]
    [SerializeField] private List<PortfolioProjectData> _projects = new();

    private SnekUIPointerInputDispatcher _pointerInputDispatcher;
    private Action<float> _onVerticalDrag;

    public void PrepareInitializationData(Data data)
    {
        _pointerInputDispatcher = data.PointerInputDispatcher;
        _onVerticalDrag = data.OnVerticalDrag;
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_projectButtonsCarouselController, nameof(_projectButtonsCarouselController));
        ValidateEssentialComponent(_categoryTitle, nameof(_categoryTitle));

        ValidateEssentialComponent(_projectButtonPrefab, nameof(_projectButtonPrefab));

        if (_projects.Count < 1)
            FailValidation("No projects assigned to the category.");
        
        ValidateEssentialComponent(_pointerInputDispatcher, nameof(_pointerInputDispatcher));

        if (_onVerticalDrag == null)
            FailValidation("No vertical drag callback assigned.");
    }

    protected override void OnInitializationSuccess()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform); //enforces correct rect calculations down the line

        _categoryTitle.SetText(gameObject.name.Nicify());

        _projectButtonsCarouselController.Initialize(new PortfolioCategoryCarouselController.Data(
            _projects,
            OnEndlessCarouselVerticalDrag,
            _projectButtonPrefab));
    }

    protected void OnEndlessCarouselVerticalDrag(float deltaY)
    {
        //if (!_pointerInputDispatcher.IsDragging)
            _onVerticalDrag.Invoke(deltaY);
    }

    public bool IsDraggingCarousel()
    {
        return _projectButtonsCarouselController.IsDraggingCarousel();
    }
}
