using System;
using Snek.GameUI;
using Snek.SingletonManager;
using Snek.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(PortfolioProjectTagController))]
[UseSnekInspector]
public class PortfolioProjectOverview : SnekMonoBehaviour, ISnekInitializableWithData<PortfolioProjectOverview.Data>
{
    public readonly struct Data
    {
        public readonly PortfolioProject Project;
        public readonly float SlideDuration;
        public readonly Action OnPrepareDemoVideo;
        public readonly Action OnFailPrepareDemoVideo;

        public Data(PortfolioProject project, float slideDuration, Action onPrepareDemoVideo, Action onFailPrepareDemoVideo)
        {
            Project = project;
            SlideDuration = slideDuration;
            OnPrepareDemoVideo = onPrepareDemoVideo;
            OnFailPrepareDemoVideo = onFailPrepareDemoVideo;
        }
    }

    private EventManager _eventManager;
    private PortfolioProjectTagController _tagController;

    [SerializeField] private TextMeshProUGUI _projectName;
    [SerializeField] private Image _thumbnail;

    [Space(10f)]
    [SerializeField] private PortfolioProjectDevelopmentStateTag _developmentStateTag;
    [SerializeField] private OpenURLButton _googlePlayButton;
    [SerializeField] private OpenURLButton _unityAssetStoreButton;

    [Space(10f)]
    [SerializeField] private PortfolioProjectVideoDemo _videoDemo;
    [SerializeField] private RectTransform _videoPlayer;
    [SerializeField] private RectTransform _videoPlayerContainerMini;
    [SerializeField] private RectTransform _videoPlayerContainerFullscreen;

    [Space(10f)]
    [SerializeField] private TextMeshProUGUI _shortDescription;
    [SerializeField] private TextBox _descriptionTextBox;
    [SerializeField] private TextBox _developmentHighlightsTextBox;
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private RectTransform _horizontalLayoutGroupTransform;
    [SerializeField] private RectTransform _infoSectionTransform;
    [SerializeField] private RectTransform _scrollViewContentTransform;
    [SerializeField] private RectTransform _headerTransform;
    [SerializeField] private SnekUIButton _backToAllProjectsButton;

    private PortfolioProject _project = null;
    private float _slideDuration = 0f;
    private Action _onPrepareDemoVideo = null;
    private Action _onFailPrepareDemoVideo = null;

    public void PrepareInitializationData(Data data)
    {
        _project = data.Project;
        _slideDuration = data.SlideDuration;
        _onPrepareDemoVideo = data.OnPrepareDemoVideo;
        _onFailPrepareDemoVideo = data.OnFailPrepareDemoVideo;
    }

    protected override void OnInitialize()
    {
        SnekSingletonManager.GetSingleton(out _eventManager);

        GetEssentialComponent(out _tagController);
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_eventManager, nameof(_eventManager));

        ValidateEssentialComponent(_projectName, nameof(_projectName));
        ValidateEssentialComponent(_thumbnail, nameof(_thumbnail));

        ValidateEssentialComponent(_developmentStateTag, nameof(_developmentStateTag));
        ValidateEssentialComponent(_googlePlayButton, nameof(_googlePlayButton));
        ValidateEssentialComponent(_unityAssetStoreButton, nameof(_unityAssetStoreButton));

        ValidateEssentialComponent(_videoDemo, nameof(_videoDemo));
        ValidateEssentialComponent(_videoPlayer, nameof(_videoPlayer));
        ValidateEssentialComponent(_videoPlayerContainerMini, nameof(_videoPlayerContainerMini));
        ValidateEssentialComponent(_videoPlayerContainerFullscreen, nameof(_videoPlayerContainerFullscreen));

        ValidateEssentialComponent(_infoSectionTransform, nameof(_infoSectionTransform));

        ValidateEssentialComponent(_shortDescription, nameof(_shortDescription));
        ValidateEssentialComponent(_descriptionTextBox, nameof(_descriptionTextBox));
        ValidateEssentialComponent(_developmentHighlightsTextBox, nameof(_developmentHighlightsTextBox));
        ValidateEssentialComponent(_scrollRect, nameof(_scrollRect));
        ValidateEssentialComponent(_horizontalLayoutGroupTransform, nameof(_horizontalLayoutGroupTransform));
        ValidateEssentialComponent(_infoSectionTransform, nameof(_infoSectionTransform));
        ValidateEssentialComponent(_scrollViewContentTransform, nameof(_scrollViewContentTransform));
        ValidateEssentialComponent(_headerTransform, nameof(_headerTransform));
        ValidateEssentialComponent(_backToAllProjectsButton, nameof(_backToAllProjectsButton));

