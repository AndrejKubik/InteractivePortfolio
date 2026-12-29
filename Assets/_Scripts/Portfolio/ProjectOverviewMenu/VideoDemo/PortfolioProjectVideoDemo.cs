using System;
using DG.Tweening;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(PortfolioProjectVideoPlayerController))]
[RequireComponent(typeof(PortfolioProjectVideoPreviewController))]
[RequireComponent(typeof(PortfolioProjectVideoHoverOverlayController))]
[RequireComponent(typeof(PortfolioProjectVideoControlsPanelController))]
[UseSnekInspector]
public class PortfolioProjectVideoDemo : SnekMonoBehaviour, ISnekInitializableWithData<PortfolioProjectVideoDemo.Data>
{
    public readonly struct Data
    {
        public readonly string VideoUrl;
        public readonly Material VideoPreviewMaterial;
        public readonly string YouTubeUrl;
        public readonly float SlideDuration;
        public readonly Action OnPrepareVideo;
        public readonly Action OnFailPrepareVideo;

        public Data(
            string videoUrl,
            Material videoPreviewMaterial,
            string youTubeUrl,
            float slideDuration,
            Action onPrepareVideo,
            Action onFailPrepareVideo)
        {
            VideoUrl = videoUrl;
            VideoPreviewMaterial = videoPreviewMaterial;
            YouTubeUrl = youTubeUrl;
            SlideDuration = slideDuration;
            OnPrepareVideo = onPrepareVideo;
            OnFailPrepareVideo = onFailPrepareVideo;
        }
    }

    [Space(10f)]
    [SerializeField] private VideoPlayer _videoPlayer;
    [SerializeField] private OpenURLButton _watchOnYouTubeButton;
    [SerializeField] private PortfolioProjectVideoUnavailableCover _videoUnavailableCover;

    [Space(10f)]
    [SerializeField] private Sprite _mutedSymbol;
    [SerializeField] private Sprite _unmutedSymbol;

    [Space(10f)]
    [SerializeField] private Sprite _playSymbol;
    [SerializeField] private Sprite _pauseSymbol;

    [Space(10f)]
    [SerializeField] private Sprite _fullscreenOnSymbol;
    [SerializeField] private Sprite _fullscreenOffSymbol;

    private string _videoUrl = string.Empty;
    private Material _videoPreviewMaterial;
    private string _youTubeUrl = string.Empty;
    private float _slideDuration = 0f;
    private Action _onPrepareVideo = null;
    private Action _onFailPrepareVideo = null;

    private PortfolioProjectVideoPlayerController _videoPlayerController;
    private PortfolioProjectVideoPreviewController _videoPreviewController;
    private PortfolioProjectVideoHoverOverlayController _videoHoverOverlayController;
    private PortfolioProjectVideoControlsPanelController _videoControlsPanelController;

    private Tween _activeVolumeTween = null;

    private float _savedVolume = 0f;
    private bool _savedMuteState = false;

    public bool IsFullscreen { get; private set; }

    private bool _isPlayPauseButtonClicked = false;

    protected override SnekMonoBehaviour[] GetSubdependencies()
    {
        return new SnekMonoBehaviour[]
        {
            _videoPlayerController,
            _videoPreviewController,
            _videoHoverOverlayController,
            _videoControlsPanelController
        };
    }

    public void PrepareInitializationData(Data data)
    {
        _videoUrl = data.VideoUrl;
        _videoPreviewMaterial = data.VideoPreviewMaterial;
        _youTubeUrl = data.YouTubeUrl;
        _slideDuration = data.SlideDuration;
        _onPrepareVideo = data.OnPrepareVideo;
        _onFailPrepareVideo = data.OnFailPrepareVideo;
    }

    protected override void OnInitialize()
    {
        GetEssentialComponent(out _videoPlayerController);
        GetEssentialComponent(out _videoPreviewController);
        GetEssentialComponent(out _videoHoverOverlayController);
        GetEssentialComponent(out _videoControlsPanelController);
    }

