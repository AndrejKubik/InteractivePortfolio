using DG.Tweening;
using Snek.AudioManager;
using Snek.SingletonManager;
using Snek.Utilities;
using UnityEngine;

[UseSnekInspector]
public class PortfolioMenuController : SnekMonoBehaviour
{
    private EventManager _eventManager;
    private SnekMusicManager _musicManager;

    [SerializeField] private GameObject _allProjectsMenu;
    [SerializeField] private PortfolioProjectOverview _projectOverviewMenu;
    [SerializeField] private RectTransform _backgroundTransform;

    [Space(10f)]
    [Min(0f)]
    [SerializeField] private float _menuSlideDuration = 0.5f;

    private const float HeaderLeftExcessWidth = 20f;

    private RectTransform _projectOverviewMenuTransform;
    private float _outOfScreenPosition = 0f;

    protected override bool IsInitializedInStart()
    {
        return true;
    }

    protected override void OnInitialize()
    {
        SnekSingletonManager.GetSingleton(out _eventManager);
        SnekSingletonManager.GetSingleton(out _musicManager);
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_eventManager, nameof(_eventManager));
        ValidateEssentialComponent(_musicManager, nameof(_musicManager));

        ValidateEssentialComponent(_allProjectsMenu, nameof(_allProjectsMenu));
        ValidateEssentialComponent(_projectOverviewMenu, nameof(_projectOverviewMenu));
        ValidateEssentialComponent(_backgroundTransform, nameof(_backgroundTransform));
    }

    protected override void OnInitializationSuccess()
    {
        _eventManager.OnRequestProjectOverview += OnRequestProjectOverview;
        _eventManager.OnRequestShowAllProjects += OnRequestShowAllProjects;

        _musicManager.StartPlaylist();

        _projectOverviewMenuTransform = _projectOverviewMenu.transform as RectTransform;
        _outOfScreenPosition = _backgroundTransform.rect.width + HeaderLeftExcessWidth;
    }

    private void OnDestroy()
    {
        _eventManager.OnRequestProjectOverview -= OnRequestProjectOverview;
        _eventManager.OnRequestShowAllProjects -= OnRequestShowAllProjects;
    }

    private void OnRequestProjectOverview(PortfolioProject project)
    {
        ShowProjectOverviewMenu(project);
    }

    private void ShowProjectOverviewMenu(PortfolioProject project)
    {
        _projectOverviewMenuTransform.anchoredPosition = new Vector2(_outOfScreenPosition, 0f);
        _projectOverviewMenu.gameObject.SetActive(true);

        _projectOverviewMenu.Initialize(new PortfolioProjectOverview.Data(
            project,
            _menuSlideDuration,
            OnPrepareProjectOverviewDemoVideo,
            OnFailPrepareProjectOverviewDemoVideo));
    }

    private void OnPrepareProjectOverviewDemoVideo()
    {
        ShowProjectOverviewMenu();
    }

    private void OnFailPrepareProjectOverviewDemoVideo()
    {
        ShowProjectOverviewMenu();
    }

    private void ShowProjectOverviewMenu()
    {
        SlideTransformHorizontally(_projectOverviewMenuTransform, 0f)
            .OnComplete(OnProjectOverviewSlideIn);
    }

    private void OnRequestShowAllProjects()
    {
        _allProjectsMenu.SetActive(true);

        HideProjectOverviewMenu();
    }

    private void HideProjectOverviewMenu()
    {
        SlideTransformHorizontally(_projectOverviewMenuTransform, _outOfScreenPosition)
            .OnComplete(OnProjectOverviewSlideOut);

        _projectOverviewMenu.FadeVideoVolume();
    }

    private Tween SlideTransformHorizontally(RectTransform rectTransform, float targetPositionX)
    {
        rectTransform.DOKill();

        return rectTransform
            .DOAnchorPosX(targetPositionX, _menuSlideDuration)
            .SetEase(Ease.OutCubic);
    }

    private void OnProjectOverviewSlideIn()
    {
        _allProjectsMenu.SetActive(false);
    }

    private void OnProjectOverviewSlideOut()
    {
        _projectOverviewMenu.gameObject.SetActive(false);
    }
}