        if (_project == null || !_project.IsDataValid())
            FailValidation("Provided project is null or has invalid data, cannot apply data.");

        if (_onPrepareDemoVideo == null)
            FailValidation("Demo video preparation callback not assigned.");

        if (_onFailPrepareDemoVideo == null)
            FailValidation("Demo video preparation fail callback not assigned.");
    }

    protected override void OnInitializationSuccess()
    {
        if (!_isInitializedOnce)
            _eventManager.OnPressEscapeKey += OnPressEscapeKey;

        _thumbnail.sprite = _project.GetThumbnail();

        _projectName.SetText(_project.GetProjectName());

        InitializeRequiredGoToStoreButtons();

        _videoDemo.Initialize(new PortfolioProjectVideoDemo.Data(
            _project.GetVideoDemoUrl(),
            _project.GetVideoPreviewMaterial(),
            _project.GetYoutubeDemoUrl(),
            _slideDuration,
            OnVideoDemoPrepared,
            OnFailPrepareVideoDemo));

        _backToAllProjectsButton.SetExternalCallback(_eventManager.RequestShowAllProjects);
    }

    private void InitializeRequiredGoToStoreButtons()
    {
        bool isOnGooglePlay = _project.IsPublishedOnStore(PublishingStore.GooglePlay, out string googlePlayURL);

        _googlePlayButton.gameObject.SetActive(isOnGooglePlay);

        if (isOnGooglePlay)
            _googlePlayButton.Initialize(new OpenURLButton.Data(googlePlayURL));

        bool isOnUnityAssetStore = _project.IsPublishedOnStore(PublishingStore.UnityAssetStore, out string unityAssetStoreURL);

        _unityAssetStoreButton.gameObject.SetActive(isOnUnityAssetStore);

        if (isOnUnityAssetStore)
            _unityAssetStoreButton.Initialize(new OpenURLButton.Data(unityAssetStoreURL));
    }

    protected override void OnDispose()
    {
        _eventManager.OnPressEscapeKey -= OnPressEscapeKey;
    }

    private void OnPressEscapeKey()
    {
        if (_videoDemo.IsFullscreen)
            _videoDemo.SetFullscreenMode(false, true);
        else
            _eventManager.RequestShowAllProjects();
    }

    private void OnFailPrepareVideoDemo()
    {
        _onFailPrepareDemoVideo.Invoke();
    }

    private void OnVideoDemoPrepared()
    {
        UpdateInfoSection();
        UpdateScrollRectContentLayout();

        _onPrepareDemoVideo.Invoke();
    }

    private void UpdateInfoSection()
    {
        _shortDescription.SetText(_project.GetShortDescriptionText());

        UpdateTags();
        UpdateDescription();
        UpdateDevelopmentHighlights();

        _developmentStateTag.SetDevelopmentState(_project.GetDevelopmentState());

        LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.content);

        _infoSectionTransform.FitChildrenByHeight(SnekRectTransformUtility.FitToChildrenMode.Default);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.content);
    }

    private void UpdateTags()
    {
        _tagController.ClearTags();

        foreach (string tagText in _project.GetOverviewTags())
            _tagController.CreateTag(tagText);
    }

    private void UpdateDescription()
    {
        _descriptionTextBox.SetText(_project.GetDescriptionText());
        _descriptionTextBox.AutoAdjustHeight();
    }

    private void UpdateDevelopmentHighlights()
    {
        string developmentHighlights = _project.GetDevelopmentHighlights();
        bool isTextBoxRequired = !string.IsNullOrWhiteSpace(developmentHighlights);

        _developmentHighlightsTextBox.gameObject.SetActive(isTextBoxRequired);

        if (isTextBoxRequired)
        {
            _developmentHighlightsTextBox.SetText(developmentHighlights);
            _developmentHighlightsTextBox.AutoAdjustHeight();
        }
    }

    private void UpdateScrollRectContentLayout()
    {
        _scrollRect.content.ResetAnchorOffset();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.content);

        _scrollRect.content.FitChildrenByHeight(SnekRectTransformUtility.FitToChildrenMode.ExpandOnly);
        LayoutRebuilder.ForceRebuildLayoutImmediate(_scrollRect.content);

        _scrollRect.verticalNormalizedPosition = 1f;
    }

    public void FadeVideoVolume()
    {
        _videoDemo.FadeVolume();
    }
}