    protected override void Validate()
    {
        if (string.IsNullOrEmpty(_videoUrl))
            FailValidation("Invalid video URL provided.");

        if (_videoPreviewMaterial == null)
            FailValidation("Video preview material not assigned.");

        if (string.IsNullOrWhiteSpace(_youTubeUrl))
            FailValidation("Invalid youitube URL provided.");

        if (_onPrepareVideo == null)
            FailValidation("Video prepared callback not assigned.");

        if (_onFailPrepareVideo == null)
            FailValidation("Video prepared callback not assigned.");

        ValidateEssentialComponent(_videoPlayer, nameof(_videoPlayer));
        ValidateEssentialComponent(_watchOnYouTubeButton, nameof(_watchOnYouTubeButton));
        ValidateEssentialComponent(_videoUnavailableCover, nameof(_videoUnavailableCover));

        ValidateEssentialComponent(_mutedSymbol, nameof(_mutedSymbol));
        ValidateEssentialComponent(_unmutedSymbol, nameof(_unmutedSymbol));
        ValidateEssentialComponent(_playSymbol, nameof(_playSymbol));
        ValidateEssentialComponent(_pauseSymbol, nameof(_pauseSymbol));
        ValidateEssentialComponent(_fullscreenOnSymbol, nameof(_fullscreenOnSymbol));
        ValidateEssentialComponent(_fullscreenOffSymbol, nameof(_fullscreenOffSymbol));
    }

    protected override void OnInitializeSubdependencies()
    {
        _videoPlayerController.Initialize(new PortfolioProjectVideoPlayerController.Data(
            _videoUrl,
            OnPrepareVideo,
            OnFailPrepareVideo));

        _watchOnYouTubeButton.Initialize(new OpenURLButton.Data(_youTubeUrl));

        _videoPreviewController.Initialize();

        _videoHoverOverlayController.Initialize(new PortfolioProjectVideoHoverOverlayController.Data(
            OnPlayPauseButtonClick,
            OnShowHoverOverlay));

        _videoControlsPanelController.Initialize(new PortfolioProjectVideoControlsPanelController.Data(
            _videoPlayerController.TrySeekVideo,
            SetAudioVolume,
            ToggleAudioMuteMode,
            ToggleFullscreenMode,
            OnPlayPauseButtonClick));
    }

    protected override void OnInitializationSuccess()
    {
        SetFullscreenMode(false, false);
        LoadAudioSettings();
    }

    private void Update()
    {
        if (IsVideoTimelineAutoUpdateAllowed())
        {
            _videoControlsPanelController.SetTimelineProgress(_videoPlayerController.GetVideoProgress());
            _videoControlsPanelController.SetVideoElapsedTime((float)_videoPlayer.time);
        }

        if (IsFullscreen)
        {
            _videoHoverOverlayController.ControlHoverOverlayUserActivityBased(IsHoverOverlayFadeAllowed());
            _videoControlsPanelController.ControllFullscreenControlsPanelAnimation();
        }
        else
            _videoHoverOverlayController.ControlHoverOverlayConstant();

        if (_isPlayPauseButtonClicked)
            _isPlayPauseButtonClicked = false;
    }

    private bool IsVideoTimelineAutoUpdateAllowed()
    {
        return !_videoPlayerController.IsVideoSeeking && !_videoControlsPanelController.IsTimelineSliderHandleHeld();
    }

    private bool IsHoverOverlayFadeAllowed()
    {
        return !_videoControlsPanelController.IsFullscreenControlsPanelVisible() && !_isPlayPauseButtonClicked;
    }

    private void OnShowHoverOverlay()
    {
        if (IsFullscreen)
            _videoControlsPanelController.ShowFullscreenControlPanel();
    }

    private void LoadAudioSettings()
    {
        _savedVolume = PlayerPrefs.GetFloat(SaveKeys.VideoDemoVolume, 1f);
        _savedMuteState = Convert.ToBoolean(PlayerPrefs.GetInt(SaveKeys.VideoDemoMute, 0));

        _videoControlsPanelController.SetAudioVolume(_savedVolume);

        SetAudioMute(_savedMuteState);
    }

    public void FadeVolume()
    {
        StartFadeVolumeTween(_videoControlsPanelController.GetAudioVolume(), 0f);
    }

    private void StartFadeVolumeTween(float startValue, float endValue)
    {
        if (_activeVolumeTween != null)
            _activeVolumeTween.Kill();

        _activeVolumeTween = DOVirtual.Float(startValue, endValue, _slideDuration, SetAudioVolume);
    }

