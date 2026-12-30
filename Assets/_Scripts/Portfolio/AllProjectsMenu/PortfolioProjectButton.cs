using Snek.EndlessCarousel;
using Snek.GameUI;
using Snek.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PortfolioProjectTagController))]
[UseSnekInspector]
public class PortfolioProjectButton : SnekUIButton, ISnekEndlessCarouselElement, ISnekInitializableWithData<PortfolioProjectButton.Data>
{
    public readonly struct Data
    {
        public readonly PortfolioProjectData ProjectData;
        public readonly EventManager EventManager;

        public Data(PortfolioProjectData projectData, EventManager eventManager)
        {
            ProjectData = projectData;
            EventManager = eventManager;
        }
    }

    private enum ButtonType
    {
        SmallButton,
        BigButton
    }

    [SerializeField] private TextMeshProUGUI _projectName;
    [SerializeField] private Image _thumbnail;
    [SerializeField] private Image _hoverHighlight;
    [SerializeField] private PortfolioProjectDevelopmentStateTag _developmentStateTag;
    [SerializeField] private GameObject _loadingOverlay;

    [Space(10f)]
    [SerializeField] private ButtonType _buttonType = ButtonType.SmallButton;

    [Min(0f)]
    [SerializeField] private float _hoverAnimationCycleDuration = 1.2f;

    [Range(0f, 1f)]
    [SerializeField] private float _hoverMinAlpha = 0.05f;
    
    [Range(0f, 1f)]
    [SerializeField] private float _hoverMaxAlpha = 0.1f;

    private Canvas _parentCanvas;
    private EventManager _eventManager;
    private PortfolioProjectTagController _tagController;

    private PortfolioProject _project;
    private Material _thumbnailMaterial;

    private const string ThumbnailTextureOffsetKeyword = "_MainTextureOffset";

    private float _targetHoverHighlightAlpha = 0f;

    public void PrepareInitializationData(Data data)
    {
        _project = new PortfolioProject(data.ProjectData);
        _eventManager = data.EventManager;
    }

    protected override void OnInitialize()
    {
        GetEssentialComponent(out _parentCanvas, SnekGetComponentContext.Parents);
        GetEssentialComponent(out _tagController);

        base.OnInitialize();
    }

    protected override void Validate()
    {
        if (_project == null)
            FailValidation("Portfolio project not created.");
        else if (!_project.IsDataValid())
            FailValidation("Project data contains invalid values.");

        ValidateEssentialComponent(_projectName, nameof(_projectName));
        ValidateEssentialComponent(_thumbnail, nameof(_thumbnail));
        ValidateEssentialComponent(_hoverHighlight, nameof(_hoverHighlight));
        ValidateEssentialComponent(_developmentStateTag, nameof(_developmentStateTag));
        ValidateEssentialComponent(_loadingOverlay, nameof(_loadingOverlay));

        ValidateEssentialComponent(_eventManager, nameof(_eventManager));
        ValidateEssentialComponent(_tagController, nameof(_tagController));

        base.Validate();
    }

    protected override void OnInitializationSuccess()
    {
        UpdateThumbnail();

        _projectName.SetText(_project.GetProjectName());

        CreateProjectTags();

        _developmentStateTag.SetDevelopmentState(_project.GetDevelopmentState());

        base.OnInitializationSuccess();
    }

    protected override void OnUpdate()
    {
        if (_loadingOverlay.activeSelf)
            ShowHoverHighlight(true);
        else
            ShowHoverHighlight(AllProjectsMenu.IsButtonHoverEnabled && IsHovered());
    }

    protected override void OnDispose()
    {
        _eventManager.OnRequestShowAllProjects -= OnRequestShowAllProjects;

        base.OnDispose();
    }

    protected override void OnButtonClick()
    {
        _loadingOverlay.SetActive(true);

        _eventManager.OnRequestShowAllProjects += OnRequestShowAllProjects;

        _eventManager.RequestProjectOverview(_project);
    }

    private void UpdateThumbnail()
    {
        _thumbnail.sprite = _project.GetThumbnail();

        if (_buttonType != ButtonType.SmallButton)
            return;

        _thumbnailMaterial = new Material(_thumbnail.material);
        _thumbnailMaterial.SetVector(ThumbnailTextureOffsetKeyword, _project.GetSmallButtonThumbnailTextureOffset());

        _thumbnail.material = _thumbnailMaterial;
    }

    private void CreateProjectTags()
    {
        var tagsList = _buttonType switch
        {
            ButtonType.SmallButton => _project.GetSmallButtonTags(),
            ButtonType.BigButton => _project.GetBigButtonTags(),
            _ => null
        };

        if (tagsList == null)
        {
            Debug.LogError("Invalid button type assigned, cannot create tags.");

            return;
        }

        foreach (string tag in tagsList)
            _tagController.CreateTag(tag);
    }

    private void ShowHoverHighlight(bool newState)
    {
        if(newState == true)
        {
            float motionLengthOneDirection = _hoverMaxAlpha - _hoverMinAlpha;
            float motionLengthBothDirections = motionLengthOneDirection * 2f;

            _targetHoverHighlightAlpha = _hoverMinAlpha;

            _targetHoverHighlightAlpha += Mathf.PingPong(
                motionLengthBothDirections * Time.time / _hoverAnimationCycleDuration,
                motionLengthOneDirection);
        }
        else
            _targetHoverHighlightAlpha = 0f;

        _hoverHighlight.color = _hoverHighlight.color.ChangeAlpha(_targetHoverHighlightAlpha);
    }

    private bool IsHovered()
    {
        return _hoverHighlight.rectTransform.IsHovered(_parentCanvas);
    }

    private void OnRequestShowAllProjects()
    {
        _eventManager.OnRequestShowAllProjects -= OnRequestShowAllProjects;

        _loadingOverlay.SetActive(false);
    }

    public RectTransform GetRectTransform()
    {
        return _button.targetGraphic.rectTransform;
    }
}
