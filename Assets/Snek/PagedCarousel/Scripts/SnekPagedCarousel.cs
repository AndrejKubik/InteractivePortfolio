using System;
using System.Collections.Generic;
using DG.Tweening;
using Snek.GameUI;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
[RequireComponent(typeof(RectTransform))]
public class SnekPagedCarousel : SnekMonoBehaviour
{
    [SerializeField] private RectTransform _pagesContainer;
    [SerializeField] private SnekUIButton _previousPageButton;
    [SerializeField] private SnekUIButton _nextPageButton;

    [Space(10f)]
    [SerializeField, Min(0f)] private float _slideDuration = 1f;
    [SerializeField] private AnimationCurve _slideCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    private ISnekPagedCarouselPage[] _pages = null;
    private int _currentPageIndex = 0;
    private Sequence _activeSlidingTween = null;

    private enum SlideOrigin
    {
        Left,
        Right
    }

    protected override void OnInitialize()
    {
        _pages = GetComponentsInChildren<ISnekPagedCarouselPage>(true);
    }

    protected override void Validate()
    {
        if (_pages == null || _pages.Length < 2)
            FailValidation("No pages assigned.");

        ValidateEssentialComponent(_pagesContainer, nameof(_pagesContainer));
        ValidateEssentialComponent(_previousPageButton, nameof(_previousPageButton));
        ValidateEssentialComponent(_nextPageButton, nameof(_nextPageButton));
    }

    protected override void OnInitializationSuccess()
    {
        _previousPageButton.SetExternalCallback(OnPreviousPageButtonClick);
        _nextPageButton.SetExternalCallback(OnNextPageButtonClick);

        EnforceCorrectPageSize();
        ShowPage(0);
    }

    private void EnforceCorrectPageSize()
    {
        foreach (ISnekPagedCarouselPage page in _pages)
        {
            RectTransform pageTransform = page.GetRectTransform();

            pageTransform.ResetPivotAndAnchor();
            pageTransform.SetRectWidth(_pagesContainer.rect.width);
            pageTransform.SetRectHeight(_pagesContainer.rect.height);
            pageTransform.anchoredPosition = Vector2.zero;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(_pagesContainer);
    }

    private void OnPreviousPageButtonClick()
    {
        if (!IsAnimationRunning())
            ShowPreviousPage();
    }

    private void OnNextPageButtonClick()
    {
        if (!IsAnimationRunning())
            ShowNextPage();
    }

    private bool IsAnimationRunning()
    {
        return _activeSlidingTween != null;
    }

    private void ShowPreviousPage()
    {
        int previousPageIndex = _currentPageIndex - 1;

        if (previousPageIndex >= 0)
            SlidePageIn(previousPageIndex, SlideOrigin.Left);
        else
            SlidePageIn(_pages.Length - 1, SlideOrigin.Left);
    }

    private void ShowNextPage()
    {
        int nextPageIndex = _currentPageIndex + 1;

        if (nextPageIndex < _pages.Length)
            SlidePageIn(nextPageIndex, SlideOrigin.Right);
        else
            SlidePageIn(0, SlideOrigin.Right);
    }

    private void ShowPage(int targetPageIndex)
    {
        if (!_pages.HasIndex(targetPageIndex))
        {
            Debug.LogError("Cannot find a page with the requested index, cannot move to target page.");

            return;
        }

        _pages[targetPageIndex].GetGameObject().SetActive(true);

        if (targetPageIndex != _currentPageIndex) //this prevents the initial page from being disabled after being shown
            _pages[_currentPageIndex].GetGameObject().SetActive(false);

        _currentPageIndex = targetPageIndex;
    }

    private void SlidePageIn(int targetPageIndex, SlideOrigin direction)
    {
        if (!_pages.HasIndex(targetPageIndex))
        {
            Debug.LogError("Cannot find a page with the requested index, cannot move to target page.");

            return;
        }

        ISnekPagedCarouselPage currentPage = _pages[_currentPageIndex];
        ISnekPagedCarouselPage targetPage = _pages[targetPageIndex];

        RectTransform currentPageTransform = currentPage.GetRectTransform();
        GameObject currentPageObject = currentPage.GetGameObject();
        Vector2 currentPageTargetPosition = Vector2.zero;
        
        RectTransform targetPageTransform = targetPage.GetRectTransform();
        GameObject targetPageObject = targetPage.GetGameObject();


        if (direction == SlideOrigin.Left)
        {
            targetPageTransform.anchoredPosition = GetLeftEndPosition();
            currentPageTargetPosition = GetRightEndPosition();
        }
        else if (direction == SlideOrigin.Right)
        {
            targetPageTransform.anchoredPosition = GetRightEndPosition();
            currentPageTargetPosition = GetLeftEndPosition();
        }

        targetPageObject.SetActive(true);

        _activeSlidingTween = DOTween.Sequence()
            .Append(targetPageTransform.DOSnekAnchoredPosition(Vector2.zero, _slideDuration, _slideCurve))
            .Join(currentPageTransform.DOSnekAnchoredPosition(currentPageTargetPosition, _slideDuration, _slideCurve))
            .OnComplete(onSlideFinish);


        void onSlideFinish()
        {
            currentPageObject.SetActive(false);

            _currentPageIndex = targetPageIndex;
            _activeSlidingTween = null;
        }
    }

    private Vector2 GetLeftEndPosition()
    {
        return new Vector2(-_pagesContainer.rect.width, 0f);
    }

    private Vector2 GetRightEndPosition()
    {
        return new Vector2(_pagesContainer.rect.width, 0f);
    }
}