    private void OnPrepareVideo(VideoPlayer source)
    {
        ShowVideoUnavailableCover(false);

        RenderTexture renderTexture = CreateRenderTexture((int)source.width, (int)source.height);

        _videoPlayer.targetTexture = renderTexture;

        _videoPreviewController.ApplyAspectRatioToVideoRect(source.width, source.height);
        _videoPreviewController.SetRenderTexture(renderTexture);
        _videoPreviewController.FitVideoPreviewToScreen();
        _videoPreviewController.SetVideoPreviewMaterial(_videoPreviewMaterial);

        _videoControlsPanelController.SetVideoTotalLength((float)source.length);

        _onPrepareVideo?.Invoke();

        StartFadeVolumeTween(0f, _savedVolume);

        _videoPlayerController.PlayVideo();
        _videoControlsPanelController.SetPlayPauseButtonSymbol(_pauseSymbol);
    }

    private void OnFailPrepareVideo()
    {
        ShowVideoUnavailableCover(true);

        _videoUnavailableCover.Initialize(new PortfolioProjectVideoUnavailableCover.Data(_youTubeUrl));

        _videoPreviewController.ApplyAspectRatioToVideoRect(1080, 1920);
        _videoPreviewController.FitVideoPreviewToScreen();

        _onFailPrepareVideo.Invoke();
    }

    private void ShowVideoUnavailableCover(bool newState)
    {
        _videoUnavailableCover.gameObject.SetActive(newState);
    }

    private void OnPlayPauseButtonClick()
    {
        if (_videoPlayerController.IsVideoPaused())
        {
            _videoPlayerController.PlayVideo();
            _videoControlsPanelController.SetPlayPauseButtonSymbol(_pauseSymbol);
            _videoHoverOverlayController.ShowFadingOverlay(_playSymbol);
        }
        else
        {
            _videoPlayerController.PauseVideo();

            _videoControlsPanelController.SetPlayPauseButtonSymbol(_playSymbol);
            _videoHoverOverlayController.ShowFadingOverlay(_pauseSymbol);
        }

        _isPlayPauseButtonClicked = true;

        if (IsFullscreen)
            _videoControlsPanelController.ShowFullscreenControlPanel();
    }

    private void SetAudioVolume(float newValue)
    {
        _videoPlayerController.SetAudioVolume(newValue);
        _videoControlsPanelController.MatchMuteAudioButtonSymbolWithVolume();

        SetAudioMute(false);
    }

    private void ToggleAudioMuteMode()
    {
        bool newState = !_videoPlayerController.IsAudioMuted();

        SetAudioMute(newState);

        if (newState == true)
            _videoHoverOverlayController.ShowFadingOverlay(_mutedSymbol);
        else
            _videoHoverOverlayController.ShowFadingOverlay(_unmutedSymbol);
    }

    public void ToggleFullscreenMode()
    {
        SetFullscreenMode(!IsFullscreen, true);
    }

    public void SetFullscreenMode(bool newFullscreenState, bool useAnimation)
    {
        if (newFullscreenState == true)
        {
            _videoPreviewController.ActivateFullscreenPreview(useAnimation);
            _videoControlsPanelController.ShowFullscreenControlPanel();
        }
        else
            _videoPreviewController.ActivateMiniPreview(useAnimation);

        Sprite fullscreenButtonSymbol = newFullscreenState ?
            _fullscreenOffSymbol : _fullscreenOnSymbol;

        _videoControlsPanelController.SetToggleFullscreenButtonSymbol(fullscreenButtonSymbol);

        IsFullscreen = newFullscreenState;
    }

    private void SetAudioMute(bool newState)
    {
        _videoPlayerController.SetAudioMute(newState);

        if (newState == true)
            _videoControlsPanelController.SetMuteAudioButtonMutedSymbol();
        else
            _videoControlsPanelController.MatchMuteAudioButtonSymbolWithVolume();

        PlayerPrefs.SetInt(SaveKeys.VideoDemoMute, Convert.ToInt32(newState));
    }

    private RenderTexture CreateRenderTexture(int width, int height)
    {
        var texture = new RenderTexture(width, height, 0);

        texture.Create();

        return texture;
    }

    public RectTransform GetRectTransform()
    {
        return transform as RectTransform;
    }
}
