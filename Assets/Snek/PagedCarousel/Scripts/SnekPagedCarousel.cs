using System;
using System.Collections.Generic;
using Snek.GameUI;
using Snek.Utilities;
using UnityEngine;

[UseSnekInspector]
[RequireComponent(typeof(RectTransform))]
public class SnekPagedCarousel : SnekMonoBehaviour
{
    [SerializeField] private RectTransform _pagesContainer;
    [SerializeField] private SnekUIButton _previousPageButton;
    [SerializeField] private SnekUIButton _nextPageButton;

    private ISnekPagedCarouselPage[] _pages = null;
    private int _currentPageIndex = 0;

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
        _previousPageButton.SetExternalCallback(ShowPreviousPage);
        _nextPageButton.SetExternalCallback(ShowNextPage);

        ShowPage(0);
    }

    private void ShowPreviousPage()
    {
        int previousPageIndex = _currentPageIndex - 1;

        if (previousPageIndex >= 0)
            ShowPage(previousPageIndex);
        else
            ShowPage(_pages.Length - 1);
    }

    private void ShowNextPage()
    {
        int nextPageIndex = _currentPageIndex + 1;

        if (nextPageIndex < _pages.Length)
            ShowPage(nextPageIndex);
        else
            ShowPage(0);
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

        Debug.Log($"Active page: {_currentPageIndex}");
    }
}
