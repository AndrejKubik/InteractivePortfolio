using System;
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

    [SerializeField] private VerticalLayoutGroup _verticalLayoutGroup;

    [Space(10f)]
    [SerializeField] private float _scrollSensitivity = 10f;

    private PortfolioCategory[] _portfolioCategories = null;

    private float _scrollRectVelocityY = 0f;

    protected override bool IsInitializedInStart() // initialized in start to ensure correct UI layout calculations
    {
        return true;
    }

    protected override void OnInitialize()
    {
        GetEssentialComponent(out _scrollRect);
        GetEssentialComponent(out _pointerInputDispatcher);
        GetEssentialComponent(out _mouseScrollInputDispatcher);

        _portfolioCategories = GetComponentsInChildren<PortfolioCategory>();
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_verticalLayoutGroup, nameof(_verticalLayoutGroup));

        if (_portfolioCategories == null || _portfolioCategories.Length < 1)
            FailValidation("No portfolio categories found.");
    }

    protected override void OnInitializationSuccess()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(_verticalLayoutGroup.transform as RectTransform); //prevents wrong layout calculations for project category pages

        _mouseScrollInputDispatcher.Initialize(new SnekUIMouseScrollInputDispatcher.Data(OnMouseScroll));

        foreach (PortfolioCategory category in _portfolioCategories)
            category.Initialize(new PortfolioCategory.Data(MoveScrollViewVertically));

        _pointerInputDispatcher.OnDragBegin += OnScrollViewDragBegin;
        _pointerInputDispatcher.OnVerticalDragUpdate += MoveScrollViewVertically;
    }

    protected override void OnDispose()
    {
        _pointerInputDispatcher.OnDragBegin -= OnScrollViewDragBegin;
        _pointerInputDispatcher.OnVerticalDragUpdate -= MoveScrollViewVertically;
    }

    protected override void OnUpdate()
    {
        if (_pointerInputDispatcher.IsDragging || IsDraggingAnyCategory())
            return;

        ApplyVerticalInertiaToScrollRectVelocity();
        MoveScrollViewVertically(_scrollRectVelocityY * Time.deltaTime);
    }

    private bool IsDraggingAnyCategory()
    {
        foreach (PortfolioCategory category in _portfolioCategories)
            if (category.IsDragging())
                return true;

        return false;
    }

    private void OnScrollViewDragBegin(PointerEventData data)
    {
        _scrollRectVelocityY = 0f;
    }

    private void MoveScrollViewVertically(float deltaY)
    {
        RectTransform scrollRectContent = _scrollRect.content;

        float maxY = Mathf.Max(0f, scrollRectContent.rect.height - _scrollRect.viewport.rect.height);

        Vector2 newScrollPosition = scrollRectContent.anchoredPosition;
        newScrollPosition.y = Mathf.Clamp(newScrollPosition.y + deltaY, 0f, maxY);

        scrollRectContent.anchoredPosition = newScrollPosition;

        if (newScrollPosition.y <= 0f || newScrollPosition.y >= maxY)
            _scrollRectVelocityY = 0f;
        else
            _scrollRectVelocityY = deltaY / Time.deltaTime;
    }

    private void ApplyVerticalInertiaToScrollRectVelocity()
    {
        _scrollRectVelocityY = Mathf.Lerp(_scrollRectVelocityY, 0f, Time.deltaTime * 7.5f);
    }

    private void OnMouseScroll(PointerEventData eventData)
    {
        _scrollRectVelocityY -= eventData.scrollDelta.y * _scrollSensitivity;
    }
}
