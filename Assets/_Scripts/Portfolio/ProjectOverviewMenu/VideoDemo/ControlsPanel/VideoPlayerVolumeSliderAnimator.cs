using System.Collections.Generic;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.UI;

[UseSnekInspector]
public class VideoPlayerVolumeSliderAnimator : SnekMonoBehaviour
{
    private Canvas _canvas;

    [SerializeField] private RectTransform _muteButtonTransform;
    [SerializeField] private RectTransform _volumeSliderContainerTransform;

    [Min(0f)]
    [SerializeField] private float _maxSliderHeight = 150f;

    [Tooltip("Duration for reaching max height in seconds.")]
    [Min(0f)]
    [SerializeField] private float _animationDuration = 0.25f;
    [SerializeField] private AnimationCurve _showSliderCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private float _unhoverGraceTime = 0.25f;

    [SerializeField] private AnimationCurve _fadeImagesCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    [SerializeField] private List<Image> _fadingImages = new();

    private struct FadingImageData
    {
        public Image Image;
        public float DefaultAlpha;

        public FadingImageData(Image image, float defaultAlpha)
        {
            Image = image;
            DefaultAlpha = defaultAlpha;
        }
    }

    private bool _isExpanding = false;
    private float _currentAnimationTime = 0f;
    private float _currentUnhoverGraceTime = 0f;

    private List<FadingImageData> _fadingImagesData = new();

    protected override void OnInitialize()
    {
        GetEssentialComponent(out _canvas, SnekGetComponentContext.Parents);
    }

    protected override void Validate()
    {
        ValidateEssentialComponent(_muteButtonTransform, nameof(_muteButtonTransform));
        ValidateEssentialComponent(_volumeSliderContainerTransform, nameof(_volumeSliderContainerTransform));

        if (_showSliderCurve == null || _showSliderCurve.keys.Length < 1)
            FailValidation("Show slider curve does not exist or has no keys assigned.");

        if (_fadingImages == null || _fadingImages.Count < 1)
            FailValidation("No fading images assigned.");

        if (_fadeImagesCurve == null || _fadeImagesCurve.keys.Length < 1)
            FailValidation("Fade images curve does not exist or has no keys assigned.");
    }

    protected override void OnInitializationSuccess()
    {
        foreach (Image image in _fadingImages)
        {
            _fadingImagesData.Add(new FadingImageData(image, image.color.a));
            
            image.color = image.color.ChangeAlpha(0f);
        }
    }

    private void Update()
    {
        if (IsAnyRectHovered())
            _isExpanding = true;

        if (_isExpanding)
        {
            _currentAnimationTime += Time.deltaTime;
            _currentAnimationTime = Mathf.Min(_currentAnimationTime, _animationDuration);

            _currentUnhoverGraceTime = 0f;

            UpdateVolumeSliderContainerHeight();
            UpdateFadingImagesAlpha();

            if (_currentAnimationTime >= _animationDuration)
                _isExpanding = false;
        }
        else
        {
            if (_currentUnhoverGraceTime < _unhoverGraceTime)
            {
                _currentUnhoverGraceTime += Time.deltaTime;
                _currentUnhoverGraceTime = Mathf.Min(_currentUnhoverGraceTime, _unhoverGraceTime);
            }
            else if (_currentAnimationTime > 0f)
            {
                _currentAnimationTime -= Time.deltaTime;
                _currentAnimationTime = Mathf.Max(0f, _currentAnimationTime);

                UpdateVolumeSliderContainerHeight();
                UpdateFadingImagesAlpha();
            }
        }
    }

    private bool IsAnyRectHovered()
    {
        return _muteButtonTransform.IsHovered(_canvas) || _volumeSliderContainerTransform.IsHovered(_canvas);
    }

    private float GetAnimationProgress()
    {
        return _currentAnimationTime / _animationDuration;
    }

    private float GetCurvedAnimationProgress(AnimationCurve curve)
    {
        return curve.Evaluate(GetAnimationProgress());
    }

    private void UpdateVolumeSliderContainerHeight()
    {
        float targetHeight = Mathf.LerpUnclamped(0f, _maxSliderHeight, GetCurvedAnimationProgress(_showSliderCurve));

        _volumeSliderContainerTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, targetHeight);
    }

    private void UpdateFadingImagesAlpha()
    {
        foreach (FadingImageData data in _fadingImagesData)
        {
            float targetAlpha = Mathf.Lerp(0f, data.DefaultAlpha, GetCurvedAnimationProgress(_fadeImagesCurve));
            Image image = data.Image;

            image.color = image.color.ChangeAlpha(targetAlpha);
        }
    }
}
