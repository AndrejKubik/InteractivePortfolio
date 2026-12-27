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
    [SerializeField, Min(0f)] protected float _slideDuration = 1f;
    [SerializeField] protected AnimationCurve _slideCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    private SnekPagedCarouselPage[] _pages = null;
    private int _currentPageIndex = 0;
    private Sequence _activeSlidingTween = null;

    private enum SlideOrigin
    {
        Left,
        Right
    }

    protected override void OnInitialize()
    {
        _pages = GetComponentsInChildren<SnekPagedCarouselPage>(true);
    }

    protected override void Validate()
    {
        if (_pages == null || _pages.Length < 1)
            FailValidation("No pages assigned.");

        ValidateEssentialComponent(_pagesContainer, nameof(_pagesContainer));
        ValidateEssentialComponent(_previousPageButton, nameof(_previousPageButton));
        ValidateEssentialComponent(_nextPageButton, nameof(_nextPageButton));
    }

    protected override void OnInitializationSuccess()
    {
        if (_pages.Length > 1)
        {
            _previousPageButton.SetExternalCallback(OnPreviousPageButtonClick);
            _nextPageButton.SetExternalCallback(OnNextPageButtonClick);
        }
        else
        {
            _previousPageButton.gameObject.SetActive(false);
            _nextPageButton.gameObject.SetActive(false);
        }

        EnforceCorrectPageSize();
        ShowPage(0);
    }

    private void EnforceCorrectPageSize()
    {
        foreach (SnekPagedCarouselPage page in _pages)
        {
            RectTransform pageTransform = page.transform as RectTransform;

            pageTransform.ResetPivotAndAnchor();
            pageTransform.SetRectWidth(_pagesContainer.rect.width);
            pageTransform.SetRectHeight(_pagesContainer.rect.height);
            pageTransform.anchoredPosition = Vector2.zero;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(_pagesContainer);
    }

    protected virtual void OnPreviousPageButtonClick()
    {
        if (!IsAnimationRunning())
            ShowPreviousPage();
    }

    protected virtual void OnNextPageButtonClick()
    {
        if (!IsAnimationRunning())
            ShowNextPage();
    }

    protected bool IsAnimationRunning()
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

        _pages[targetPageIndex].gameObject.SetActive(true);

        if (targetPageIndex != _currentPageIndex) //this prevents the initial page from being disabled after being shown
            _pages[_currentPageIndex].gameObject.SetActive(false);

        _currentPageIndex = targetPageIndex;
    }

    private void SlidePageIn(int targetPageIndex, SlideOrigin direction)
    {
        if (!_pages.HasIndex(targetPageIndex))
        {
            Debug.LogError("Cannot find a page with the requested index, cannot move to target page.");

            return;
        }

        SnekPagedCarouselPage currentPage = _pages[_currentPageIndex];
        SnekPagedCarouselPage targetPage = _pages[targetPageIndex];

        RectTransform currentPageTransform = currentPage.transform as RectTransform;
        Vector2 currentPageTargetPosition = Vector2.zero;

        RectTransform targetPageTransform = targetPage.transform as RectTransform;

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

        targetPage.gameObject.SetActive(true);

        _activeSlidingTween = DOTween.Sequence()
            .Append(targetPageTransform.DOSnekAnchoredPosition(Vector2.zero, _slideDuration, _slideCurve))
            .Join(currentPageTransform.DOSnekAnchoredPosition(currentPageTargetPosition, _slideDuration, _slideCurve))
            .OnComplete(onSlideFinish);


        void onSlideFinish()
        {
            currentPage.gameObject.SetActive(false);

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
