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

    private PortfolioCategory[] _portfolioCategories = null;

    [SerializeField] private float _scrollSensitivity = 10f;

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

        _pointerInputDispatcher.OnDragBegin += OnScrollViewDragBegin;
        _pointerInputDispatcher.OnVerticalDragUpdate += MoveScrollViewVertically;

        foreach (PortfolioCategory category in _portfolioCategories)
            category.Initialize(new PortfolioCategory.Data(_pointerInputDispatcher, MoveScrollViewVertically));
    }

    private void OnScrollViewDragUpdate(float dragDelta)
    {
    }

    protected override void OnDispose()
    {
        _pointerInputDispatcher.OnDragBegin -= OnScrollViewDragBegin;
        _pointerInputDispatcher.OnVerticalDragUpdate -= MoveScrollViewVertically;
    }

    protected override void OnUpdate()
    {
        if (IsDraggingAnyCategoryCarousel() || _pointerInputDispatcher.IsDragging)
            return;

        ApplyVerticalInertiaToScrollRectVelocity();
        MoveScrollViewVertically(_scrollRectVelocityY * Time.deltaTime);
    }

    private void OnScrollViewDragBegin(PointerEventData data)
    {
        _scrollRectVelocityY = 0f;
    }

    private bool IsDraggingAnyCategoryCarousel()
    {
        foreach (PortfolioCategory category in _portfolioCategories)
            if (category.IsDraggingCarousel())
                return true;

        return false;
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
